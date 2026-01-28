using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class intDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cliniques",
                columns: table => new
                {
                    CliniqueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Adresse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacite = table.Column<int>(type: "int", nullable: false),
                    NumTel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cliniques", x => x.CliniqueId);
                });

            migrationBuilder.CreateTable(
                name: "patients",
                columns: table => new
                {
                    CIN = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    NomComplet_Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NomComplet_Prenom = table.Column<int>(type: "int", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumDossier = table.Column<int>(type: "int", nullable: false),
                    NumTel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patients", x => x.CIN);
                });

            migrationBuilder.CreateTable(
                name: "chambres",
                columns: table => new
                {
                    NumeroChambre = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Prix = table.Column<double>(type: "float", nullable: false),
                    TypeChambre = table.Column<int>(type: "int", nullable: false),
                    CliniqueFK = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_chambres", x => x.NumeroChambre);
                    table.ForeignKey(
                        name: "FK_chambres_cliniques_CliniqueFK",
                        column: x => x.CliniqueFK,
                        principalTable: "cliniques",
                        principalColumn: "CliniqueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "admissions",
                columns: table => new
                {
                    DateAdmission = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChambreFK = table.Column<int>(type: "int", nullable: false),
                    PatientFK = table.Column<string>(type: "nvarchar(7)", nullable: false),
                    MotifAdmission = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NbJours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admissions", x => new { x.ChambreFK, x.PatientFK, x.DateAdmission });
                    table.ForeignKey(
                        name: "FK_admissions_chambres_ChambreFK",
                        column: x => x.ChambreFK,
                        principalTable: "chambres",
                        principalColumn: "NumeroChambre",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_admissions_patients_PatientFK",
                        column: x => x.PatientFK,
                        principalTable: "patients",
                        principalColumn: "CIN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_admissions_PatientFK",
                table: "admissions",
                column: "PatientFK");

            migrationBuilder.CreateIndex(
                name: "IX_chambres_CliniqueFK",
                table: "chambres",
                column: "CliniqueFK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admissions");

            migrationBuilder.DropTable(
                name: "chambres");

            migrationBuilder.DropTable(
                name: "patients");

            migrationBuilder.DropTable(
                name: "cliniques");
        }
    }
}
