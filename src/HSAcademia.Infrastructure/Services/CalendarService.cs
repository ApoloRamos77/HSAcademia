using HSAcademia.Application.DTOs.Calendar;
using HSAcademia.Application.Interfaces;
using HSAcademia.Domain.Entities;
using HSAcademia.Domain.Enums;
using HSAcademia.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HSAcademia.Infrastructure.Services;

public class CalendarService : ICalendarService
{
    private readonly AppDbContext _db;
    private readonly AuditService? _audit;

    public CalendarService(AppDbContext db, AuditService? audit = null)
    {
        _db = db;
        _audit = audit;
    }

    /// <summary>Mensaje cuando la familia intenta cambiar una respuesta ya enviada.</summary>
    public const string CallAnswerLockedMessage = "Ya respondiste esta convocatoria. Si necesitas cambiarla, avisa a tu entrenador.";

    // =========================================================
    // GET EVENTS FOR MONTH  (real + virtual birthdays)
    // =========================================================
    public async Task<List<EventDto>> GetEventsForMonthAsync(
        Guid academyId, int year, int month,
        Guid? headquarterId = null, Guid? categoryId = null, int? eventType = null,
        Guid? userId = null, string userRole = "")
    {
        var from = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var to   = from.AddMonths(1);

        // 1. Real events from DB
        var query = _db.Events
            .Include(e => e.Headquarter)
            .Include(e => e.Category)
            .Include(e => e.Teacher)
            .Include(e => e.Tournament)
            .Where(e => e.AcademyId == academyId
                     && e.StartTime >= from
                     && e.StartTime < to);

        if (headquarterId.HasValue)
            query = query.Where(e => e.HeadquarterId == headquarterId);
        if (eventType.HasValue)
            query = query.Where(e => (int)e.Type == eventType.Value);

        List<Guid>? staffCategoryIds = null;
        if (userRole == "Staff" && userId.HasValue)
        {
            var userWithCategories = await _db.Users
                .Include(u => u.AssignedCategories)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (userWithCategories != null && userWithCategories.AssignedCategories.Any())
            {
                staffCategoryIds = userWithCategories.AssignedCategories.Select(c => c.Id).ToList();
            }
            else
            {
                // Si es staff pero no tiene categorias asignadas, no ve ningun evento
                return new List<EventDto>();
            }
        }

        var dbEvents = await query.OrderBy(e => e.StartTime).ToListAsync();

        // In-memory filter for Category (CategoryIds cannot be translated to SQL due to ValueConverter)
        if (categoryId.HasValue)
        {
            dbEvents = dbEvents.Where(e => 
                e.CategoryId == categoryId.Value || 
                (e.CategoryIds != null && e.CategoryIds.Contains(categoryId.Value))
            ).ToList();
        }

        if (staffCategoryIds != null)
        {
            dbEvents = dbEvents.Where(e => 
                (e.CategoryId.HasValue && staffCategoryIds.Contains(e.CategoryId.Value)) ||
                (e.CategoryIds != null && e.CategoryIds.Any(c => staffCategoryIds.Contains(c)))
            ).ToList();
        }

        var result = dbEvents.Select(MapToDto).ToList();

        // 2. Virtual birthday events (only when no eventType filter OR filter = Birthday)
        bool includeBirthdays = !eventType.HasValue || eventType.Value == (int)EventType.Birthday;
        if (includeBirthdays)
        {
            List<Guid>? assignedCategoryIds = null;
            if (userRole == "Staff" && userId.HasValue)
            {
                var userWithCategories = await _db.Users.Include(u => u.AssignedCategories).FirstOrDefaultAsync(u => u.Id == userId.Value);
                if (userWithCategories != null) assignedCategoryIds = userWithCategories.AssignedCategories.Select(c => c.Id).ToList();
            }

            var birthdays = await BuildBirthdayEventsAsync(academyId, year, month, assignedCategoryIds);
            result.AddRange(birthdays);
        }

        return result.OrderBy(e => e.StartTime).ToList();
    }

