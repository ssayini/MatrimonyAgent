using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MatriProfileService.Migrations
{
    /// <inheritdoc />
    public partial class MatriUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profiles_FirstName_LastName_Gender_Location",
                table: "Profiles");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_FirstName_LastName_Age_Gender_Location",
                table: "Profiles",
                columns: new[] { "FirstName", "LastName", "Age", "Gender", "Location" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profiles_FirstName_LastName_Age_Gender_Location",
                table: "Profiles");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_FirstName_LastName_Gender_Location",
                table: "Profiles",
                columns: new[] { "FirstName", "LastName", "Gender", "Location" });
        }
    }
}
