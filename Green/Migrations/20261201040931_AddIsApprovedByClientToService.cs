using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Green.Migrations
{
    /// <inheritdoc />
    public partial class AddIsApprovedByClientToService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApprovedByClient",
                table: "Services",
                type: "boolean",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApprovedByClient",
                table: "Services");
        }
    }
}