    // =========================================================
    // GET SINGLE EVENT
    // =========================================================
    public async Task<EventDto?> GetEventByIdAsync(Guid academyId, Guid eventId)
    {
        var ev = await _db.Events
            .Include(e => e.Headquarter)
            .Include(e => e.Category)
            .Include(e => e.Teacher)
            .Include(e => e.Tournament)
            .FirstOrDefaultAsync(e => e.AcademyId == academyId && e.Id == eventId);

        return ev is null ? null : MapToDto(ev);
    }

    // =========================================================
    // CREATE EVENT  (with conflict detection)
    // =========================================================
    public async Task<EventDto> CreateEventAsync(Guid academyId, CreateEventDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
            throw new InvalidOperationException("La hora de fin debe ser posterior a la hora de inicio.");

        // --- Conflict: Teacher ---
        if (dto.TeacherId.HasValue)
        {
            bool teacherConflict = await _db.Events.AnyAsync(e =>
                e.AcademyId == academyId &&
                e.TeacherId == dto.TeacherId &&
                e.StartTime < dto.EndTime &&
                e.EndTime > dto.StartTime);

            if (teacherConflict)
                throw new InvalidOperationException(
                    "El docente/entrenador ya tiene un evento asignado en ese bloque horario.");
        }

        // --- Conflict: Headquarter + Category ---
        if (dto.HeadquarterId.HasValue && dto.CategoryId.HasValue)
        {
            bool spaceConflict = await _db.Events.AnyAsync(e =>
                e.AcademyId == academyId &&
                e.HeadquarterId == dto.HeadquarterId &&
                e.CategoryId == dto.CategoryId &&
                e.StartTime < dto.EndTime &&
                e.EndTime > dto.StartTime);

            if (spaceConflict)
                throw new InvalidOperationException(
                    "La categoría ya tiene un evento programado en esa sede y bloque horario.");
        }

        var entity = new Event
        {
            AcademyId     = academyId,
            Title         = dto.Title,
            Description   = dto.Description,
            Type          = dto.Type,
            StartTime     = dto.StartTime.ToUniversalTime(),
            EndTime       = dto.EndTime.ToUniversalTime(),
            HeadquarterId = dto.HeadquarterId,
            CategoryId    = dto.CategoryId,
            CategoryIds   = dto.CategoryIds ?? new List<Guid>(),
            TeacherId     = dto.TeacherId,
            TournamentId  = dto.TournamentId,
            OpponentTeam  = dto.OpponentTeam,
            MatchStatus   = dto.Type is EventType.FriendlyMatch or EventType.TournamentMatch ? HSAcademia.Domain.Enums.MatchStatus.Scheduled : null,
            CreatedAt     = DateTime.UtcNow,
            UpdatedAt     = DateTime.UtcNow
        };

        _db.Events.Add(entity);
        await _db.SaveChangesAsync();

        return await GetEventByIdAsync(academyId, entity.Id)
               ?? throw new Exception("Error al recuperar el evento creado.");
    }

