using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EXAMMM.Migrations
{
    /// <inheritdoc />
    public partial class AddStageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SujetStageId = table.Column<int>(type: "int", nullable: false),
                    StagiaireId = table.Column<int>(type: "int", nullable: false),
                    EncadrantId = table.Column<int>(type: "int", nullable: false),
                    DateDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateFin = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stages_Encadrants_EncadrantId",
                        column: x => x.EncadrantId,
                        principalTable: "Encadrants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stages_Stagiaires_StagiaireId",
                        column: x => x.StagiaireId,
                        principalTable: "Stagiaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stages_SujetStages_SujetStageId",
                        column: x => x.SujetStageId,
                        principalTable: "SujetStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stages_EncadrantId",
                table: "Stages",
                column: "EncadrantId");

            migrationBuilder.CreateIndex(
                name: "IX_Stages_StagiaireId",
                table: "Stages",
                column: "StagiaireId");

            migrationBuilder.CreateIndex(
                name: "IX_Stages_SujetStageId",
                table: "Stages",
                column: "SujetStageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stages");
        }
    }
}
