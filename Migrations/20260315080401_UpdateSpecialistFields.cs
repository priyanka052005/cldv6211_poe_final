using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventEase.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSpecialistFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferenceNumber",
                table: "Clients");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Specialists",
                newName: "WorkNumber");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Specialists",
                newName: "WorkEmail");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeCode",
                table: "Specialists",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeCode",
                table: "Specialists");

            migrationBuilder.RenameColumn(
                name: "WorkNumber",
                table: "Specialists",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "WorkEmail",
                table: "Specialists",
                newName: "Email");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceNumber",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
