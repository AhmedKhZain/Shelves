using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shelves.Domain.Migrations
{
    /// <inheritdoc />
    public partial class updateparametersReservation2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Reservations",
                newName: "IsReturned");

            migrationBuilder.AddColumn<bool>(
                name: "IsLate",
                table: "Reservations",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLate",
                table: "Reservations");

            migrationBuilder.RenameColumn(
                name: "IsReturned",
                table: "Reservations",
                newName: "Status");
        }
    }
}