    // =========================================================
    // DELETE EVENT
    // =========================================================
    public async Task DeleteEventAsync(Guid academyId, Guid eventId)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.AcademyId == academyId && e.Id == eventId)
                 ?? throw new KeyNotFoundException("Evento no encontrado.");

        ev.IsDeleted  = true;
        ev.DeletedAt  = DateTime.UtcNow;
        ev.IsActive   = false;
        await _db.SaveChangesAsync();
    }

    // =========================================================
    // UPDATE EVENT
    // =========================================================
    public async Task<EventDto> UpdateEventAsync(Guid academyId, Guid eventId, UpdateEventDto dto)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.AcademyId == academyId && e.Id == eventId && !e.IsDeleted)
                 ?? throw new KeyNotFoundException("Evento no encontrado.");

        if (dto.EndTime <= dto.StartTime)
            throw new InvalidOperationException("La hora de fin debe ser posterior a la hora de inicio.");

        ev.Title         = dto.Title;
        ev.Description   = dto.Description;
        ev.Type          = dto.Type;
        ev.StartTime     = dto.StartTime.ToUniversalTime();
        ev.EndTime       = dto.EndTime.ToUniversalTime();
        ev.TimePending   = false;
        ev.HeadquarterId = dto.HeadquarterId;
        ev.CategoryId    = dto.CategoryId;
        ev.CategoryIds   = dto.CategoryIds ?? new List<Guid>();
        ev.TeacherId     = dto.TeacherId;
        // Si deja de ser partido de ese torneo, se desvincula del equipo (su plantel ya no aplica).
        if (dto.Type != EventType.TournamentMatch || dto.TournamentId != ev.TournamentId) ev.TournamentTeamId = null;
        ev.TournamentId  = dto.TournamentId;
        ev.OpponentTeam  = dto.OpponentTeam;
        if (dto.Type is EventType.FriendlyMatch or EventType.TournamentMatch)
            ev.MatchStatus ??= HSAcademia.Domain.Enums.MatchStatus.Scheduled;
        else
            ev.MatchStatus = null;
        ev.UpdatedAt     = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return await GetEventByIdAsync(academyId, eventId)
               ?? throw new Exception("Error al recuperar el evento actualizado.");
    }

    // =========================================================
    // BULK SHIFT DAYS (timezone correction)
    // =========================================================
    public async Task<int> BulkShiftDaysAsync(Guid academyId, int days)
    {
        var events = await _db.Events
            .Where(e => e.AcademyId == academyId && !e.IsDeleted)
            .ToListAsync();

        foreach (var ev in events)
        {
            ev.StartTime = ev.StartTime.AddDays(days);
            ev.EndTime   = ev.EndTime.AddDays(days);
            ev.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return events.Count;
    }

    // =========================================================
    // TOURNAMENTS
    // =========================================================
    public async Task<List<TournamentDto>> GetTournamentsAsync(Guid academyId)
    {
        return await _db.Tournaments
            .Where(t => t.AcademyId == academyId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TournamentDto
            {
                Id           = t.Id,
                Name         = t.Name,
                Organizer    = t.Organizer,
                MainLocation = t.MainLocation,
                CreatedAt    = t.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<TournamentDto> CreateTournamentAsync(Guid academyId, CreateTournamentDto dto)
    {
        var entity = new Tournament
        {
            AcademyId    = academyId,
            Name         = dto.Name,
            Organizer    = dto.Organizer,
            MainLocation = dto.MainLocation,
            CreatedAt    = DateTime.UtcNow,
            UpdatedAt    = DateTime.UtcNow
        };
        _db.Tournaments.Add(entity);
        await _db.SaveChangesAsync();

        return new TournamentDto
        {
            Id           = entity.Id,
            Name         = entity.Name,
            Organizer    = entity.Organizer,
            MainLocation = entity.MainLocation,
            CreatedAt    = entity.CreatedAt
        };
    }

    public async Task<TournamentDto> UpdateTournamentAsync(Guid academyId, Guid tournamentId, UpdateTournamentDto dto)
    {
        var t = await _db.Tournaments.FirstOrDefaultAsync(x => x.AcademyId == academyId && x.Id == tournamentId && !x.IsDeleted)
                ?? throw new KeyNotFoundException("Torneo no encontrado.");

        t.Name = dto.Name;
        t.Organizer = dto.Organizer;
        t.MainLocation = dto.MainLocation;
        t.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new TournamentDto
        {
            Id           = t.Id,
            Name         = t.Name,
            Organizer    = t.Organizer,
            MainLocation = t.MainLocation,
            CreatedAt    = t.CreatedAt
        };
    }

    public async Task DeleteTournamentAsync(Guid academyId, Guid tournamentId)
    {
        var t = await _db.Tournaments.FirstOrDefaultAsync(t => t.AcademyId == academyId && t.Id == tournamentId)
                ?? throw new KeyNotFoundException("Torneo no encontrado.");
        t.IsDeleted = true;
        t.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    // =========================================================
    // EVENT CALLS (Convocatorias)
    // =========================================================
    public async Task<List<EventCallDto>> GetEventCallsAsync(Guid academyId, Guid eventId)
    {
        return await _db.EventCalls
            .Include(c => c.Student)
            .ThenInclude(s => s.Category)
            .Where(c => c.AcademyId == academyId && c.EventId == eventId)
            .Select(c => new EventCallDto
            {
                Id              = c.Id,
                EventId         = c.EventId,
                StudentId       = c.StudentId,
                StudentName     = c.Student.FirstName + " " + c.Student.LastName,
                StudentCategory = c.Student.Category.Name,
                IsConfirmed     = c.IsConfirmed,
                CreatedAt       = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<EventCallDto?> GetMyEventCallAsync(Guid academyId, Guid eventId, Guid studentId)
    {
        var c = await _db.EventCalls
            .Include(x => x.Student)
            .ThenInclude(x => x.Category)
            .FirstOrDefaultAsync(x => x.AcademyId == academyId && x.EventId == eventId && x.StudentId == studentId);
        
        if (c == null) return null;

        return new EventCallDto
        {
            Id              = c.Id,
            EventId         = c.EventId,
            StudentId       = c.StudentId,
            StudentName     = c.Student.FirstName + " " + c.Student.LastName,
            StudentCategory = c.Student.Category.Name,
            IsConfirmed     = c.IsConfirmed,
            CreatedAt       = c.CreatedAt
        };
    }

    public async Task<int> AutoGenerateEventCallsAsync(Guid academyId, Guid eventId)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.AcademyId == academyId && e.Id == eventId && !e.IsDeleted)
                 ?? throw new KeyNotFoundException("Evento no encontrado.");

        var categoryIds = new List<Guid>();
        if (ev.CategoryId.HasValue) categoryIds.Add(ev.CategoryId.Value);
        if (ev.CategoryIds != null) categoryIds.AddRange(ev.CategoryIds);
        
        categoryIds = categoryIds.Distinct().ToList();

        List<Student> students;
        if (ev.TournamentTeamId.HasValue)
        {
            // Partido de un equipo de torneo: se convoca a su plantel (puede incluir alumnos de otras categorías).
            var roster = _db.TournamentPlayers.Where(p => p.TeamId == ev.TournamentTeamId.Value).Select(p => p.StudentId);
            students = await _db.Students
                .Where(s => s.AcademyId == academyId && s.IsActive && !s.IsDeleted && roster.Contains(s.Id))
                .ToListAsync();
        }
        else
        {
            if (!categoryIds.Any()) return 0; // No categories assigned

            // Get all active students in these categories
            students = await _db.Students
                .Where(s => s.AcademyId == academyId && s.IsActive && !s.IsDeleted && categoryIds.Contains(s.CategoryId))
                .ToListAsync();
        }

        // Get existing calls
        var existingCallStudentIds = await _db.EventCalls
            .Where(c => c.EventId == eventId)
            .Select(c => c.StudentId)
            .ToListAsync();

        var newCalls = new List<EventCall>();
        foreach (var s in students)
        {
            if (!existingCallStudentIds.Contains(s.Id))
            {
                newCalls.Add(new EventCall
                {
                    AcademyId = academyId,
                    EventId = eventId,
                    StudentId = s.Id,
                    IsConfirmed = null, // Pending
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }

        if (newCalls.Any())
        {
            _db.EventCalls.AddRange(newCalls);
            // Solo se avisa de partidos por jugar. StartTime guarda la hora de pared de la academia.
            if (ev.StartTime >= AcademyClock.WallNow)
            {
                var title = ev.Title.Length <= 200 ? ev.Title : ev.Title[..200];
                var firstNames = students.ToDictionary(s => s.Id, s => s.FirstName);
                _db.FamilyNotices.AddRange(newCalls.Select(call => new FamilyNotice
                {
                    AcademyId = academyId,
                    StudentId = call.StudentId,
                    EventId = eventId,
                    Type = FamilyNoticeType.EventCall,
                    Title = $"Convocatoria de {firstNames[call.StudentId]}",
                    Body = $"{title} · {ev.StartTime:dd/MM HH:mm}. Confirma su asistencia en la app."
                }));
            }
            await _db.SaveChangesAsync();
        }

        return newCalls.Count;
    }

    /// <summary>
    /// Respuesta a una convocatoria. La familia responde UNA sola vez (Asistirá / No asistirá): después la respuesta
    /// queda fija y solo el personal la corrige (queda en auditoría). Repetir la misma respuesta no es error
    /// (reintento sin señal).
    /// </summary>
    public async Task<EventCallDto> UpdateEventCallStatusAsync(Guid academyId, Guid eventCallId, bool? isConfirmed, bool fromFamily = false)
    {
        var call = await _db.EventCalls
            .Include(c => c.Student)
            .ThenInclude(s => s.Category)
            .FirstOrDefaultAsync(c => c.AcademyId == academyId && c.Id == eventCallId)
            ?? throw new KeyNotFoundException("Convocatoria no encontrada.");

        if (fromFamily)
        {
            if (isConfirmed == null) throw new InvalidOperationException("Elige si asistirá o no asistirá.");
            if (call.IsConfirmed != null && call.IsConfirmed != isConfirmed) throw new InvalidOperationException(CallAnswerLockedMessage);
        }

        if (call.IsConfirmed != isConfirmed)
        {
            var previous = call.IsConfirmed;
            call.IsConfirmed = isConfirmed;
            call.UpdatedAt = DateTime.UtcNow;
            if (!fromFamily)
                _audit?.Add(academyId, "calls.answer.set", nameof(EventCall), call.Id,
                    new { call.EventId, call.StudentId, previous, isConfirmed });
            await _db.SaveChangesAsync();
        }

        return new EventCallDto
        {
            Id              = call.Id,
            EventId         = call.EventId,
            StudentId       = call.StudentId,
            StudentName     = call.Student.FirstName + " " + call.Student.LastName,
            StudentCategory = call.Student.Category.Name,
            IsConfirmed     = call.IsConfirmed,
            CreatedAt       = call.CreatedAt
        };
    }

    // =========================================================
    // PRIVATE HELPERS
    // =========================================================
    private static EventDto MapToDto(Event e) => new()
    {
        Id             = e.Id,
        Title          = e.Title,
        Description    = e.Description,
        Type           = e.Type,
        TypeLabel      = GetTypeLabel(e.Type),
        StartTime      = e.StartTime,
        EndTime        = e.EndTime,
        HeadquarterId  = e.HeadquarterId,
        HeadquarterName = e.Headquarter?.Name,
        CategoryId     = e.CategoryId,
        CategoryName   = e.Category?.Name,
        CategoryIds    = e.CategoryIds ?? new List<Guid>(),
        TeacherId      = e.TeacherId,
        TeacherName    = e.Teacher is null ? null : $"{e.Teacher.FirstName} {e.Teacher.LastName}",
        TournamentId   = e.TournamentId,
        TournamentName = e.Tournament?.Name,
        OpponentTeam   = e.OpponentTeam,
        TournamentTeamId = e.TournamentTeamId,
        Round          = e.Round,
        CallTime       = e.CallTime,
        Location       = e.Location,
        MatchStatus    = e.MatchStatus.HasValue ? (int)e.MatchStatus.Value : null,
        TimePending    = e.TimePending,
        CoachFee       = e.CoachFee,
        SeriesId       = e.SeriesId,
        GoalsFor       = e.GoalsFor,
        GoalsAgainst   = e.GoalsAgainst,
        MatchNotes     = e.MatchNotes,
        AttendanceClosed = e.AttendanceClosed,
        IsVirtual      = false
    };

    private static string GetTypeLabel(EventType t) => t switch
    {
        EventType.Training       => "Entrenamiento",
        EventType.FriendlyMatch  => "Amistoso",
        EventType.TournamentMatch => "Torneo",
        EventType.Birthday       => "Cumpleaños",
        _                        => "Evento"
    };

    /// <summary>
    /// Generates in-memory birthday EventDtos for students and staff whose
    /// birthday falls in the requested month (projected to the current year).
    /// </summary>
    private async Task<List<EventDto>> BuildBirthdayEventsAsync(Guid academyId, int year, int month, List<Guid>? assignedCategoryIds = null)
    {
        var birthdays = new List<EventDto>();

        // Students
        var studentsQuery = _db.Students
            .Where(s => s.AcademyId == academyId && s.IsActive
                     && s.DateOfBirth.HasValue && s.DateOfBirth.Value.Month == month);

        if (assignedCategoryIds != null)
        {
            studentsQuery = studentsQuery.Where(s => assignedCategoryIds.Contains(s.CategoryId));
        }

        var students = await studentsQuery
            .Select(s => new
            {
                s.Id,
                Name = s.FirstName + " " + s.LastName,
                BirthDate = (DateTime?)s.DateOfBirth
            })
            .ToListAsync();

        foreach (var s in students)
        {
            if (s.BirthDate is null) continue;
            var day = new DateTime(year, month, s.BirthDate.Value.Day, 0, 0, 0, DateTimeKind.Utc);
            birthdays.Add(new EventDto
            {
                Id        = Guid.NewGuid(), // virtual – not persisted
                Title     = $"🎂 Cumpleaños: {s.Name}",
                Type      = EventType.Birthday,
                TypeLabel = "Cumpleaños",
                StartTime = day,
                EndTime   = day.AddHours(1),
                IsVirtual = true
            });
        }

        // Staff / Users
        var staff = await _db.Users
            .Where(u => u.AcademyId == academyId
                     && u.BirthDate != null
                     && u.BirthDate.Value.Month == month)
            .Select(u => new
            {
                u.Id,
                Name = u.FirstName + " " + u.LastName,
                u.BirthDate
            })
            .ToListAsync();

        foreach (var u in staff)
        {
            if (u.BirthDate is null) continue;
            var day = new DateTime(year, month, u.BirthDate.Value.Day, 0, 0, 0, DateTimeKind.Utc);
            birthdays.Add(new EventDto
            {
                Id        = Guid.NewGuid(),
                Title     = $"🎂 Cumpleaños: {u.Name} (Staff)",
                Type      = EventType.Birthday,
                TypeLabel = "Cumpleaños",
                StartTime = day,
                EndTime   = day.AddHours(1),
                IsVirtual = true
            });
        }

        return birthdays;
    }

    // =========================================================
    // Phase 3 — Mobile App: GetMobileEventsAsync
    // =========================================================

    /// <summary>
    /// Returns upcoming events for the mobile calendar (current month + next month),
    /// mapped to MobileEventDto (YYYY-MM-DD dates, HH:mm times, type-key strings).
    /// </summary>
    public async Task<List<MobileEventDto>> GetMobileEventsAsync(
        Guid academyId,
        Guid? categoryId = null,
        Guid? headquarterId = null,
        Guid? userId = null,
        string userRole = "",
        Guid? studentId = null)
    {
        var now  = AcademyClock.WallNow; // eventos en hora de pared
        var from = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-6);
        var to   = from.AddMonths(12); // cover -6 to +6 months

        var query = _db.Events
            .Include(e => e.Category)
            .Include(e => e.Headquarter)
            .Where(e =>
                e.AcademyId == academyId &&
                !e.IsDeleted &&
                e.StartTime >= from &&
                e.StartTime < to);

        List<Guid>? birthdayCategoryFilter = null;
        List<Guid>? staffCategoryIds = null;

        if (userRole == "Staff" && userId.HasValue)
        {
            // Staff: ve solo eventos de las categorías que tiene asignadas,
            // o donde él es el entrenador (TeacherId)
            var userWithCategories = await _db.Users
                .Include(u => u.AssignedCategories)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (userWithCategories != null && userWithCategories.AssignedCategories.Any())
            {
                staffCategoryIds = userWithCategories.AssignedCategories.Select(c => c.Id).ToList();
                birthdayCategoryFilter = staffCategoryIds;
                // SQL filter only by TeacherId (CategoryIds checked in-memory below)
                query = query.Where(e =>
                    e.CategoryId.HasValue || e.CategoryIds != null || e.TeacherId == userId.Value);
            }
            else
            {
                // Staff sin categorías: solo ve eventos donde es el entrenador
                query = query.Where(e => e.TeacherId == userId.Value);
                birthdayCategoryFilter = new List<Guid>(); // sin cumpleaños
            }
        }
        else
        {
            // Student / Admin: no SQL restriction on HQ/Category here (applied in-memory)
            if (headquarterId.HasValue)
                query = query.Where(e => e.HeadquarterId == headquarterId || e.HeadquarterId == null);
            if (categoryId.HasValue)
                birthdayCategoryFilter = new List<Guid> { categoryId.Value };
        }

        var dbEvents = await query.Include(e => e.Tournament).OrderBy(e => e.StartTime).ToListAsync();
        var allEvents = dbEvents;

        // ── In-memory category filtering (CategoryIds uses ValueConverter → can't go to SQL) ──
        if (userRole == "Student" && categoryId.HasValue)
        {
            dbEvents = dbEvents.Where(e =>
                e.CategoryId == null ||
                e.CategoryId == categoryId.Value ||
                (e.CategoryIds != null && e.CategoryIds.Contains(categoryId.Value))
            ).ToList();
        }
        else if (userRole == "Staff" && staffCategoryIds != null)
        {
            var uid = userId!.Value;
            dbEvents = dbEvents.Where(e =>
                e.TeacherId == uid ||
                (e.CategoryId.HasValue && staffCategoryIds.Contains(e.CategoryId.Value)) ||
                (e.CategoryIds != null && e.CategoryIds.Any(c => staffCategoryIds.Contains(c)))
            ).ToList();
        }
        else if (categoryId.HasValue) // Admin with category filter
        {
            dbEvents = dbEvents.Where(e =>
                e.CategoryId == null ||
                e.CategoryId == categoryId.Value ||
                (e.CategoryIds != null && e.CategoryIds.Contains(categoryId.Value))
            ).ToList();
        }

        dbEvents = await ApplyFamilyTeamMatchesAsync(academyId, allEvents, dbEvents, userId, userRole, studentId);
        var result = dbEvents.Select(e => MapToMobileDto(e)).ToList();

        // Add virtual birthday events for the full 12 month range
        for (int mOffset = 0; mOffset < 12; mOffset++)
        {
            var target = from.AddMonths(mOffset);
            var bdays  = await BuildBirthdayEventsAsync(academyId, target.Year, target.Month, birthdayCategoryFilter);
            result.AddRange(bdays.Select(b => new MobileEventDto
            {
                Id       = b.Id.ToString(),
                Title    = b.Title,
                Date     = b.StartTime.ToString("yyyy-MM-dd"),
                Type     = "Birthday",
                AllDay   = true,
                Category = b.CategoryName,
            }));
        }

        return result.OrderBy(e => e.Date).ThenBy(e => e.StartTime).ToList();
    }

    // =========================================================
    // Phase 3 — Mobile App: GetNextEventAsync
    // =========================================================

    /// <summary>
    /// Returns the next upcoming event in human-readable format for the dashboard hero card.
    /// </summary>
    public async Task<NextEventDto?> GetNextEventAsync(
        Guid academyId,
        Guid? categoryId = null,
        Guid? userId = null,
        string userRole = "",
        Guid? studentId = null)
    {
        var now = AcademyClock.WallNow; // eventos en hora de pared

        var query = _db.Events
            .Include(e => e.Headquarter)
            .Include(e => e.Category)
            .Where(e =>
                e.AcademyId == academyId &&
                !e.IsDeleted &&
                e.StartTime >= now);

        // Load next events in-memory to support CategoryIds multi-category filter
        List<Guid>? nextStaffCategoryIds = null;
        if (userRole == "Staff" && userId.HasValue)
        {
            var userWithCategories = await _db.Users
                .Include(u => u.AssignedCategories)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (userWithCategories != null && userWithCategories.AssignedCategories.Any())
                nextStaffCategoryIds = userWithCategories.AssignedCategories.Select(c => c.Id).ToList();
            else
                query = query.Where(e => e.TeacherId == userId.Value);
        }

        var candidateEvents = await query.OrderBy(e => e.StartTime).ToListAsync();

        // In-memory filter for CategoryIds
        IEnumerable<Event> filtered = candidateEvents;
        if (userRole == "Student" && categoryId.HasValue)
        {
            filtered = candidateEvents.Where(e =>
                e.CategoryId == null ||
                e.CategoryId == categoryId.Value ||
                (e.CategoryIds != null && e.CategoryIds.Contains(categoryId.Value)));
        }
        else if (userRole == "Staff" && nextStaffCategoryIds != null)
        {
            var uid = userId!.Value;
            filtered = candidateEvents.Where(e =>
                e.TeacherId == uid ||
                (e.CategoryId.HasValue && nextStaffCategoryIds.Contains(e.CategoryId.Value)) ||
                (e.CategoryIds != null && e.CategoryIds.Any(c => nextStaffCategoryIds.Contains(c))));
        }
        else if (categoryId.HasValue)
        {
            filtered = candidateEvents.Where(e =>
                e.CategoryId == null ||
                e.CategoryId == categoryId.Value ||
                (e.CategoryIds != null && e.CategoryIds.Contains(categoryId.Value)));
        }

        var next = (await ApplyFamilyTeamMatchesAsync(academyId, candidateEvents, filtered, userId, userRole, studentId)).FirstOrDefault(e => !e.TimePending);

        if (next is null) return null;

        // Build human-readable date string
        var localTime = next.StartTime; // Keep as UTC; mobile will adjust if needed
        var today     = now.Date;
        var eventDay  = localTime.Date;

        string dateStr;
        if (eventDay == today)
            dateStr = $"Hoy, {localTime:HH:mm} hrs";
        else if (eventDay == today.AddDays(1))
            dateStr = $"Mañana, {localTime:HH:mm} hrs";
        else
            dateStr = $"{localTime.ToString("dddd d 'de' MMMM", Culture.Es)}, {localTime:HH:mm} hrs";

        return new NextEventDto
        {
            Title    = next.Title,
            Date     = dateStr,
            Location = next.Location ?? next.Headquarter?.Name ?? "Sede Principal",
            Type     = MapEventTypeKey(next.Type),
        };
    }

    // =========================================================
    // PRIVATE HELPERS (Phase 3)
    // =========================================================

    private static MobileEventDto MapToMobileDto(Event e) => new()
    {
        Id          = e.Id.ToString(),
        Title       = e.Title,
        Date        = e.StartTime.ToString("yyyy-MM-dd"),
        StartTime   = e.TimePending ? null : e.StartTime.ToString("HH:mm"),
        EndTime     = e.TimePending ? null : e.EndTime.ToString("HH:mm"),
        Type        = MapEventTypeKey(e.Type),
        Location    = e.Location ?? e.Headquarter?.Name,
        Category    = e.Category?.Name,
        Description = e.Description,
        AllDay      = false,
        CallTime    = e.CallTime?.ToString("HH:mm"),
        Opponent    = e.OpponentTeam,
        Round       = e.Round,
        Tournament  = e.Tournament?.Name,
        MatchStatus = e.MatchStatus.HasValue ? (int)e.MatchStatus.Value : null,
        TimePending = e.TimePending,
        GoalsFor    = e.GoalsFor,
        GoalsAgainst = e.GoalsAgainst,
    };

    /// <summary>
    /// Familias: un partido de equipo de torneo solo aparece a sus convocados, aunque sean de otra
    /// categoría (refuerzos) y aunque su categoría tenga otro equipo en el mismo torneo.
    /// </summary>
    private async Task<List<Event>> ApplyFamilyTeamMatchesAsync(
        Guid academyId, List<Event> all, IEnumerable<Event> filtered, Guid? userId, string userRole, Guid? studentId)
    {
        if (userRole is not ("Student" or "Guardian") || !userId.HasValue) return filtered.ToList();
        var teamEventIds = all.Where(e => e.TournamentTeamId.HasValue).Select(e => e.Id).ToList();
        if (teamEventIds.Count == 0) return filtered.ToList();

        var uid = userId.Value;
        var mine = _db.Students.Where(s => s.AcademyId == academyId && (s.GuardianId == uid || s.UserId == uid));
        if (studentId.HasValue) mine = mine.Where(s => s.Id == studentId.Value);
        var mineIds = mine.Select(s => s.Id);
        var called = (await _db.EventCalls
                .Where(c => teamEventIds.Contains(c.EventId) && mineIds.Contains(c.StudentId))
                .Select(c => c.EventId).ToListAsync())
            .ToHashSet();

        var result = filtered.Where(e => !e.TournamentTeamId.HasValue || called.Contains(e.Id)).ToList();
        var shown = result.Select(e => e.Id).ToHashSet();
        result.AddRange(all.Where(e => called.Contains(e.Id) && !shown.Contains(e.Id)));
        return result.OrderBy(e => e.StartTime).ToList();
    }

    private static string MapEventTypeKey(EventType t) => t switch
    {
        EventType.Training        => "Training",
        EventType.FriendlyMatch   => "Tournament",
        EventType.TournamentMatch => "Tournament",
        EventType.Birthday        => "Birthday",
        _                         => "Other",
    };
}
