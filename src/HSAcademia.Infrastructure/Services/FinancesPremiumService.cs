using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HSAcademia.Application.DTOs.FinancesPremium;
using HSAcademia.Application.Interfaces;
using HSAcademia.Domain.Entities;
using HSAcademia.Domain.Enums;
using HSAcademia.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HSAcademia.Infrastructure.Services;

public class FinancesPremiumService : IFinancesPremiumService
{
    private readonly AppDbContext _context;
    private readonly FinancialPeriodGuard _periods;
    private readonly AuditService _audit;

    public FinancesPremiumService(AppDbContext context, FinancialPeriodGuard periods, AuditService audit)
    {
        _context = context;
        _periods = periods;
        _audit = audit;
    }

    /// <summary>Usa el control único de periodos (el mismo que cobros y tienda).</summary>
    private Task CheckPeriodClosedAsync(Guid academyId, DateTime date) =>
        _periods.EnsureOpenAsync(academyId, date.Year, date.Month, "realizar modificaciones");

    private static void ValidatePeriod(int month, int year)
    {
        if (month < 1 || month > 12 || year < 2000 || year > 2100)
            throw new Exception("Periodo inválido.");
    }

    private static void ValidateExpense(decimal amount, string description)
    {
        if (amount <= 0) throw new Exception("El monto del egreso debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(description)) throw new Exception("La descripción del egreso es obligatoria.");
    }

    // ══════════════════════════════════════════
    // EXPENSES
    // ══════════════════════════════════════════
    public async Task<List<ExpenseDto>> GetExpensesAsync(Guid academyId, int month, int year)
    {
        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);

        var expenses = await _context.Expenses
            .Where(e => e.AcademyId == academyId && e.Date >= startDate && e.Date < endDate)
            .OrderByDescending(e => e.Date)
            .ToListAsync();

        // Load linked products for each expense
        var expenseIds = expenses.Select(e => e.Id).ToList();
        var linkedProducts = await _context.Products
            .Where(p => p.PurchaseExpenseId != null && expenseIds.Contains(p.PurchaseExpenseId.Value))
            .ToListAsync();

        return expenses.Select(e => new ExpenseDto
        {
            Id = e.Id,
            Type = e.Type,
            Amount = e.Amount,
            Date = e.Date,
            Description = e.Description,
            Supplier = e.Supplier,
            VoucherUrl = e.VoucherUrl,
            Products = linkedProducts
                .Where(p => p.PurchaseExpenseId == e.Id)
                .Select(p => new PurchaseProductDto
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    ProductCategory = p.ProductCategory,
                    Quantity = p.Stock,
                    UnitCost = p.CostPrice,
                    SalePrice = p.Price,
                    ForSale = p.IsActive
                }).ToList()
        }).ToList();
    }

    public async Task<ExpenseDto> CreateExpenseAsync(Guid academyId, Guid registeredBy, CreateExpenseDto dto)
    {
        ValidateExpense(dto.Amount, dto.Description);
        if (dto.Products?.Any(p => p.Quantity <= 0 || p.UnitCost < 0 || p.SalePrice < 0) == true)
            throw new Exception("Los productos de la compra deben tener cantidad mayor a cero y precios no negativos.");
        await CheckPeriodClosedAsync(academyId, dto.Date);

        var expense = new Expense
        {
            AcademyId = academyId,
            Type = dto.Type,
            Amount = dto.Amount,
            Date = dto.Date.ToUniversalTime(),
            Description = dto.Description,
            Supplier = dto.Supplier,
            VoucherUrl = dto.VoucherUrl,
            RegisteredById = registeredBy
        };

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        // Create or Update any linked products from this purchase
        var createdProducts = new List<PurchaseProductDto>();
        if (dto.Products?.Count > 0)
        {
            foreach (var pd in dto.Products)
            {
                Domain.Entities.Product product;

                if (pd.ProductId.HasValue && pd.ProductId.Value != Guid.Empty)
                {
                    // Update existing product
                    product = await _context.Products.FirstOrDefaultAsync(p => p.Id == pd.ProductId.Value && p.AcademyId == academyId);
                    if (product != null)
                    {
                        product.Stock += pd.Quantity;
                        product.CostPrice = pd.UnitCost;
                        product.Price = pd.SalePrice;
                        // Name and category remain the same for existing products
                        if (pd.ForSale && pd.SalePrice > 0) product.IsActive = true;
                    }
                    else
                    {
                        continue; // If not found, skip
                    }
                }
                else
                {
                    // Create new product
                    product = new Domain.Entities.Product
                    {
                        AcademyId = academyId,
                        Name = pd.Name,
                        Description = pd.Description,
                        ProductCategory = pd.ProductCategory,
                        CostPrice = pd.UnitCost,
                        Price = pd.SalePrice,
                        Stock = pd.Quantity,
                        IsActive = pd.ForSale && pd.SalePrice > 0, // only active for sale if price is set
                        PurchaseExpenseId = expense.Id
                    };
                    _context.Products.Add(product);
                }

                createdProducts.Add(new PurchaseProductDto
                {
                    ProductId = product.Id, // Note: For new products, this will be Empty until SaveChanges, but EF updates it.
                    Name = product.Name,
                    ProductCategory = product.ProductCategory,
                    Quantity = pd.Quantity, // Use the quantity bought, not total stock
                    UnitCost = product.CostPrice,
                    SalePrice = product.Price,
                    ForSale = product.IsActive
                });
            }
            await _context.SaveChangesAsync();
            
            // Re-map ProductIds for newly created products after SaveChanges
            foreach (var cp in createdProducts.Where(p => p.ProductId == Guid.Empty))
            {
                var dbProduct = await _context.Products.FirstOrDefaultAsync(p => p.PurchaseExpenseId == expense.Id && p.Name == cp.Name);
                if (dbProduct != null) cp.ProductId = dbProduct.Id;
            }
        }

        return new ExpenseDto
        {
            Id = expense.Id,
            Type = expense.Type,
            Amount = expense.Amount,
            Date = expense.Date,
            Description = expense.Description,
            Supplier = expense.Supplier,
            VoucherUrl = expense.VoucherUrl,
            Products = createdProducts
        };
    }

    public async Task<ExpenseDto> UpdateExpenseAsync(Guid academyId, Guid expenseId, UpdateExpenseDto dto)
    {
        ValidateExpense(dto.Amount, dto.Description);
        await CheckPeriodClosedAsync(academyId, dto.Date);

        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == expenseId && e.AcademyId == academyId);

        if (expense == null)
            throw new Exception("Egreso no encontrado.");
        
        await CheckPeriodClosedAsync(academyId, expense.Date); // Must also check original date

        // NOTE: We do not allow editing products from here to prevent inventory corruption.
        // Only basic properties can be changed.
        _audit.Add(academyId, "finances.expense.update", nameof(Expense), expense.Id,
            new { before = new { expense.Amount, expense.Date, expense.Type }, after = new { dto.Amount, dto.Date, dto.Type } });
        expense.Type = dto.Type;
        expense.Amount = dto.Amount;
        expense.Date = dto.Date.ToUniversalTime();
        expense.Description = dto.Description;
        expense.Supplier = dto.Supplier;
        expense.VoucherUrl = dto.VoucherUrl;

        await _context.SaveChangesAsync();

        // Load any existing products just for the return DTO
        var products = await _context.Products
            .Where(p => p.PurchaseExpenseId == expense.Id)
            .Select(p => new PurchaseProductDto
            {
                ProductId = p.Id,
                Name = p.Name,
                ProductCategory = p.ProductCategory,
                Quantity = p.Stock, // Approximated
                UnitCost = p.CostPrice,
                SalePrice = p.Price,
                ForSale = p.IsActive
            })
            .ToListAsync();

        return new ExpenseDto
        {
            Id = expense.Id,
            Type = expense.Type,
            Amount = expense.Amount,
            Date = expense.Date,
            Description = expense.Description,
            Supplier = expense.Supplier,
            VoucherUrl = expense.VoucherUrl,
            Products = products
        };
    }

    public async Task DeleteExpenseAsync(Guid expenseId, Guid academyId)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == expenseId && e.AcademyId == academyId);

        if (expense == null)
            throw new Exception("Egreso no encontrado.");

        await CheckPeriodClosedAsync(academyId, expense.Date);

        if (expense.Type == ExpenseType.PurchaseMaterials || expense.Type == ExpenseType.PurchaseProducts)
        {
            var linkedProducts = await _context.Products.Where(p => p.PurchaseExpenseId == expense.Id).ToListAsync();
            foreach (var p in linkedProducts)
            {
                p.Stock = 0;
                p.IsActive = false;
            }
        }

        expense.IsDeleted = true;
        expense.DeletedAt = DateTime.UtcNow;
        _audit.Add(academyId, "finances.expense.delete", nameof(Expense), expense.Id,
            new { expense.Amount, expense.Date, expense.Type, expense.Description });
        await _context.SaveChangesAsync();
    }

    // ══════════════════════════════════════════
    // PETTY CASH (CAJA CHICA)
    // ══════════════════════════════════════════
    public async Task<List<PettyCashDto>> GetPettyCashAsync(Guid academyId, int month, int year)
    {
        return await _context.PettyCashes
            .Include(p => p.Transactions)
                .ThenInclude(t => t.RegisteredBy)
            .Include(p => p.Headquarter)
            .Where(p => p.AcademyId == academyId && p.Month == month && p.Year == year)
            .Select(p => new PettyCashDto
            {
                Id = p.Id,
                HeadquarterId = p.HeadquarterId,
                HeadquarterName = p.Headquarter != null ? p.Headquarter.Name : "General",
                Month = p.Month,
                Year = p.Year,
                AssignedAmount = p.AssignedAmount,
                CurrentBalance = p.CurrentBalance,
                Transactions = p.Transactions.OrderByDescending(t => t.Date).Select(t => new PettyCashTransactionDto
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    Concept = t.Concept,
                    Date = t.Date,
                    RegisteredByName = t.RegisteredBy != null ? t.RegisteredBy.FirstName + " " + t.RegisteredBy.LastName : null
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<PettyCashDto> CreatePettyCashAsync(Guid academyId, CreatePettyCashDto dto)
    {
        ValidatePeriod(dto.Month, dto.Year);
        if (dto.AssignedAmount < 0) throw new Exception("El monto asignado no puede ser negativo.");
        if (dto.HeadquarterId.HasValue &&
            !await _context.Headquarters.AnyAsync(h => h.Id == dto.HeadquarterId && h.AcademyId == academyId))
            throw new Exception("La sede seleccionada no es válida.");
        await CheckPeriodClosedAsync(academyId, new DateTime(dto.Year, dto.Month, 1));

        // Prevent duplicates for same month/year/headquarters
        var existing = await _context.PettyCashes
            .FirstOrDefaultAsync(p => p.AcademyId == academyId
                && p.Month == dto.Month
                && p.Year == dto.Year
                && p.HeadquarterId == dto.HeadquarterId);

        if (existing != null)
            throw new Exception("Ya existe una Caja Chica para ese período en esa sede.");

        var pettyCash = new PettyCash
        {
            AcademyId = academyId,
            HeadquarterId = dto.HeadquarterId,
            Month = dto.Month,
            Year = dto.Year,
            AssignedAmount = dto.AssignedAmount,
            CurrentBalance = dto.AssignedAmount,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.PettyCashes.Add(pettyCash);
        await _context.SaveChangesAsync();

        return new PettyCashDto
        {
            Id = pettyCash.Id,
            HeadquarterId = pettyCash.HeadquarterId,
            Month = pettyCash.Month,
            Year = pettyCash.Year,
            AssignedAmount = pettyCash.AssignedAmount,
            CurrentBalance = pettyCash.CurrentBalance
        };
    }

    public async Task<PettyCashTransactionDto> AddTransactionAsync(Guid academyId, Guid registeredBy, AddPettyCashTransactionDto dto)
    {
        var pettyCash = await _context.PettyCashes
            .FirstOrDefaultAsync(p => p.Id == dto.PettyCashId && p.AcademyId == academyId);

        if (pettyCash == null) throw new Exception("Caja Chica no encontrada.");

        await CheckPeriodClosedAsync(academyId, new DateTime(pettyCash.Year, pettyCash.Month, 1));

        if (dto.Amount <= 0) throw new Exception("El monto debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(dto.Concept)) throw new Exception("El concepto es obligatorio.");
        if (dto.Type == PettyCashTransactionType.Expense && dto.Amount > pettyCash.CurrentBalance)
            throw new Exception($"Saldo insuficiente en caja chica. Disponible: {pettyCash.CurrentBalance:N2}. Registra una reposición primero.");

        _audit.Add(academyId, "finances.pettycash.transaction", nameof(PettyCash), pettyCash.Id,
            new { type = dto.Type.ToString(), dto.Amount, dto.Concept });

        var transaction = new PettyCashTransaction
        {
            PettyCashId = pettyCash.Id,
            Type = dto.Type,
            Amount = dto.Amount,
            Concept = dto.Concept,
            Date = dto.Date.ToUniversalTime(),
            RegisteredById = registeredBy
        };

        // Update balance
        if (dto.Type == PettyCashTransactionType.Expense)
            pettyCash.CurrentBalance -= dto.Amount;
        else
            pettyCash.CurrentBalance += dto.Amount;

        pettyCash.UpdatedAt = DateTime.UtcNow;

        _context.PettyCashTransactions.Add(transaction);
        await _context.SaveChangesAsync();

        return new PettyCashTransactionDto
        {
            Id = transaction.Id,
            Type = transaction.Type,
            Amount = transaction.Amount,
            Concept = transaction.Concept,
            Date = transaction.Date
        };
    }

    // ══════════════════════════════════════════
    // STAFF PAYMENTS (NÓMINA)
    // ══════════════════════════════════════════
    public async Task<List<StaffPaymentDto>> GetStaffPaymentsAsync(Guid academyId, int month, int year)
    {
        return await _context.StaffPayments
            .Include(sp => sp.Staff)
            .Where(sp => sp.AcademyId == academyId
                && sp.PeriodMonth == month
                && sp.PeriodYear == year
                && !sp.IsDeleted)
            .OrderBy(sp => sp.Staff.FirstName)
            .Select(sp => new StaffPaymentDto
            {
                Id = sp.Id,
                StaffId = sp.StaffId,
                StaffName = sp.Staff.FirstName + " " + sp.Staff.LastName,
                PeriodMonth = sp.PeriodMonth,
                PeriodYear = sp.PeriodYear,
                BaseAmount = sp.BaseAmount,
                Bonuses = sp.Bonuses,
                Deductions = sp.Deductions,
                TotalPaid = sp.TotalPaid,
                Status = sp.Status,
                PaidAt = sp.PaidAt,
                Notes = sp.Notes
            })
            .ToListAsync();
    }

    public async Task<List<StaffPaymentDto>> GetMyStaffPaymentsAsync(Guid academyId, Guid staffId, int month, int year)
    {
        var query = _context.StaffPayments
            .Include(sp => sp.Staff)
            .Where(sp => sp.AcademyId == academyId && sp.StaffId == staffId && !sp.IsDeleted && sp.Status != StaffPaymentStatus.Draft);

        if (month > 0) query = query.Where(sp => sp.PeriodMonth == month && sp.PeriodYear == year);

        return await query
            .OrderByDescending(sp => sp.PeriodYear).ThenByDescending(sp => sp.PeriodMonth)
            .Select(sp => new StaffPaymentDto
            {
                Id = sp.Id,
                StaffId = sp.StaffId,
                StaffName = sp.Staff.FirstName + " " + sp.Staff.LastName,
                PeriodMonth = sp.PeriodMonth,
                PeriodYear = sp.PeriodYear,
                BaseAmount = sp.BaseAmount,
                Bonuses = sp.Bonuses,
                Deductions = sp.Deductions,
                TotalPaid = sp.TotalPaid,
                Status = sp.Status,
                PaidAt = sp.PaidAt,
                Notes = sp.Notes
            })
            .ToListAsync();
    }

    public async Task<StaffPaymentCalculationDto> CalculateStaffPaymentAsync(Guid academyId, Guid staffId, int month, int year)
    {
        var staff = await _context.Users.FirstOrDefaultAsync(u => u.Id == staffId && u.AcademyId == academyId);
        if (staff == null) throw new Exception("Personal no encontrado.");

        if (staff.PaymentType == StaffPaymentType.Monthly)
        {
            return new StaffPaymentCalculationDto
            {
                StaffId = staffId,
                BaseAmount = staff.PaymentRate,
                SessionsCount = null
            };
        }
        
        // PerSession calculation
        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);

        // Count distinct events in the month where the teacher was assigned and took attendance
        var sessionsCount = await _context.Events
            .Where(e => e.AcademyId == academyId 
                && e.TeacherId == staffId 
                && e.StartTime >= startDate 
                && e.StartTime < endDate
                && _context.Attendances.Any(a => a.EventId == e.Id))
            .CountAsync();

        return new StaffPaymentCalculationDto
        {
            StaffId = staffId,
            BaseAmount = sessionsCount * staff.PaymentRate,
            SessionsCount = sessionsCount
        };
    }

    public async Task<StaffPaymentDto> CreateStaffPaymentAsync(Guid academyId, CreateStaffPaymentDto dto)
    {
        ValidatePeriod(dto.PeriodMonth, dto.PeriodYear);
        if (dto.BaseAmount < 0 || dto.Bonuses < 0 || dto.Deductions < 0)
            throw new Exception("Los montos no pueden ser negativos.");
        if (dto.BaseAmount + dto.Bonuses - dto.Deductions < 0)
            throw new Exception("Los descuentos no pueden superar el total a pagar.");

        await CheckPeriodClosedAsync(academyId, new DateTime(dto.PeriodYear, dto.PeriodMonth, 1));

        var staffOk = await _context.Users.AnyAsync(u => u.Id == dto.StaffId && u.AcademyId == academyId &&
            (u.Role == UserRole.Staff || u.Role == UserRole.AcademyAdmin));
        if (!staffOk) throw new Exception("El colaborador seleccionado no es válido.");

        // El índice único incluye registros eliminados: se valida con IgnoreQueryFilters
        var monthStart = new DateTime(dto.PeriodYear, dto.PeriodMonth, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var duplicate = await _context.StaffPayments.AnyAsync(sp =>
            sp.AcademyId == academyId && sp.StaffId == dto.StaffId && sp.PeriodStart <= monthEnd && sp.PeriodEnd >= monthStart);
        if (duplicate)
            throw new Exception("Ya existe un pago registrado para este colaborador en ese periodo.");

        var payment = new StaffPayment
        {
            AcademyId = academyId,
            StaffId = dto.StaffId,
            PeriodMonth = dto.PeriodMonth,
            PeriodYear = dto.PeriodYear,
            PeriodStart = new DateTime(dto.PeriodYear, dto.PeriodMonth, 1),
            PeriodEnd = new DateTime(dto.PeriodYear, dto.PeriodMonth, DateTime.DaysInMonth(dto.PeriodYear, dto.PeriodMonth)),
            Frequency = PayFrequency.Monthly,
            BaseAmount = dto.BaseAmount,
            Bonuses = dto.Bonuses,
            Deductions = dto.Deductions,
            TotalPaid = dto.BaseAmount + dto.Bonuses - dto.Deductions,
            Status = StaffPaymentStatus.Pending,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.StaffPayments.Add(payment);
        await _context.SaveChangesAsync();

        var staff = await _context.Users.FindAsync(dto.StaffId);

        return new StaffPaymentDto
        {
            Id = payment.Id,
            StaffId = payment.StaffId,
            StaffName = staff != null ? $"{staff.FirstName} {staff.LastName}" : "—",
            PeriodMonth = payment.PeriodMonth,
            PeriodYear = payment.PeriodYear,
            BaseAmount = payment.BaseAmount,
            Bonuses = payment.Bonuses,
            Deductions = payment.Deductions,
            TotalPaid = payment.TotalPaid,
            Status = payment.Status,
            Notes = payment.Notes
        };
    }

    public async Task<StaffPaymentDto> MarkStaffPaymentPaidAsync(Guid paymentId, Guid academyId)
    {
        var payment = await _context.StaffPayments
            .Include(sp => sp.Staff)
            .FirstOrDefaultAsync(sp => sp.Id == paymentId && sp.AcademyId == academyId);

        if (payment == null) throw new Exception("Pago de nómina no encontrado.");
        
        await CheckPeriodClosedAsync(academyId, new DateTime(payment.PeriodYear, payment.PeriodMonth, 1));

        if (payment.Status == StaffPaymentStatus.Paid)
            throw new Exception("Este pago ya fue marcado como pagado.");

        _audit.Add(academyId, "finances.staffpayment.paid", nameof(StaffPayment), payment.Id,
            new { payment.StaffId, payment.PeriodMonth, payment.PeriodYear, payment.TotalPaid });
        payment.Status = StaffPaymentStatus.Paid;
        payment.PaidAt = DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new StaffPaymentDto
        {
            Id = payment.Id,
            StaffId = payment.StaffId,
            StaffName = $"{payment.Staff.FirstName} {payment.Staff.LastName}",
            PeriodMonth = payment.PeriodMonth,
            PeriodYear = payment.PeriodYear,
            BaseAmount = payment.BaseAmount,
            Bonuses = payment.Bonuses,
            Deductions = payment.Deductions,
            TotalPaid = payment.TotalPaid,
            Status = payment.Status,
            PaidAt = payment.PaidAt,
            Notes = payment.Notes
        };
    }

    // ══════════════════════════════════════════
    // FINANCE SUMMARY DASHBOARD
    // ══════════════════════════════════════════
    /// <summary>
    /// Cálculo único del mes (lo usan el resumen, las tendencias, las metas y el cierre).
    /// Criterio de CAJA: el ingreso por mensualidades es lo efectivamente cobrado en el mes
    /// (abonos por fecha de pago), incluidos pagos parciales y deudas de meses anteriores.
    /// Lo facturado y lo pendiente se calculan por el PERIODO de la mensualidad.
    /// </summary>
    private async Task<FinanceSummaryDto> ComputeMonthAsync(Guid academyId, int month, int year, bool includeBreakdown)
    {
        ValidatePeriod(month, year);
        var (startUtc, endUtc) = AcademyClock.MonthRangeUtc(year, month);
        var monthStart = new DateTime(year, month, 1);
        var monthEnd = monthStart.AddMonths(1);

        // Cobrado: abonos con fecha de pago en el mes (se excluyen registros de venta: ya cuentan en Tienda)
        var income = await _context.PaymentInstallments
            .Where(i => i.PaymentRecord.AcademyId == academyId
                && !i.PaymentRecord.IsDeleted
                && i.PaymentRecord.Type != PaymentType.ProductSale
                && i.PaidAt >= startUtc && i.PaidAt < endUtc)
            .SumAsync(i => (decimal?)i.AmountPaid) ?? 0m;

        // Mensualidades del periodo: facturado, pendiente y descuentos (becas, exoneraciones)
        var periodRecords = _context.PaymentRecords.Where(p => p.AcademyId == academyId &&
            ((p.PeriodYear != null && p.PeriodYear == year && p.PeriodMonth == month) ||
             (p.PeriodYear == null && p.DueDate.Year == year && p.DueDate.Month == month)));

        var billed = await periodRecords.Where(p => p.Type != PaymentType.ProductSale)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var pending = await periodRecords.Where(p => p.Type != PaymentType.ProductSale && !p.IsPaid)
            .SumAsync(p => (decimal?)(p.Amount - p.AmountPaid)) ?? 0m;
        var totalDiscounts = await periodRecords.Where(p => p.DiscountAmount > 0)
            .SumAsync(p => (decimal?)p.DiscountAmount) ?? 0m;

        // Tienda: ventas (sin obsequios) y pérdida por obsequios, por fecha local de venta
        var storeRevenue = await _context.ProductSales
            .Where(ps => ps.AcademyId == academyId && !ps.IsGift && ps.SaleDate >= startUtc && ps.SaleDate < endUtc)
            .SumAsync(ps => (decimal?)ps.TotalPrice) ?? 0m;
        var giftCost = await _context.ProductSales
            .Where(ps => ps.AcademyId == academyId && ps.IsGift && ps.SaleDate >= startUtc && ps.SaleDate < endUtc)
            .SumAsync(ps => (decimal?)ps.DiscountAmount) ?? 0m;

        // Egresos (columna date: se compara por fecha calendario)
        var expensesQuery = _context.Expenses
            .Where(e => e.AcademyId == academyId && e.Date >= monthStart && e.Date < monthEnd);

        List<ExpenseByCategoryDto> expensesByCategory;
        decimal totalExpenses;
        if (includeBreakdown)
        {
            expensesByCategory = await expensesQuery
                .GroupBy(e => e.Type)
                .Select(g => new ExpenseByCategoryDto { Category = g.Key.ToString(), Total = g.Sum(e => e.Amount) })
                .ToListAsync();
            totalExpenses = expensesByCategory.Sum(e => e.Total);
        }
        else
        {
            expensesByCategory = new List<ExpenseByCategoryDto>();
            totalExpenses = await expensesQuery.SumAsync(e => (decimal?)e.Amount) ?? 0m;
        }

        // Gastos de caja chica del periodo de la caja (las reposiciones no son gasto: solo mueven dinero)
        var pettyCashExpenses = await _context.PettyCashTransactions
            .Where(t => t.PettyCash.AcademyId == academyId && t.PettyCash.Month == month && t.PettyCash.Year == year
                && t.Type == PettyCashTransactionType.Expense)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;
        if (pettyCashExpenses > 0)
        {
            totalExpenses += pettyCashExpenses;
            if (includeBreakdown) expensesByCategory.Add(new ExpenseByCategoryDto { Category = "PettyCash", Total = pettyCashExpenses });
        }

        // Nómina del PERIODO que se paga: lo neto de las liquidaciones pagadas de este mes más los adelantos
        // de este mes. La liquidación ya trae descontados sus adelantos, así que cada sol se cuenta una sola vez.
        var staffPaid = await _context.StaffPayments
            .Where(sp => sp.AcademyId == academyId && sp.PeriodMonth == month && sp.PeriodYear == year
                && sp.Status == StaffPaymentStatus.Paid)
            .SumAsync(sp => (decimal?)sp.TotalPaid) ?? 0m;
        var staffAdvances = await _context.StaffAdvances
            .Where(a => a.AcademyId == academyId && a.PeriodYear == year && a.PeriodMonth == month)
            .SumAsync(a => (decimal?)a.Amount) ?? 0m;
        var staffApproved = await _context.StaffPayments
            .Where(sp => sp.AcademyId == academyId && sp.PeriodMonth == month && sp.PeriodYear == year
                && sp.Status == StaffPaymentStatus.Pending)
            .SumAsync(sp => (decimal?)sp.TotalPaid) ?? 0m;
        var staffTotal = staffPaid + staffAdvances;

        return new FinanceSummaryDto
        {
            Month = month,
            Year = year,
            TotalIncome = income,
            TotalBilled = billed,
            TotalPending = pending,
            TotalStoreRevenue = storeRevenue,
            TotalExpenses = totalExpenses,
            TotalStaffPayments = staffTotal,
            StaffPaidLiquidations = staffPaid,
            StaffAdvances = staffAdvances,
            StaffApprovedUnpaid = staffApproved,
            PettyCashExpenses = pettyCashExpenses,
            TotalDiscounts = totalDiscounts,
            TotalGiftCost = giftCost,
            NetBalance = (income + storeRevenue) - totalExpenses - staffTotal,
            ExpensesByCategory = expensesByCategory
        };
    }

    public Task<FinanceSummaryDto> GetFinanceSummaryAsync(Guid academyId, int month, int year) =>
        ComputeMonthAsync(academyId, month, year, includeBreakdown: true);

    /// <summary>Detalle de la tarjeta Nómina: liquidaciones del periodo (pagadas y por pagar) y adelantos del periodo.</summary>
    public async Task<PayrollMonthDetailDto> GetPayrollMonthDetailAsync(Guid academyId, int month, int year)
    {
        ValidatePeriod(month, year);
        var liquidations = await _context.StaffPayments.AsNoTracking()
            .Where(sp => sp.AcademyId == academyId && sp.PeriodMonth == month && sp.PeriodYear == year
                && sp.Status != StaffPaymentStatus.Draft)
            .OrderBy(sp => sp.Staff.FirstName).ThenBy(sp => sp.PeriodStart)
            .Select(sp => new PayrollMonthLiquidationDto
            {
                Id = sp.Id,
                StaffName = sp.Staff.FirstName + " " + sp.Staff.LastName,
                PeriodStart = sp.PeriodStart,
                PeriodEnd = sp.PeriodEnd,
                Gross = sp.BaseAmount + sp.UnitsAmount + sp.Bonuses,
                AdvancesDiscounted = sp.Lines.Where(l => l.Kind == StaffPaymentLineKind.Advance).Sum(l => (decimal?)l.Amount) ?? 0m,
                OtherDeductions = sp.Lines.Where(l => l.Kind != StaffPaymentLineKind.Advance && l.Kind != StaffPaymentLineKind.Bonus).Sum(l => (decimal?)l.Amount) ?? 0m,
                Net = sp.TotalPaid,
                Paid = sp.Status == StaffPaymentStatus.Paid,
                PaidAt = sp.PaidAt,
                PaymentMethod = sp.PaymentMethod
            })
            .ToListAsync();

        var advances = await _context.StaffAdvances.AsNoTracking()
            .Where(a => a.AcademyId == academyId && a.PeriodYear == year && a.PeriodMonth == month)
            .OrderBy(a => a.Date)
            .Select(a => new PayrollMonthAdvanceDto
            {
                Id = a.Id,
                StaffId = a.StaffId,
                Date = a.Date,
                Concept = a.Concept,
                Amount = a.Amount,
                Method = a.Method,
                Discounted = a.StaffPaymentId != null
            })
            .ToListAsync();
        var ids = advances.Select(a => a.StaffId).Distinct().ToList();
        var names = await _context.Users.AsNoTracking().Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FirstName + " " + u.LastName);
        advances.ForEach(a => a.StaffName = names.GetValueOrDefault(a.StaffId, ""));

        return new PayrollMonthDetailDto { Liquidations = liquidations, Advances = advances };
    }

    // ══════════════════════════════════════════
    // TREND DATA (Last N months)
    // ══════════════════════════════════════════
    public async Task<List<MonthlyTrendDto>> GetTrendDataAsync(Guid academyId, int months = 6)
    {
        months = Math.Clamp(months, 1, 24);
        var result = new List<MonthlyTrendDto>();
        var now = AcademyClock.Now;
        var shortMonths = new[] { "Ene","Feb","Mar","Abr","May","Jun","Jul","Ago","Sep","Oct","Nov","Dic" };

        for (int i = months - 1; i >= 0; i--)
        {
            var refDate = new DateTime(now.Year, now.Month, 1).AddMonths(-i);
            var s = await ComputeMonthAsync(academyId, refDate.Month, refDate.Year, includeBreakdown: false);

            result.Add(new MonthlyTrendDto
            {
                Label = $"{shortMonths[refDate.Month - 1]} {refDate.Year}",
                Income = s.TotalIncome,
                StoreRevenue = s.TotalStoreRevenue,
                Expenses = s.TotalExpenses,
                StaffPayments = s.TotalStaffPayments,
                Discounts = s.TotalDiscounts,
                NetBalance = s.NetBalance
            });
        }

        return result;
    }

    // ══════════════════════════════════════════
    // FINANCIAL GOALS
    // ══════════════════════════════════════════
    public async Task<FinancialGoalDto?> GetGoalAsync(Guid academyId, int month, int year)
    {
        var goal = await _context.FinancialGoals
            .FirstOrDefaultAsync(g => g.AcademyId == academyId && g.Month == month && g.Year == year);

        if (goal == null) return null;

        var summary = await GetFinanceSummaryAsync(academyId, month, year);

        var incomeProgress = goal.TargetIncome > 0 ? (summary.TotalIncome / goal.TargetIncome) * 100 : 0;
        var profitProgress = goal.TargetProfit > 0 ? (summary.NetBalance / goal.TargetProfit) * 100 : 0;
        
        // Prevent negative progress or missing values if we exceed the goal
        var missingIncome = goal.TargetIncome - summary.TotalIncome;
        if (missingIncome < 0) missingIncome = 0;

        return new FinancialGoalDto
        {
            Id = goal.Id,
            Month = goal.Month,
            Year = goal.Year,
            TargetIncome = goal.TargetIncome,
            TargetProfit = goal.TargetProfit,
            Status = goal.Status.ToString(),
            CurrentIncome = summary.TotalIncome,
            CurrentProfit = summary.NetBalance,
            IncomeProgress = Math.Min(100, Math.Round(incomeProgress, 1)),
            ProfitProgress = Math.Min(100, Math.Round(profitProgress, 1)),
            MissingIncome = missingIncome
        };
    }

    public async Task<FinancialGoalDto> UpsertGoalAsync(Guid academyId, CreateFinancialGoalDto dto)
    {
        var goal = await _context.FinancialGoals
            .FirstOrDefaultAsync(g => g.AcademyId == academyId && g.Month == dto.Month && g.Year == dto.Year);

        if (goal == null)
        {
            goal = new FinancialGoal
            {
                AcademyId = academyId,
                Month = dto.Month,
                Year = dto.Year,
                TargetIncome = dto.TargetIncome,
                TargetProfit = dto.TargetProfit,
                Status = FinancialGoalStatus.InProgress,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.FinancialGoals.Add(goal);
        }
        else
        {
            goal.TargetIncome = dto.TargetIncome;
            goal.TargetProfit = dto.TargetProfit;
            goal.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return await GetGoalAsync(academyId, dto.Month, dto.Year) ?? throw new Exception("Error al recuperar la meta.");
    }

    // ══════════════════════════════════════════
    // MONTHLY CLOSINGS
    // ══════════════════════════════════════════
    public async Task<MonthlyClosingDto?> GetMonthlyClosingAsync(Guid academyId, int month, int year)
    {
        var closing = await _context.MonthlyClosings
            .Include(c => c.ClosedBy)
            .FirstOrDefaultAsync(c => c.AcademyId == academyId && c.Month == month && c.Year == year);

        if (closing == null) return null;

        return new MonthlyClosingDto
        {
            Id = closing.Id,
            Month = closing.Month,
            Year = closing.Year,
            TotalIncome = closing.TotalIncome,
            TotalExpenses = closing.TotalExpenses,
            NetProfit = closing.NetProfit,
            PettyCashBalance = closing.PettyCashBalance,
            Status = closing.Status.ToString(),
            ClosedAt = closing.ClosedAt,
            ClosedByName = closing.ClosedBy != null ? $"{closing.ClosedBy.FirstName} {closing.ClosedBy.LastName}" : null,
            Notes = closing.Notes
        };
    }

    /// <summary>
    /// Cierra el mes: guarda una "foto" de los totales (MonthlyClosing) y BLOQUEA el periodo
    /// (FinancialPeriod) para cobros, ventas, gastos y nómina. Se puede reabrir con TogglePeriodClose.
    /// </summary>
    public async Task<MonthlyClosingDto> CloseMonthAsync(Guid academyId, Guid closedBy, CloseMonthDto dto)
    {
        ValidatePeriod(dto.Month, dto.Year);

        if (await _periods.IsClosedAsync(academyId, dto.Year, dto.Month))
            throw new Exception("El mes ya se encuentra cerrado.");

        var summary = await GetFinanceSummaryAsync(academyId, dto.Month, dto.Year);

        var pettyCashBalance = await _context.PettyCashes
            .Where(p => p.AcademyId == academyId && p.Month == dto.Month && p.Year == dto.Year)
            .SumAsync(p => (decimal?)p.CurrentBalance) ?? 0m;

        var existing = await _context.MonthlyClosings
            .FirstOrDefaultAsync(c => c.AcademyId == academyId && c.Month == dto.Month && c.Year == dto.Year);

        if (existing == null)
        {
            existing = new MonthlyClosing
            {
                AcademyId = academyId,
                Month = dto.Month,
                Year = dto.Year,
                CreatedAt = DateTime.UtcNow
            };
            _context.MonthlyClosings.Add(existing);
        }

        existing.TotalIncome = summary.TotalIncome + summary.TotalStoreRevenue;
        existing.TotalExpenses = summary.TotalExpenses + summary.TotalStaffPayments;
        existing.NetProfit = summary.NetBalance;
        existing.PettyCashBalance = pettyCashBalance;
        existing.Status = MonthlyClosingStatus.Closed;
        existing.ClosedAt = DateTime.UtcNow;
        existing.ClosedById = closedBy;
        existing.Notes = dto.Notes;
        existing.UpdatedAt = DateTime.UtcNow;

        await SetPeriodStateAsync(academyId, dto.Year, dto.Month, closed: true, userId: closedBy);

        _audit.Add(academyId, "finances.period.close", nameof(MonthlyClosing), existing.Id,
            new { dto.Year, dto.Month, existing.TotalIncome, existing.TotalExpenses, existing.NetProfit, dto.Notes });

        await _context.SaveChangesAsync();

        return await GetMonthlyClosingAsync(academyId, dto.Month, dto.Year) ?? throw new Exception("Error al recuperar el cierre.");
    }

    /// <summary>Marca el periodo como cerrado/abierto en FinancialPeriods (sin guardar).</summary>
    private async Task<FinancialPeriod> SetPeriodStateAsync(Guid academyId, int year, int month, bool closed, Guid userId)
    {
        var period = await _context.FinancialPeriods
            .FirstOrDefaultAsync(p => p.AcademyId == academyId && p.Year == year && p.Month == month);

        if (period == null)
        {
            period = new FinancialPeriod { Id = Guid.NewGuid(), AcademyId = academyId, Year = year, Month = month };
            _context.FinancialPeriods.Add(period);
        }

        period.IsClosed = closed;
        if (closed)
        {
            period.ClosedAt = DateTime.UtcNow;
            period.ClosedByUserId = userId;
        }
        else
        {
            period.ReopenedAt = DateTime.UtcNow;
            period.ReopenedByUserId = userId;
        }
        return period;
    }

    // ══════════════════════════════════════════
    // FINANCIAL CLOSE
    // ══════════════════════════════════════════
    public async Task<FinancialPeriodDto> GetPeriodStatusAsync(Guid academyId, int month, int year)
    {
        ValidatePeriod(month, year);
        var period = await _context.FinancialPeriods.AsNoTracking()
            .FirstOrDefaultAsync(p => p.AcademyId == academyId && p.Year == year && p.Month == month);

        return new FinancialPeriodDto
        {
            Id = period?.Id ?? Guid.Empty,
            Year = year,
            Month = month,
            // Considera también cierres antiguos registrados solo en MonthlyClosings
            IsClosed = await _periods.IsClosedAsync(academyId, year, month),
            ClosedAt = period?.ClosedAt,
            ClosedByUserId = period?.ClosedByUserId
        };
    }

    public async Task<FinancialPeriodDto> TogglePeriodCloseAsync(Guid academyId, int month, int year, Guid userId)
    {
        ValidatePeriod(month, year);
        var willClose = !await _periods.IsClosedAsync(academyId, year, month);

        var period = await SetPeriodStateAsync(academyId, year, month, willClose, userId);

        if (!willClose)
        {
            // Al reabrir, la foto del cierre deja de estar vigente.
            var closing = await _context.MonthlyClosings
                .FirstOrDefaultAsync(c => c.AcademyId == academyId && c.Year == year && c.Month == month);
            if (closing != null)
            {
                closing.Status = MonthlyClosingStatus.Open;
                closing.UpdatedAt = DateTime.UtcNow;
            }
        }

        _audit.Add(academyId, willClose ? "finances.period.close" : "finances.period.reopen",
            nameof(FinancialPeriod), period.Id, new { year, month });

        await _context.SaveChangesAsync();

        return new FinancialPeriodDto
        {
            Id = period.Id,
            Year = period.Year,
            Month = period.Month,
            IsClosed = period.IsClosed,
            ClosedAt = period.ClosedAt,
            ClosedByUserId = period.ClosedByUserId
        };
    }
}
