using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shelves.Domain.Migrations
{
    /// <inheritdoc />
    public partial class updatereservation3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLate",
                table: "Reservations");

            migrationBuilder.AddColumn<int>(
                name: "CurrentReturnStatus",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentReturnStatus",
                table: "Reservations");

            migrationBuilder.AddColumn<bool>(
                name: "IsLate",
                table: "Reservations",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
