using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shelves.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class DataSeedingRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    {Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), "Owner", "OWNER" },
                    { Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), "Librarian", "LIBRARIAN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete From [AspNetRoles]");
        }
    }
}
