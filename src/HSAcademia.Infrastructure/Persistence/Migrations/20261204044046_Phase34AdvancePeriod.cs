using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HSAcademia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Phase34AdvancePeriod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "period_month",
                table: "staff_advances",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "period_year",
                table: "staff_advances",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Adelantos ya incluidos en una liquidación: el periodo de esa liquidación.
            // El resto: el mes de su fecha.
            migrationBuilder.Sql(@"
                UPDATE staff_advances a SET period_year = p.period_year, period_month = p.period_month
                FROM staff_payments p
                WHERE p.id = COALESCE(a.staff_payment_id,
                    (SELECT l.staff_payment_id FROM staff_payment_lines l JOIN staff_payments sp ON sp.id = l.staff_payment_id
                     WHERE l.staff_advance_id = a.id AND NOT sp.is_deleted ORDER BY sp.period_end LIMIT 1));
                UPDATE staff_advances SET period_year = EXTRACT(YEAR FROM date)::int, period_month = EXTRACT(MONTH FROM date)::int
                WHERE period_year = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "period_month",
                table: "staff_advances");

            migrationBuilder.DropColumn(
                name: "period_year",
                table: "staff_advances");
        }
    }
}
