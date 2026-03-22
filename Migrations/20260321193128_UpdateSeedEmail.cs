using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaUpscale.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CorreoPrincipal",
                value: "xeyatester@gmail.com");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CorreoPrincipal",
                value: "test@minsa.gob.pe");
        }
    }
}
