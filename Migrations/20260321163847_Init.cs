using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaUpscale.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentType = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    BlockedUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailedAttempts = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PrimerApellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SegundoApellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    Nacionalidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Sexo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CorreoPrincipal = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CorreoSecundario = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    TelefonoMovil = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TelefonoSecundario = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TipoContratacion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaContratacion = table.Column<DateOnly>(type: "date", nullable: true),
                    Cargo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Entidad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "BlockedUntil", "CreatedAt", "DocumentNumber", "DocumentType", "FailedAttempts", "IsActive", "IsBlocked", "LastLoginAt", "PasswordHash" },
                values: new object[] { 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "07079879", "DNI", 0, true, false, null, "$2a$12$ClkUWPefArbCBSdAr4ajJucnhwUJw.oHbOyKe35Lqyrpz90I5WpUy" });

            migrationBuilder.InsertData(
                table: "UserProfiles",
                columns: new[] { "Id", "Cargo", "CorreoPrincipal", "CorreoSecundario", "Entidad", "FechaContratacion", "FechaNacimiento", "Nacionalidad", "Nombres", "PrimerApellido", "SegundoApellido", "Sexo", "TelefonoMovil", "TelefonoSecundario", "TipoContratacion", "UserId" },
                values: new object[] { 1, "Administrador de Recursos", "test@minsa.gob.pe", null, "011 Ministerio de Salud", new DateOnly(2015, 3, 9), new DateOnly(1944, 4, 1), "Peruana", "July Camila", "Mendoza", "Quispe", "Femenino", "+51 999 999 999", null, "CAS", 1 });

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_UserId",
                table: "UserProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_DocumentType_DocumentNumber",
                table: "Users",
                columns: new[] { "DocumentType", "DocumentNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserProfiles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
