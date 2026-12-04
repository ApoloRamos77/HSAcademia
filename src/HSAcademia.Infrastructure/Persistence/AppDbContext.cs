using HSAcademia.Domain.Entities;
using HSAcademia.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HSAcademia.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // =====================================================================
    // DbSets
    // =====================================================================
    public DbSet<Academy> Academies => Set<Academy>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AcademyRegistrationRequest> RegistrationRequests => Set<AcademyRegistrationRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<PayScale> PayScales => Set<PayScale>();
    public DbSet<StaffPaymentLine> StaffPaymentLines => Set<StaffPaymentLine>();
    public DbSet<StaffAdvance> StaffAdvances => Set<StaffAdvance>();
    public DbSet<Headquarter> Headquarters => Set<Headquarter>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<AcademyRole> AcademyRoles => Set<AcademyRole>();
    public DbSet<DeviceToken> DeviceTokens => Set<DeviceToken>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentMedicalRecord> StudentMedicalRecords => Set<StudentMedicalRecord>();
    public DbSet<StudentNutritionRecord> StudentNutritionRecords => Set<StudentNutritionRecord>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSale> ProductSales => Set<ProductSale>();
    public DbSet<AcademyFinancialConfig> AcademyFinancialConfigs => Set<AcademyFinancialConfig>();
    public DbSet<PaymentRecord> PaymentRecords => Set<PaymentRecord>();
    public DbSet<PaymentInstallment> PaymentInstallments => Set<PaymentInstallment>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<StaffAttendance> StaffAttendances => Set<StaffAttendance>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<TournamentTeam> TournamentTeams => Set<TournamentTeam>();
    public DbSet<TournamentPlayer> TournamentPlayers => Set<TournamentPlayer>();
    public DbSet<TournamentFee> TournamentFees => Set<TournamentFee>();
    public DbSet<TournamentCharge> TournamentCharges => Set<TournamentCharge>();
    public DbSet<TournamentAuthorization> TournamentAuthorizations => Set<TournamentAuthorization>();
    public DbSet<TournamentSuspension> TournamentSuspensions => Set<TournamentSuspension>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventCall> EventCalls => Set<EventCall>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<FinancialPeriod> FinancialPeriods => Set<FinancialPeriod>();
    public DbSet<PaymentProof> PaymentProofs => Set<PaymentProof>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<ReceiptLine> ReceiptLines => Set<ReceiptLine>();
    public DbSet<ReceiptPayment> ReceiptPayments => Set<ReceiptPayment>();
    public DbSet<FamilyNotice> FamilyNotices => Set<FamilyNotice>();
    public DbSet<StaffNotice> StaffNotices => Set<StaffNotice>();
    public DbSet<DiscountRule> DiscountRules => Set<DiscountRule>();
    public DbSet<ReferralCampaign> ReferralCampaigns => Set<ReferralCampaign>();
    public DbSet<Referral> Referrals => Set<Referral>();
    public DbSet<ReferralBenefit> ReferralBenefits => Set<ReferralBenefit>();
    public DbSet<CashHandover> CashHandovers => Set<CashHandover>();
    public DbSet<StudentEvaluation> StudentEvaluations => Set<StudentEvaluation>();
    public DbSet<MatchPlayerStat> MatchPlayerStats => Set<MatchPlayerStat>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<PettyCash> PettyCashes => Set<PettyCash>();
    public DbSet<PettyCashTransaction> PettyCashTransactions => Set<PettyCashTransaction>();
    public DbSet<StaffPayment> StaffPayments => Set<StaffPayment>();
    public DbSet<FinancialGoal> FinancialGoals => Set<FinancialGoal>();
    public DbSet<MonthlyClosing> MonthlyClosings => Set<MonthlyClosing>();

    // =====================================================================
    // Model configuration
    // =====================================================================
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ----------------------------------------------------------------
        // Academy
        // ----------------------------------------------------------------
        modelBuilder.Entity<Academy>(entity =>
        {
            entity.ToTable("academies");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.SlugName).HasColumnName("slug_name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(2000);
            entity.Property(e => e.ContactEmail).HasColumnName("contact_email").HasMaxLength(200).IsRequired();
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone").HasMaxLength(50);
            entity.Property(e => e.LogoUrl).HasColumnName("logo_url").HasMaxLength(500);
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(500);
            entity.Property(e => e.ReceiptAddress).HasColumnName("receipt_address").HasMaxLength(200);
            entity.Property(e => e.ReceiptPhone).HasColumnName("receipt_phone").HasMaxLength(50);
            entity.Property(e => e.NotifyMatchEnabled).HasColumnName("notify_match_enabled");
            entity.Property(e => e.NotifyMatchHoursBefore).HasColumnName("notify_match_hours_before");
            entity.Property(e => e.NotifyMatchNoTimeHour).HasColumnName("notify_match_no_time_hour");
            entity.Property(e => e.NotifyBirthdayEnabled).HasColumnName("notify_birthday_enabled");
            entity.Property(e => e.NotifyBirthdayHour).HasColumnName("notify_birthday_hour");
            entity.Property(e => e.NotifyBirthdayStaff).HasColumnName("notify_birthday_staff");
            entity.Property(e => e.BirthdayMessage).HasColumnName("birthday_message").HasMaxLength(300);
            entity.Property(e => e.City).HasColumnName("city").HasMaxLength(100);
            entity.Property(e => e.Country).HasColumnName("country").HasMaxLength(100);
            entity.Property(e => e.Website).HasColumnName("website").HasMaxLength(300);
            entity.Property(e => e.Sport).HasColumnName("sport").HasMaxLength(100);
            entity.Property(e => e.Status).HasColumnName("status")
                  .HasConversion<int>()
                  .HasDefaultValue(AcademyStatus.Pending);
            entity.Property(e => e.RejectionReason).HasColumnName("rejection_reason").HasMaxLength(1000);
            entity.Property(e => e.SuspensionReason).HasColumnName("suspension_reason").HasMaxLength(1000);
            entity.Property(e => e.SuspendedAt).HasColumnName("suspended_at");
            entity.Property(e => e.ApprovedAt).HasColumnName("approved_at");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.SlugName).IsUnique();
            entity.HasIndex(e => e.AcademyId).IsUnique();
            entity.HasIndex(e => e.Status);

            // Soft-delete global filter
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // ----------------------------------------------------------------
        // User
        // ----------------------------------------------------------------
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id");   // nullable = SuperAdmin
            entity.Property(e => e.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(200).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(500).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(50);
            entity.Property(e => e.AvatarUrl).HasColumnName("avatar_url").HasMaxLength(500);
            entity.Property(e => e.Role).HasColumnName("role").HasConversion<int>();
            entity.Property(e => e.Status).HasColumnName("status")
                  .HasConversion<int>()
                  .HasDefaultValue(UserStatus.Active);
            entity.Property(e => e.SuspensionReason).HasColumnName("suspension_reason").HasMaxLength(1000);
            entity.Property(e => e.SuspendedAt).HasColumnName("suspended_at");
            entity.Property(e => e.PasswordResetToken).HasColumnName("password_reset_token").HasMaxLength(500);
            entity.Property(e => e.PasswordResetExpiry).HasColumnName("password_reset_expiry");
            entity.Property(e => e.MustChangePassword).HasColumnName("must_change_password").HasDefaultValue(false);
            entity.Property(e => e.LastLoginAt).HasColumnName("last_login_at");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.Property(e => e.PaymentType).HasColumnName("payment_type").HasConversion<int>().HasDefaultValue(StaffPaymentType.Monthly);
            entity.Property(e => e.PaymentRate).HasColumnName("payment_rate").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.PayFrequency).HasColumnName("pay_frequency").HasConversion<int>().HasDefaultValue(PayFrequency.Monthly);
            entity.Property(e => e.PayScaleId).HasColumnName("pay_scale_id");

            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => e.Role);

            // Soft-delete global filter
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Relationship to Academy
            entity.HasOne(e => e.Academy)
                  .WithMany(a => a.Users)
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)     // FK references academy_id (tenant discriminator)
                  .OnDelete(DeleteBehavior.Restrict)
                  .IsRequired(false);

            entity.Property(e => e.IsOwner).HasColumnName("is_owner").HasDefaultValue(false);
            entity.HasIndex(e => e.AcademyId, "IX_users_single_owner").IsUnique().HasFilter("is_owner AND NOT is_deleted");

            // Roles asignados al personal (varios: los permisos se suman)
            entity.HasMany(e => e.AssignedRoles)
                  .WithMany(r => r.Users)
                  .UsingEntity<Dictionary<string, object>>(
                      "user_academy_roles",
                      r => r.HasOne<AcademyRole>().WithMany().HasForeignKey("academy_role_id").OnDelete(DeleteBehavior.Cascade),
                      l => l.HasOne<User>().WithMany().HasForeignKey("user_id").OnDelete(DeleteBehavior.Cascade));

            // Relationship to Headquarter
            entity.HasOne(e => e.Headquarter)
                  .WithMany(h => h.Users)
                  .HasForeignKey(e => e.HeadquarterId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);

            // Sedes asignadas al personal (varias)
            entity.HasMany(e => e.AssignedHeadquarters)
                  .WithMany(h => h.AssignedUsers)
                  .UsingEntity<Dictionary<string, object>>(
                      "user_headquarters",
                      r => r.HasOne<Headquarter>().WithMany().HasForeignKey("headquarter_id").OnDelete(DeleteBehavior.Cascade),
                      l => l.HasOne<User>().WithMany().HasForeignKey("user_id").OnDelete(DeleteBehavior.Cascade));
        });

        // ----------------------------------------------------------------
        // Headquarter
        // ----------------------------------------------------------------
        modelBuilder.Entity<Headquarter>(entity =>
        {
            entity.ToTable("headquarters");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(500);
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone").HasMaxLength(50);
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.AcademyId);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany(a => a.Headquarters)
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // Category
        // ----------------------------------------------------------------
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.HeadquarterId).HasColumnName("headquarter_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.StartDateOfBirth).HasColumnName("start_date_of_birth");
            entity.Property(e => e.EndDateOfBirth).HasColumnName("end_date_of_birth");
            entity.Property(e => e.IsFree).HasColumnName("is_free").HasDefaultValue(false);
            entity.Property(e => e.SessionFee).HasColumnName("session_fee").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.PackageSessions).HasColumnName("package_sessions");
            entity.Property(e => e.PackagePrice).HasColumnName("package_price").HasColumnType("numeric(10,2)");
            entity.Property(e => e.MinAge).HasColumnName("min_age");
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.AcademyId);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany(a => a.Categories)
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Headquarter)
                  .WithMany(h => h.Categories)
                  .HasForeignKey(e => e.HeadquarterId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // AcademyRole
        // ----------------------------------------------------------------
        modelBuilder.Entity<AcademyRole>(entity =>
        {
            entity.ToTable("academy_roles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SystemKey).HasColumnName("system_key").HasMaxLength(50);
            entity.HasIndex(e => new { e.AcademyId, e.SystemKey }, "IX_academy_roles_system_key").IsUnique().HasFilter("system_key IS NOT NULL");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(e => e.Permissions)
                  .HasColumnName("permissions")
                  .HasColumnType("jsonb")
                  .HasDefaultValueSql("'[]'::jsonb")
                  .HasConversion(
                      v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                      v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new List<string>()
                  );
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.AcademyId);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany(a => a.Roles)
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // AcademyRegistrationRequest
        // ----------------------------------------------------------------
        modelBuilder.Entity<AcademyRegistrationRequest>(entity =>
        {
            entity.ToTable("academy_registration_requests");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyName).HasColumnName("academy_name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(2000);
            entity.Property(e => e.ContactName).HasColumnName("contact_name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.ContactEmail).HasColumnName("contact_email").HasMaxLength(200).IsRequired();
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone").HasMaxLength(50);
            entity.Property(e => e.City).HasColumnName("city").HasMaxLength(100);
            entity.Property(e => e.Country).HasColumnName("country").HasMaxLength(100);
            entity.Property(e => e.Sport).HasColumnName("sport").HasMaxLength(100);
            entity.Property(e => e.Website).HasColumnName("website").HasMaxLength(300);
            entity.Property(e => e.AdditionalInfo).HasColumnName("additional_info").HasMaxLength(3000);
            entity.Property(e => e.Status).HasColumnName("status")
                  .HasConversion<int>()
                  .HasDefaultValue(RegistrationRequestStatus.Pending);
            entity.Property(e => e.ReviewNotes).HasColumnName("review_notes").HasMaxLength(2000);
            entity.Property(e => e.ReviewedByUserId).HasColumnName("reviewed_by_user_id");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.CreatedAcademyId).HasColumnName("created_academy_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ContactEmail);

            entity.HasOne(e => e.CreatedAcademy)
                  .WithMany(a => a.RegistrationRequests)
                  .HasForeignKey(e => e.CreatedAcademyId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);
        });

        // ----------------------------------------------------------------
        // AuditLog
        // ----------------------------------------------------------------
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("audit_logs");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Action).HasColumnName("action").HasMaxLength(200).IsRequired();
            entity.Property(e => e.EntityType).HasColumnName("entity_type").HasMaxLength(100);
            entity.Property(e => e.EntityId).HasColumnName("entity_id").HasMaxLength(100);
            entity.Property(e => e.OldValues).HasColumnName("old_values").HasColumnType("jsonb");
            entity.Property(e => e.NewValues).HasColumnName("new_values").HasColumnType("jsonb");
            entity.Property(e => e.IpAddress).HasColumnName("ip_address").HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasColumnName("user_agent").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.CreatedAt);

            entity.HasOne(e => e.User)
                  .WithMany(u => u.AuditLogs)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);
        });

        // ----------------------------------------------------------------
        // Product
        // ----------------------------------------------------------------
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(e => e.ProductCategory).HasColumnName("product_category").HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnName("price").HasColumnType("numeric(10,2)").IsRequired();
            // Token de concurrencia: dos ventas simultáneas no pueden vender la misma última unidad.
            entity.Property(e => e.Stock).HasColumnName("stock").IsRequired().IsConcurrencyToken();
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // ProductSale
        // ----------------------------------------------------------------
        modelBuilder.Entity<ProductSale>(entity =>
        {
            entity.ToTable("product_sales");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.ProductId).HasColumnName("product_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity").IsRequired();
            entity.Property(e => e.UnitPrice).HasColumnName("unit_price").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.TotalPrice).HasColumnName("total_price").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.SaleDate).HasColumnName("sale_date");  // No default: value always set explicitly from service
            entity.Property(e => e.ReceiptNumber).HasColumnName("receipt_number").HasMaxLength(20);

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Product)
                  .WithMany()
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Student)
                  .WithMany()
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ----------------------------------------------------------------
        // AcademyFinancialConfig
        // ----------------------------------------------------------------
        modelBuilder.Entity<AcademyFinancialConfig>(entity =>
        {
            entity.ToTable("academy_financial_configs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.DefaultPaymentDay).HasColumnName("default_payment_day").IsRequired().HasDefaultValue(5);
            entity.Property(e => e.LateFeeAmount).HasColumnName("late_fee_amount").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            // Dos cajeros cobrando a la vez no pueden obtener el mismo número de recibo.
            entity.Property(e => e.CurrentReceiptNumber).IsConcurrencyToken();

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            entity.HasOne(e => e.Academy)
                  .WithOne()
                  .HasForeignKey<AcademyFinancialConfig>(e => e.AcademyId)
                  .HasPrincipalKey<Academy>(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // PaymentRecord
        // ----------------------------------------------------------------
        modelBuilder.Entity<PaymentRecord>(entity =>
        {
            entity.ToTable("payment_records");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.DueDate).HasColumnName("due_date").IsRequired();
            entity.Property(e => e.PeriodYear).HasColumnName("period_year");
            entity.Property(e => e.PeriodMonth).HasColumnName("period_month");
            entity.HasIndex(e => new { e.AcademyId, e.StudentId, e.Type, e.PeriodYear, e.PeriodMonth });
            entity.Property(e => e.IsPaid).HasColumnName("is_paid").HasDefaultValue(false);
            entity.Property(e => e.PaidDate).HasColumnName("paid_date");
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<int>().IsRequired();
            entity.Property(e => e.ProductSaleId).HasColumnName("product_sale_id");

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Student)
                  .WithMany()
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ProductSale)
                  .WithMany()
                  .HasForeignKey(e => e.ProductSaleId)
                  .OnDelete(DeleteBehavior.SetNull);

            // Installments
            // Token de concurrencia: dos cobros simultáneos sobre la misma deuda no pueden pisarse el saldo.
            entity.Property(e => e.AmountPaid).HasColumnName("amount_paid").HasColumnType("numeric(10,2)").HasDefaultValue(0m).IsConcurrencyToken();
            entity.Property(e => e.IsProrated).HasColumnName("is_prorated").HasDefaultValue(false);
            entity.Property(e => e.ProratedStartDate).HasColumnName("prorated_start_date");
            entity.Property(e => e.ProratedTotalDays).HasColumnName("prorated_total_days");
            entity.Property(e => e.ProratedDaysCharged).HasColumnName("prorated_days_charged");
            entity.Property(e => e.SessionDate).HasColumnName("session_date");
            entity.Property(e => e.ReferralDiscount).HasColumnName("referral_discount").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.SessionCreditAmount).HasColumnName("session_credit_amount").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.SessionCreditUsedById).HasColumnName("session_credit_used_by_id");
            entity.Property(e => e.SessionCreditApplied).HasColumnName("session_credit_applied").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.SessionEventId).HasColumnName("session_event_id");
            entity.Property(e => e.SessionsCount).HasColumnName("sessions_count");
            entity.Property(e => e.ExclusionType).HasColumnName("exclusion_type").HasConversion<int>().HasDefaultValue(ExclusionType.None);
            entity.Property(e => e.ExclusionNote).HasColumnName("exclusion_note").HasMaxLength(500);
            entity.Property(e => e.DiscountDetail).HasColumnName("discount_detail").HasMaxLength(200);
            entity.Property(e => e.RegularizedAt).HasColumnName("regularized_at");
            entity.Property(e => e.RegularizedByUserId).HasColumnName("regularized_by_user_id");
            entity.Property(e => e.RegularizedByName).HasColumnName("regularized_by_name").HasMaxLength(200);
            entity.Property(e => e.RegularizationNote).HasColumnName("regularization_note").HasMaxLength(500);
            entity.Property(e => e.LateFeeAmount).HasColumnName("late_fee_amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.LateFeeRecordId).HasColumnName("late_fee_record_id");

            entity.HasMany(e => e.Installments)
                  .WithOne(i => i.PaymentRecord)
                  .HasForeignKey(i => i.PaymentRecordId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ----------------------------------------------------------------
        // PaymentInstallment
        // ----------------------------------------------------------------
        modelBuilder.Entity<PaymentInstallment>(entity =>
        {
            entity.ToTable("payment_installments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PaymentRecordId).HasColumnName("payment_record_id").IsRequired();
            entity.Property(e => e.AmountPaid).HasColumnName("amount_paid").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.PaidAt).HasColumnName("paid_at").IsRequired();
            entity.Property(e => e.Method).HasColumnName("method").HasConversion<int>().HasDefaultValue(PaymentMethod.Cash);
            entity.Property(e => e.OperationNumber).HasColumnName("operation_number").HasMaxLength(100);
            entity.Property(e => e.VoucherUrl).HasColumnName("voucher_url").HasMaxLength(500);
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => e.PaymentRecordId);
        });

        // ----------------------------------------------------------------
        // Attendance
        // ----------------------------------------------------------------
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.ToTable("attendances");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.Date).HasColumnName("date").HasColumnType("date").IsRequired();
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>().IsRequired();
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.Source).HasColumnName("source").HasConversion<int?>();
            entity.Property(e => e.MarkedByUserId).HasColumnName("marked_by_user_id");
            entity.Property(e => e.MarkedByName).HasColumnName("marked_by_name").HasMaxLength(200);
            entity.Property(e => e.MarkedAt).HasColumnName("marked_at");

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            // Un alumno puede tener varias asistencias el mismo día (entrenamiento + partido),
            // pero solo una por evento.
            entity.HasIndex(e => new { e.StudentId, e.Date });
            entity.HasIndex(e => new { e.StudentId, e.EventId }).IsUnique().HasFilter("event_id IS NOT NULL");
            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => e.EventId);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Student)
                  .WithMany()
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Event)
                  .WithMany()
                  .HasForeignKey(e => e.EventId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);
        });

        // ----------------------------------------------------------------
        // StaffAttendance
        // ----------------------------------------------------------------
        modelBuilder.Entity<PayScale>(entity =>
        {
            entity.ToTable("pay_scales");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Unit).HasColumnName("unit").HasConversion<int>();
            entity.Property(e => e.Tiers).HasColumnName("tiers").HasColumnType("jsonb")
                  .HasConversion(
                      v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                      v => System.Text.Json.JsonSerializer.Deserialize<List<PayTier>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<PayTier>(),
                      new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<PayTier>>(
                          (a, b) => System.Text.Json.JsonSerializer.Serialize(a, (System.Text.Json.JsonSerializerOptions?)null) == System.Text.Json.JsonSerializer.Serialize(b, (System.Text.Json.JsonSerializerOptions?)null),
                          v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null).GetHashCode(),
                          v => System.Text.Json.JsonSerializer.Deserialize<List<PayTier>>(System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null), (System.Text.Json.JsonSerializerOptions?)null)!));
            entity.Property(e => e.IsDefault).HasColumnName("is_default");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasIndex(e => e.AcademyId);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        modelBuilder.Entity<StaffPaymentLine>(entity =>
        {
            entity.ToTable("staff_payment_lines");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StaffPaymentId).HasColumnName("staff_payment_id");
            entity.Property(e => e.Kind).HasColumnName("kind").HasConversion<int>();
            entity.Property(e => e.Concept).HasColumnName("concept").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.StaffAdvanceId).HasColumnName("staff_advance_id");
        });

        modelBuilder.Entity<StaffAdvance>(entity =>
        {
            entity.ToTable("staff_advances");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.StaffId).HasColumnName("staff_id").IsRequired();
            entity.Property(e => e.Date).HasColumnName("date").HasColumnType("date");
            entity.Property(e => e.PeriodYear).HasColumnName("period_year");
            entity.Property(e => e.PeriodMonth).HasColumnName("period_month");
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Concept).HasColumnName("concept").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Method).HasColumnName("method").HasMaxLength(30);
            entity.Property(e => e.StaffPaymentId).HasColumnName("staff_payment_id");
            entity.Property(e => e.CreatedByName).HasColumnName("created_by_name").HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasIndex(e => new { e.AcademyId, e.StaffId });
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        modelBuilder.Entity<StaffAttendance>(entity =>
        {
            entity.ToTable("staff_attendances");
            entity.Property(e => e.StaffPaymentId).HasColumnName("staff_payment_id");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.StaffId).HasColumnName("staff_id").IsRequired();
            entity.Property(e => e.Date).HasColumnName("date").HasColumnType("date").IsRequired();
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>().IsRequired();
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.SubstituteStaffId).HasColumnName("substitute_staff_id");
            entity.Property(e => e.MarkedByUserId).HasColumnName("marked_by_user_id");
            entity.Property(e => e.MarkedByName).HasColumnName("marked_by_name").HasMaxLength(200);
            entity.Property(e => e.MarkedAt).HasColumnName("marked_at");

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            // Un entrenador puede dictar varias sesiones al día: una marca por sesión.
            entity.HasIndex(e => e.EventId).IsUnique().HasFilter("event_id IS NOT NULL");
            entity.HasIndex(e => new { e.StaffId, e.Date });
            entity.HasIndex(e => e.AcademyId);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Staff)
                  .WithMany()
                  .HasForeignKey(e => e.StaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // Tournament
        // ----------------------------------------------------------------
        modelBuilder.Entity<Tournament>(entity =>
        {
            entity.ToTable("tournaments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Organizer).HasColumnName("organizer").HasMaxLength(200).IsRequired();
            entity.Property(e => e.MainLocation).HasColumnName("main_location").HasMaxLength(300).IsRequired();
            entity.Property(e => e.Format).HasColumnName("format").HasConversion<int>().HasDefaultValue(TournamentFormat.Other);
            entity.Property(e => e.ScheduleMode).HasColumnName("schedule_mode").HasConversion<int>().HasDefaultValue(TournamentScheduleMode.DateRange);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>().HasDefaultValue(TournamentStatus.Registration);
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.PlayDays)
                  .HasColumnName("play_days")
                  .HasColumnType("jsonb")
                  .HasDefaultValueSql("'[]'::jsonb")
                  .HasConversion(
                      v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                      v => System.Text.Json.JsonSerializer.Deserialize<List<int>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new List<int>(),
                      new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<int>>(
                          (a, b) => (a ?? new List<int>()).SequenceEqual(b ?? new List<int>()),
                          v => v.Aggregate(0, (h, x) => HashCode.Combine(h, x)),
                          v => v.ToList()));
            entity.Property(e => e.ContactName).HasColumnName("contact_name").HasMaxLength(150);
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone").HasMaxLength(30);
            entity.Property(e => e.Rules).HasColumnName("rules").HasMaxLength(4000);
            entity.Property(e => e.YellowCardsForSuspension).HasColumnName("yellow_cards_for_suspension");
            entity.Property(e => e.Modality).HasColumnName("modality").HasConversion<int>();
            entity.Property(e => e.Level).HasColumnName("level").HasConversion<int>();
            entity.Property(e => e.InscriptionFee).HasColumnName("inscription_fee").HasColumnType("numeric(10,2)");
            entity.Property(e => e.RefereeFee).HasColumnName("referee_fee").HasColumnType("numeric(10,2)");
            entity.Property(e => e.RefereeSameDayDiscountPercent).HasColumnName("referee_same_day_discount_percent").HasColumnType("numeric(5,2)");
            entity.Property(e => e.DefaultCoachFee).HasColumnName("default_coach_fee").HasColumnType("numeric(10,2)");
            entity.Property(e => e.RedCardSuspensionMatches).HasColumnName("red_card_suspension_matches");
            entity.Property(e => e.RequiresAuthorization).HasColumnName("requires_authorization");
            entity.Property(e => e.AuthorizationText).HasColumnName("authorization_text").HasMaxLength(2000);
            entity.Property(e => e.RequiredDocuments)
                  .HasColumnName("required_documents")
                  .HasColumnType("jsonb")
                  .HasDefaultValueSql("'[]'::jsonb")
                  .HasConversion(
                      v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                      v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new List<string>(),
                      new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<string>>(
                          (a, b) => (a ?? new List<string>()).SequenceEqual(b ?? new List<string>()),
                          v => v.Aggregate(0, (h, x) => HashCode.Combine(h, x)),
                          v => v.ToList()));

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.AcademyId);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // TournamentTeam / TournamentPlayer
        // ----------------------------------------------------------------
        modelBuilder.Entity<TournamentTeam>(entity =>
        {
            entity.ToTable("tournament_teams");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.TournamentId).HasColumnName("tournament_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            entity.Property(e => e.CategoryIds)
                  .HasColumnName("category_ids")
                  .HasColumnType("jsonb")
                  .HasDefaultValueSql("'[]'::jsonb")
                  .HasConversion(
                      v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                      v => System.Text.Json.JsonSerializer.Deserialize<List<Guid>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new List<Guid>(),
                      new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<Guid>>(
                          (a, b) => (a ?? new List<Guid>()).SequenceEqual(b ?? new List<Guid>()),
                          v => v.Aggregate(0, (h, x) => HashCode.Combine(h, x)),
                          v => v.ToList()));
            entity.Property(e => e.HeadCoachId).HasColumnName("head_coach_id");
            entity.Property(e => e.AssistantId).HasColumnName("assistant_id");
            entity.Property(e => e.BirthYearFrom).HasColumnName("birth_year_from");
            entity.Property(e => e.BirthYearTo).HasColumnName("birth_year_to");
            entity.Property(e => e.MaxPlayers).HasColumnName("max_players");
            entity.Property(e => e.MatchFee).HasColumnName("match_fee").HasColumnType("numeric(10,2)");
            entity.Property(e => e.AutoRoster).HasColumnName("auto_roster");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasIndex(e => new { e.AcademyId, e.TournamentId });
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Tournament).WithMany(t => t.Teams)
                  .HasForeignKey(e => e.TournamentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.HeadCoach).WithMany()
                  .HasForeignKey(e => e.HeadCoachId).OnDelete(DeleteBehavior.SetNull).IsRequired(false);
            entity.HasOne(e => e.Assistant).WithMany()
                  .HasForeignKey(e => e.AssistantId).OnDelete(DeleteBehavior.SetNull).IsRequired(false);
        });

        modelBuilder.Entity<TournamentPlayer>(entity =>
        {
            entity.ToTable("tournament_players");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.TeamId).HasColumnName("team_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.ShirtNumber).HasColumnName("shirt_number");
            entity.Property(e => e.Position).HasColumnName("position").HasMaxLength(60);
            entity.Property(e => e.DeliveredDocuments)
                  .HasColumnName("delivered_documents")
                  .HasColumnType("jsonb")
                  .HasDefaultValueSql("'[]'::jsonb")
                  .HasConversion(
                      v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                      v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new List<string>(),
                      new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<string>>(
                          (a, b) => (a ?? new List<string>()).SequenceEqual(b ?? new List<string>()),
                          v => v.Aggregate(0, (h, x) => HashCode.Combine(h, x)),
                          v => v.ToList()));
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.HasIndex(e => new { e.TeamId, e.StudentId }).IsUnique();
            entity.HasIndex(e => new { e.AcademyId, e.StudentId });
            entity.HasQueryFilter(e => !e.Team.IsDeleted);

            entity.HasOne(e => e.Team).WithMany(t => t.Players)
                  .HasForeignKey(e => e.TeamId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Student).WithMany()
                  .HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        // ----------------------------------------------------------------
        // TournamentAuthorization / TournamentSuspension
        // ----------------------------------------------------------------
        modelBuilder.Entity<TournamentAuthorization>(entity =>
        {
            entity.ToTable("tournament_authorizations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.TournamentId).HasColumnName("tournament_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.AcceptedAt).HasColumnName("accepted_at");
            entity.Property(e => e.AcceptedByUserId).HasColumnName("accepted_by_user_id");
            entity.Property(e => e.AcceptedByName).HasColumnName("accepted_by_name").HasMaxLength(150);
            entity.Property(e => e.Method).HasColumnName("method").HasMaxLength(10).IsRequired();
            entity.Property(e => e.Note).HasColumnName("note").HasMaxLength(300);
            entity.Property(e => e.TextSnapshot).HasColumnName("text_snapshot").HasMaxLength(2000);
            entity.HasIndex(e => new { e.TournamentId, e.StudentId }).IsUnique();
            entity.HasQueryFilter(e => !e.Tournament.IsDeleted);
            entity.HasOne(e => e.Tournament).WithMany().HasForeignKey(e => e.TournamentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TournamentSuspension>(entity =>
        {
            entity.ToTable("tournament_suspensions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.TeamId).HasColumnName("team_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.EventId).HasColumnName("event_id").IsRequired();
            entity.Property(e => e.SourceEventId).HasColumnName("source_event_id").IsRequired();
            entity.Property(e => e.Reason).HasColumnName("reason").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Overridden).HasColumnName("overridden");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.HasIndex(e => new { e.EventId, e.StudentId }).IsUnique();
            entity.HasIndex(e => e.TeamId);
            entity.HasQueryFilter(e => !e.Team.IsDeleted);
            entity.HasOne(e => e.Team).WithMany().HasForeignKey(e => e.TeamId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        // ----------------------------------------------------------------
        // TournamentFee / TournamentCharge (cobros del torneo)
        // ----------------------------------------------------------------
        modelBuilder.Entity<TournamentFee>(entity =>
        {
            entity.ToTable("tournament_fees");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.TournamentId).HasColumnName("tournament_id").IsRequired();
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Frequency).HasColumnName("frequency").HasConversion<int>().IsRequired();
            entity.Property(e => e.AmountMode).HasColumnName("amount_mode").HasConversion<int>().IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.ExemptScholarship).HasColumnName("exempt_scholarship");
            entity.Property(e => e.SameDayDiscountPercent).HasColumnName("same_day_discount_percent").HasColumnType("numeric(5,2)");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.SystemKey).HasColumnName("system_key").HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasIndex(e => new { e.AcademyId, e.TournamentId });
            entity.HasQueryFilter(e => !e.IsDeleted);
            entity.HasOne(e => e.Tournament).WithMany().HasForeignKey(e => e.TournamentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Team).WithMany().HasForeignKey(e => e.TeamId).OnDelete(DeleteBehavior.SetNull).IsRequired(false);
        });

        modelBuilder.Entity<TournamentCharge>(entity =>
        {
            entity.ToTable("tournament_charges");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.FeeId).HasColumnName("fee_id").IsRequired();
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>().IsRequired();
            entity.Property(e => e.PaymentRecordId).HasColumnName("payment_record_id");
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.DecidedAt).HasColumnName("decided_at");
            entity.Property(e => e.DecidedByName).HasColumnName("decided_by_name").HasMaxLength(150);
            entity.Property(e => e.Note).HasColumnName("note").HasMaxLength(300);
            entity.Property(e => e.ManualWaiver).HasColumnName("manual_waiver").HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            // Un cargo por alumno, concepto y partido (EventId null en los de una sola vez).
            entity.HasIndex(e => new { e.FeeId, e.StudentId }, "IX_tournament_charges_once").IsUnique().HasFilter("event_id IS NULL");
            entity.HasIndex(e => new { e.FeeId, e.EventId, e.StudentId }, "IX_tournament_charges_match").IsUnique().HasFilter("event_id IS NOT NULL");
            entity.HasIndex(e => e.PaymentRecordId);
            entity.HasIndex(e => new { e.AcademyId, e.Status });
            entity.HasQueryFilter(e => !e.Fee.IsDeleted);
            entity.HasOne(e => e.Fee).WithMany().HasForeignKey(e => e.FeeId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.PaymentRecord).WithMany().HasForeignKey(e => e.PaymentRecordId).OnDelete(DeleteBehavior.SetNull).IsRequired(false);
        });

        // ----------------------------------------------------------------
        // Event
        // ----------------------------------------------------------------
        modelBuilder.Entity<Event>(entity =>
        {
            entity.ToTable("events");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(1000);
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<int>().IsRequired();
            entity.Property(e => e.StartTime).HasColumnName("start_time").IsRequired();
            entity.Property(e => e.EndTime).HasColumnName("end_time").IsRequired();
            entity.Property(e => e.HeadquarterId).HasColumnName("headquarter_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.SeriesId).HasColumnName("series_id");
            entity.Property(e => e.GoalsFor).HasColumnName("goals_for");
            entity.Property(e => e.GoalsAgainst).HasColumnName("goals_against");
            entity.Property(e => e.MatchNotes).HasColumnName("match_notes").HasMaxLength(1000);
            entity.HasIndex(e => e.SeriesId);
            entity.Property(e => e.CategoryIds)
                  .HasColumnName("category_ids")
                  .HasColumnType("jsonb")
                  .HasDefaultValueSql("'[]'::jsonb")
                  .HasConversion(
                      v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                      v => System.Text.Json.JsonSerializer.Deserialize<List<Guid>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new List<Guid>()
                  );
            entity.Property(e => e.TeacherId).HasColumnName("teacher_id");
            entity.Property(e => e.TournamentId).HasColumnName("tournament_id");
            entity.Property(e => e.OpponentTeam).HasColumnName("opponent_team").HasMaxLength(200);
            entity.Property(e => e.TournamentTeamId).HasColumnName("tournament_team_id");
            entity.Property(e => e.Round).HasColumnName("round").HasMaxLength(80);
            entity.Property(e => e.CallTime).HasColumnName("call_time");
            entity.Property(e => e.Location).HasColumnName("location").HasMaxLength(300);
            entity.Property(e => e.MatchStatus).HasColumnName("match_status").HasConversion<int?>();
            entity.Property(e => e.TimePending).HasColumnName("time_pending");
            entity.Property(e => e.CoachFee).HasColumnName("coach_fee").HasColumnType("numeric(10,2)");
            entity.Property(e => e.ReferenceCategoryId).HasColumnName("reference_category_id");
            entity.Property(e => e.RefereeWaived).HasColumnName("referee_waived").HasDefaultValue(false);
            entity.Property(e => e.RefereeWaivedNote).HasColumnName("referee_waived_note").HasMaxLength(300);
            entity.HasIndex(e => e.TournamentTeamId);
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => e.StartTime);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Headquarter)
                  .WithMany()
                  .HasForeignKey(e => e.HeadquarterId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);

            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);

            entity.HasOne(e => e.Teacher)
                  .WithMany()
                  .HasForeignKey(e => e.TeacherId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);

            entity.HasOne(e => e.Tournament)
                  .WithMany()
                  .HasForeignKey(e => e.TournamentId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);

            entity.HasOne(e => e.TournamentTeam)
                  .WithMany()
                  .HasForeignKey(e => e.TournamentTeamId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .IsRequired(false);
        });

        // ----------------------------------------------------------------
        // EventCall
        // ----------------------------------------------------------------
        modelBuilder.Entity<EventCall>(entity =>
        {
            entity.ToTable("event_calls");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.EventId).HasColumnName("event_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.IsConfirmed).HasColumnName("is_confirmed");

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.EventId, e.StudentId }).IsUnique();
            entity.HasIndex(e => e.AcademyId);

            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Event)
                  .WithMany()
                  .HasForeignKey(e => e.EventId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Student)
                  .WithMany()
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ----------------------------------------------------------------
        // Announcement
        // ----------------------------------------------------------------
        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.ToTable("announcements");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Content).HasColumnName("content").HasMaxLength(3000).IsRequired();
            entity.Property(e => e.IsPinned).HasColumnName("is_pinned").HasDefaultValue(false);
            entity.Property(e => e.AuthorId).HasColumnName("author_id").IsRequired();
            entity.Property(e => e.DatePosted).HasColumnName("date_posted").HasDefaultValueSql("NOW()");
            entity.Property(e => e.PushedAt).HasColumnName("pushed_at");
            entity.HasIndex(e => e.CreatedAt, "IX_announcements_pending_push").HasFilter("pushed_at IS NULL");

            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.AcademyId);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Author)
                  .WithMany()
                  .HasForeignKey(e => e.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // Expenses
        // ----------------------------------------------------------------
        modelBuilder.Entity<Expense>(entity =>
        {
            entity.ToTable("expenses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<int>().IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.Date).HasColumnName("date").HasColumnType("date").IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            entity.Property(e => e.VoucherUrl).HasColumnName("voucher_url").HasMaxLength(500);
            entity.Property(e => e.RegisteredById).HasColumnName("registered_by");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => e.Date);
            entity.Property(e => e.TournamentId).HasColumnName("tournament_id");
            entity.Property(e => e.TournamentEventId).HasColumnName("tournament_event_id");
            entity.HasIndex(e => e.TournamentId);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy).WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.RegisteredBy).WithMany().HasForeignKey(e => e.RegisteredById).OnDelete(DeleteBehavior.SetNull);
        });

        // ----------------------------------------------------------------
        // PettyCash
        // ----------------------------------------------------------------
        modelBuilder.Entity<PettyCash>(entity =>
        {
            entity.ToTable("petty_cash");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.HeadquarterId).HasColumnName("headquarter_id");
            entity.Property(e => e.Month).HasColumnName("month").IsRequired();
            entity.Property(e => e.Year).HasColumnName("year").IsRequired();
            entity.Property(e => e.AssignedAmount).HasColumnName("assigned_amount").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.CurrentBalance).HasColumnName("current_balance").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.AcademyId, e.HeadquarterId, e.Month, e.Year }).IsUnique();

            entity.HasOne(e => e.Academy).WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Headquarter).WithMany().HasForeignKey(e => e.HeadquarterId).OnDelete(DeleteBehavior.SetNull);
        });

        // ----------------------------------------------------------------
        // PettyCashTransaction
        // ----------------------------------------------------------------
        modelBuilder.Entity<PettyCashTransaction>(entity =>
        {
            entity.ToTable("petty_cash_transactions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PettyCashId).HasColumnName("petty_cash_id").IsRequired();
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<int>().IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.Concept).HasColumnName("concept").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Date).HasColumnName("date").HasDefaultValueSql("NOW()");
            entity.Property(e => e.RegisteredById).HasColumnName("registered_by");

            entity.HasIndex(e => e.PettyCashId);

            entity.HasOne(e => e.PettyCash).WithMany(p => p.Transactions).HasForeignKey(e => e.PettyCashId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.RegisteredBy).WithMany().HasForeignKey(e => e.RegisteredById).OnDelete(DeleteBehavior.SetNull);
        });

        // ----------------------------------------------------------------
        // StaffPayment
        // ----------------------------------------------------------------
        modelBuilder.Entity<StaffPayment>(entity =>
        {
            entity.ToTable("staff_payments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.StaffId).HasColumnName("staff_id").IsRequired();
            entity.Property(e => e.PeriodMonth).HasColumnName("period_month").IsRequired();
            entity.Property(e => e.PeriodYear).HasColumnName("period_year").IsRequired();
            entity.Property(e => e.BaseAmount).HasColumnName("base_amount").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.Bonuses).HasColumnName("bonuses").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.Deductions).HasColumnName("deductions").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.SessionsCount).HasColumnName("sessions_count");
            entity.Property(e => e.PeriodStart).HasColumnName("period_start").HasColumnType("date");
            entity.Property(e => e.PeriodEnd).HasColumnName("period_end").HasColumnType("date");
            entity.Property(e => e.Frequency).HasColumnName("frequency").HasConversion<int>().HasDefaultValue(PayFrequency.Monthly);
            entity.Property(e => e.UnitsAmount).HasColumnName("units_amount").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.Hours).HasColumnName("hours").HasColumnType("numeric(8,2)");
            entity.Property(e => e.Detail).HasColumnName("detail").HasColumnType("jsonb");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method").HasMaxLength(30);
            entity.Property(e => e.ApprovedAt).HasColumnName("approved_at");
            entity.Property(e => e.ApprovedByName).HasColumnName("approved_by_name").HasMaxLength(200);
            entity.HasMany(e => e.Lines).WithOne().HasForeignKey(l => l.StaffPaymentId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.TotalPaid).HasColumnName("total_paid").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>().HasDefaultValue(StaffPaymentStatus.Pending);
            entity.Property(e => e.PaidAt).HasColumnName("paid_at");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            // Con pagos semanales o diarios hay varias liquidaciones por mes: el solapamiento lo valida el servicio.
            entity.HasIndex(e => new { e.AcademyId, e.StaffId, e.PeriodStart });
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Academy).WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Staff).WithMany().HasForeignKey(e => e.StaffId).OnDelete(DeleteBehavior.Restrict);
        });

        // ----------------------------------------------------------------
        // FinancialGoal
        // ----------------------------------------------------------------
        modelBuilder.Entity<FinancialGoal>(entity =>
        {
            entity.ToTable("financial_goals");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.HeadquarterId).HasColumnName("headquarter_id");
            entity.Property(e => e.Month).HasColumnName("month").IsRequired();
            entity.Property(e => e.Year).HasColumnName("year").IsRequired();
            entity.Property(e => e.TargetIncome).HasColumnName("target_income").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.TargetProfit).HasColumnName("target_profit").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>().HasDefaultValue(FinancialGoalStatus.InProgress);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.AcademyId, e.HeadquarterId, e.Month, e.Year }).IsUnique();

            entity.HasOne(e => e.Academy).WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Headquarter).WithMany().HasForeignKey(e => e.HeadquarterId).OnDelete(DeleteBehavior.SetNull);
        });

        // ----------------------------------------------------------------
        // StudentNutritionRecord
        // ----------------------------------------------------------------
        modelBuilder.Entity<StudentNutritionRecord>(entity =>
        {
            entity.ToTable("student_nutrition_records");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.WeightKg).HasColumnName("weight_kg").HasColumnType("numeric(5,2)");
            entity.Property(e => e.HeightCm).HasColumnName("height_cm").HasColumnType("numeric(5,2)");
            entity.Property(e => e.BMI).HasColumnName("bmi").HasColumnType("numeric(5,2)");
            entity.Property(e => e.MuscleMassPercentage).HasColumnName("muscle_mass_percentage").HasColumnType("numeric(5,2)");
            entity.Property(e => e.FatPercentage).HasColumnName("fat_percentage").HasColumnType("numeric(5,2)");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(1000);
            entity.Property(e => e.RecordDate).HasColumnName("record_date").IsRequired().HasDefaultValueSql("NOW()");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.RegisteredById).HasColumnName("registered_by_id");

            entity.HasIndex(e => e.StudentId);
            
            entity.HasOne(e => e.Student)
                  .WithMany()
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.RegisteredBy)
                  .WithMany()
                  .HasForeignKey(e => e.RegisteredById)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ----------------------------------------------------------------
        // MonthlyClosing
        // ----------------------------------------------------------------
        modelBuilder.Entity<MonthlyClosing>(entity =>
        {
            entity.ToTable("monthly_closings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Month).HasColumnName("month").IsRequired();
            entity.Property(e => e.Year).HasColumnName("year").IsRequired();
            entity.Property(e => e.TotalIncome).HasColumnName("total_income").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.TotalExpenses).HasColumnName("total_expenses").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.NetProfit).HasColumnName("net_profit").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.PettyCashBalance).HasColumnName("petty_cash_balance").HasColumnType("numeric(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>().HasDefaultValue(MonthlyClosingStatus.Open);
            entity.Property(e => e.ClosedAt).HasColumnName("closed_at");
            entity.Property(e => e.ClosedById).HasColumnName("closed_by");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.AcademyId, e.Month, e.Year }).IsUnique();

            entity.HasOne(e => e.Academy).WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.ClosedBy).WithMany().HasForeignKey(e => e.ClosedById).OnDelete(DeleteBehavior.SetNull);
        });

        // ----------------------------------------------------------------
        // Seed: SuperAdmin user
        // ----------------------------------------------------------------
        // FinancialPeriod (bloqueo de periodos contables)
        // Antes la FK apuntaba por convención a academies.id en lugar del tenant (academies.academy_id),
        // por lo que ningún cierre/reapertura podía guardarse.
        // ----------------------------------------------------------------
        modelBuilder.Entity<FinancialPeriod>(entity =>
        {
            entity.HasOne(e => e.Academy)
                  .WithMany()
                  .HasForeignKey(e => e.AcademyId)
                  .HasPrincipalKey(a => a.AcademyId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.AcademyId, e.Year, e.Month }).IsUnique();
        });

        // ----------------------------------------------------------------
        // Fase 3: comprobantes de pago, evaluaciones deportivas y estadísticas de partido
        // ----------------------------------------------------------------
        modelBuilder.Entity<PaymentProof>(entity =>
        {
            entity.ToTable("payment_proofs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.PaymentRecordId).HasColumnName("payment_record_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.SubmittedByUserId).HasColumnName("submitted_by_user_id").IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)").IsRequired();
            entity.Property(e => e.Method).HasColumnName("method").HasConversion<int>();
            entity.Property(e => e.OperationNumber).HasColumnName("operation_number").HasMaxLength(100);
            entity.Property(e => e.VoucherUrl).HasColumnName("voucher_url").HasMaxLength(500).IsRequired();
            entity.Property(e => e.PaidOn).HasColumnName("paid_on").HasColumnType("date");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>();
            entity.Property(e => e.ReviewedByUserId).HasColumnName("reviewed_by_user_id");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.RejectionReason).HasColumnName("rejection_reason").HasMaxLength(500);
            entity.Property(e => e.ReceiptNumber).HasColumnName("receipt_number").HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => new { e.AcademyId, e.Status });
            entity.HasIndex(e => e.PaymentRecordId);

            entity.HasOne(e => e.PaymentRecord).WithMany().HasForeignKey(e => e.PaymentRecordId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.SubmittedBy).WithMany().HasForeignKey(e => e.SubmittedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(e => !e.PaymentRecord.IsDeleted);
        });

        // ----------------------------------------------------------------
        // Comprobantes con varios ítems (cobro familiar + tienda)
        // ----------------------------------------------------------------
        modelBuilder.Entity<Receipt>(entity =>
        {
            entity.ToTable("receipts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Number).HasColumnName("number").HasMaxLength(20).IsRequired();
            entity.Property(e => e.IssuedAt).HasColumnName("issued_at");
            entity.Property(e => e.PayerName).HasColumnName("payer_name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.PayerDocument).HasColumnName("payer_document").HasMaxLength(20);
            entity.Property(e => e.GuardianId).HasColumnName("guardian_id");
            entity.Property(e => e.Method).HasColumnName("method").HasConversion<int>();
            entity.Property(e => e.OperationNumber).HasColumnName("operation_number").HasMaxLength(100);
            entity.Property(e => e.VoucherUrl).HasColumnName("voucher_url").HasMaxLength(500);
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.Subtotal).HasColumnName("subtotal").HasColumnType("numeric(10,2)");
            entity.Property(e => e.DiscountTotal).HasColumnName("discount_total").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Total).HasColumnName("total").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Channel).HasColumnName("channel").HasMaxLength(30);
            entity.Property(e => e.ClientRequestId).HasColumnName("client_request_id").HasMaxLength(64);
            entity.Property(e => e.CashHandoverId).HasColumnName("cash_handover_id");
            entity.HasIndex(e => new { e.AcademyId, e.CreatedByUserId, e.CashHandoverId });
            entity.HasOne(e => e.CashHandover).WithMany(h => h.Receipts).HasForeignKey(e => e.CashHandoverId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.AcademyId, e.ClientRequestId }).IsUnique().HasFilter("client_request_id IS NOT NULL");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.CreatedByName).HasColumnName("created_by_name").HasMaxLength(200);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>();
            entity.Property(e => e.VoidedAt).HasColumnName("voided_at");
            entity.Property(e => e.VoidedByUserId).HasColumnName("voided_by_user_id");
            entity.Property(e => e.VoidReason).HasColumnName("void_reason").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(e => new { e.AcademyId, e.Number }).IsUnique();
            entity.HasIndex(e => new { e.AcademyId, e.IssuedAt });
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Lines).WithOne(l => l.Receipt).HasForeignKey(l => l.ReceiptId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DiscountRule>(entity =>
        {
            entity.ToTable("discount_rules");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(300);
            entity.Property(e => e.Kind).HasColumnName("kind").HasConversion<int>();
            entity.Property(e => e.ValueType).HasColumnName("value_type").HasConversion<int>();
            entity.Property(e => e.Value).HasColumnName("value").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Scope).HasColumnName("scope").HasConversion<int>();
            entity.Property(e => e.FromSiblingNumber).HasColumnName("from_sibling_number");
            entity.Property(e => e.DaysBeforeDue).HasColumnName("days_before_due");
            entity.Property(e => e.ValidFrom).HasColumnName("valid_from").HasColumnType("date");
            entity.Property(e => e.ValidTo).HasColumnName("valid_to").HasColumnType("date");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Ignore(e => e.Label);
            entity.Ignore(e => e.AppliesToMonthlyFees);
            entity.Ignore(e => e.AppliesToProducts);
            entity.HasIndex(e => new { e.AcademyId, e.Kind });
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // ----------------------------------------------------------------
        // Referidos
        // ----------------------------------------------------------------
        modelBuilder.Entity<ReferralCampaign>(entity =>
        {
            entity.ToTable("referral_campaigns");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(300);
            entity.Property(e => e.ValidFrom).HasColumnName("valid_from").HasColumnType("date");
            entity.Property(e => e.ValidTo).HasColumnName("valid_to").HasColumnType("date");
            entity.Property(e => e.ReferrerAmount).HasColumnName("referrer_amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.ReferredAmount).HasColumnName("referred_amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.HasIndex(e => e.AcademyId);
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        modelBuilder.Entity<Referral>(entity =>
        {
            entity.ToTable("referrals");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.CampaignId).HasColumnName("campaign_id");
            entity.Property(e => e.ReferrerStudentId).HasColumnName("referrer_student_id");
            entity.Property(e => e.ReferredStudentId).HasColumnName("referred_student_id");
            entity.Property(e => e.ReferrerAmount).HasColumnName("referrer_amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.ReferredAmount).HasColumnName("referred_amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>();
            entity.Property(e => e.EarnedAt).HasColumnName("earned_at");
            entity.Property(e => e.NotifiedAt).HasColumnName("notified_at");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(300);
            entity.Property(e => e.AnnulReason).HasColumnName("annul_reason").HasMaxLength(300);
            entity.Property(e => e.AnnulledAt).HasColumnName("annulled_at");
            entity.Property(e => e.CreatedByName).HasColumnName("created_by_name").HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => new { e.AcademyId, e.Status });
            entity.HasIndex(e => e.ReferrerStudentId);
            // Un alumno es referido una sola vez (salvo que el anterior se haya anulado).
            entity.HasIndex(e => e.ReferredStudentId).IsUnique().HasFilter("status <> 4");
            entity.HasOne(e => e.Campaign).WithMany().HasForeignKey(e => e.CampaignId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.ReferrerStudent).WithMany().HasForeignKey(e => e.ReferrerStudentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.ReferredStudent).WithMany().HasForeignKey(e => e.ReferredStudentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReferralBenefit>(entity =>
        {
            entity.ToTable("referral_benefits");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.ReferralId).HasColumnName("referral_id");
            entity.Property(e => e.Side).HasColumnName("side").HasConversion<int>();
            entity.Property(e => e.PaymentRecordId).HasColumnName("payment_record_id");
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Label).HasColumnName("label").HasMaxLength(150).IsRequired();
            entity.Property(e => e.AppliedAt).HasColumnName("applied_at");
            entity.Property(e => e.RevertedAt).HasColumnName("reverted_at");
            entity.Property(e => e.RevertReason).HasColumnName("revert_reason").HasMaxLength(200);
            entity.HasIndex(e => e.ReferralId);
            entity.HasIndex(e => e.PaymentRecordId);
            entity.HasOne(e => e.Referral).WithMany().HasForeignKey(e => e.ReferralId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CashHandover>(entity =>
        {
            entity.ToTable("cash_handovers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.CollectorUserId).HasColumnName("collector_user_id").IsRequired();
            entity.Property(e => e.CollectorName).HasColumnName("collector_name").HasMaxLength(200);
            entity.Property(e => e.DeclaredAt).HasColumnName("declared_at");
            entity.Property(e => e.ReceiptsCount).HasColumnName("receipts_count");
            entity.Property(e => e.ExpectedCash).HasColumnName("expected_cash").HasColumnType("numeric(10,2)");
            entity.Property(e => e.DigitalTotal).HasColumnName("digital_total").HasColumnType("numeric(10,2)");
            entity.Property(e => e.DeclaredCash).HasColumnName("declared_cash").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<int>();
            entity.Property(e => e.ReceivedByUserId).HasColumnName("received_by_user_id");
            entity.Property(e => e.ReceivedByName).HasColumnName("received_by_name").HasMaxLength(200);
            entity.Property(e => e.ReceivedAt).HasColumnName("received_at");
            entity.Property(e => e.ReceivedCash).HasColumnName("received_cash").HasColumnType("numeric(10,2)");
            entity.Property(e => e.ReceivedNotes).HasColumnName("received_notes").HasMaxLength(500);
            entity.HasIndex(e => new { e.AcademyId, e.Status });
            entity.HasIndex(e => new { e.AcademyId, e.CollectorUserId, e.DeclaredAt });
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DeviceToken>(entity =>
        {
            entity.ToTable("device_tokens");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.Token).HasColumnName("token").HasMaxLength(512).IsRequired();
            entity.Property(e => e.Platform).HasColumnName("platform").HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.LastSeenAt).HasColumnName("last_seen_at");
            entity.Property(e => e.AppVersion).HasColumnName("app_version").HasMaxLength(20);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.AcademyId);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffNotice>(entity =>
        {
            entity.ToTable("staff_notices");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<int>();
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Body).HasColumnName("body").HasMaxLength(300).IsRequired();
            entity.Property(e => e.DedupeKey).HasColumnName("dedupe_key").HasMaxLength(80);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.PushedAt).HasColumnName("pushed_at");
            entity.HasIndex(e => e.DedupeKey).IsUnique().HasFilter("dedupe_key IS NOT NULL");
            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_staff_notices_pending_push").HasFilter("pushed_at IS NULL");
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FamilyNotice>(entity =>
        {
            entity.ToTable("family_notices");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<int>();
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Body).HasColumnName("body").HasMaxLength(300).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.ReadAt).HasColumnName("read_at");
            entity.Property(e => e.PushedAt).HasColumnName("pushed_at");
            entity.Property(e => e.PaymentRecordId).HasColumnName("payment_record_id");
            entity.Property(e => e.DedupeKey).HasColumnName("dedupe_key").HasMaxLength(80);
            entity.HasIndex(e => e.DedupeKey).IsUnique().HasFilter("dedupe_key IS NOT NULL");
            entity.HasIndex(e => e.CreatedAt, "IX_family_notices_pending_push").HasFilter("pushed_at IS NULL");
            entity.HasIndex(e => new { e.StudentId, e.CreatedAt });
            entity.HasIndex(e => new { e.EventId, e.StudentId });
            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReceiptPayment>(entity =>
        {
            entity.ToTable("receipt_payments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ReceiptId).HasColumnName("receipt_id").IsRequired();
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.Method).HasColumnName("method").HasConversion<int>();
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.OperationNumber).HasColumnName("operation_number").HasMaxLength(100);
            entity.Property(e => e.VoucherUrl).HasColumnName("voucher_url").HasMaxLength(500);
            entity.HasIndex(e => e.ReceiptId);
            entity.HasOne(e => e.Receipt).WithMany(r => r.Payments).HasForeignKey(e => e.ReceiptId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReceiptLine>(entity =>
        {
            entity.ToTable("receipt_lines");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ReceiptId).HasColumnName("receipt_id").IsRequired();
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<int>();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(300).IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.StudentName).HasColumnName("student_name").HasMaxLength(200);
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UnitPrice).HasColumnName("unit_price").HasColumnType("numeric(10,2)");
            entity.Property(e => e.Discount).HasColumnName("discount").HasColumnType("numeric(10,2)");
            entity.Property(e => e.DiscountLabel).HasColumnName("discount_label").HasMaxLength(150);
            entity.Property(e => e.Total).HasColumnName("total").HasColumnType("numeric(10,2)");
            entity.Property(e => e.PaymentRecordId).HasColumnName("payment_record_id");
            entity.Property(e => e.PaymentInstallmentId).HasColumnName("payment_installment_id");
            entity.Property(e => e.ProductSaleId).HasColumnName("product_sale_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.HasIndex(e => e.PaymentRecordId);
            entity.HasIndex(e => e.PaymentInstallmentId);
            entity.HasIndex(e => e.ProductSaleId);
            entity.HasIndex(e => e.StudentId);
        });

        modelBuilder.Entity<StudentEvaluation>(entity =>
        {
            entity.ToTable("student_evaluations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.EvaluatorUserId).HasColumnName("evaluator_user_id").IsRequired();
            entity.Property(e => e.Period).HasColumnName("period").HasMaxLength(60).IsRequired();
            entity.Property(e => e.EvaluationDate).HasColumnName("evaluation_date").HasColumnType("date");
            entity.Property(e => e.Technical).HasColumnName("technical");
            entity.Property(e => e.Tactical).HasColumnName("tactical");
            entity.Property(e => e.Physical).HasColumnName("physical");
            entity.Property(e => e.Attitude).HasColumnName("attitude");
            entity.Property(e => e.Strengths).HasColumnName("strengths").HasMaxLength(1000);
            entity.Property(e => e.ToImprove).HasColumnName("to_improve").HasMaxLength(1000);
            entity.Property(e => e.Goals).HasColumnName("goals").HasMaxLength(1000);
            entity.Property(e => e.Comments).HasColumnName("comments").HasMaxLength(2000);
            entity.Property(e => e.IsVisibleToFamily).HasColumnName("is_visible_to_family");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasIndex(e => new { e.AcademyId, e.StudentId });

            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Evaluator).WithMany().HasForeignKey(e => e.EvaluatorUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        modelBuilder.Entity<MatchPlayerStat>(entity =>
        {
            entity.ToTable("match_player_stats");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademyId).HasColumnName("academy_id").IsRequired();
            entity.Property(e => e.EventId).HasColumnName("event_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.IsStarter).HasColumnName("is_starter");
            entity.Property(e => e.Minutes).HasColumnName("minutes");
            entity.Property(e => e.Goals).HasColumnName("goals");
            entity.Property(e => e.Assists).HasColumnName("assists");
            entity.Property(e => e.YellowCards).HasColumnName("yellow_cards");
            entity.Property(e => e.RedCards).HasColumnName("red_cards");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => new { e.EventId, e.StudentId }).IsUnique();
            entity.HasIndex(e => new { e.AcademyId, e.StudentId });

            entity.HasOne(e => e.Event).WithMany().HasForeignKey(e => e.EventId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Academy>().WithMany().HasForeignKey(e => e.AcademyId).HasPrincipalKey(a => a.AcademyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(e => !e.Event.IsDeleted);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var superAdminId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        modelBuilder.Entity<User>().HasData(new User
        {
            Id = superAdminId,
            AcademyId = null,
            FirstName = "Super",
            LastName = "Admin",
            Email = "superadmin@adhsoft.com",
            // Contraseña inicial de semilla: CAMBIARLA en producción desde la cuenta del SuperAdmin.
            PasswordHash = "$2a$11$G7Z3P7d1G3kMhY1S1iR5M.O5X9W8G2m5T4c5lR2p5n8v1M3s1x2eO",
            Role = Domain.Enums.UserRole.SuperAdmin,
            Status = Domain.Enums.UserStatus.Active,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }

    // =====================================================================
    // Auto-update UpdatedAt on SaveChanges
    // =====================================================================
    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.Properties.Any(p => p.Metadata.Name == "UpdatedAt"))
                entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;

            if (entry.State == EntityState.Added &&
                entry.Properties.Any(p => p.Metadata.Name == "CreatedAt"))
            {
                var created = entry.Property("CreatedAt").CurrentValue;
                if (created is DateTime dt && dt == default)
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
            }
        }
    }
}
