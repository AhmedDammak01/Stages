using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EXAMMM.Migrations
{
    /// <inheritdoc />
    public partial class CreateSujetStageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stages_Encadrants_EncadrantId",
                table: "Stages");

            migrationBuilder.DropForeignKey(
                name: "FK_Stages_Stagiaires_StagiaireId",
                table: "Stages");

            migrationBuilder.DropForeignKey(
                name: "FK_Stages_SujetStages_SujetStageId",
                table: "Stages");

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_Encadrants_EncadrantId",
                table: "Stages",
                column: "EncadrantId",
                principalTable: "Encadrants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_Stagiaires_StagiaireId",
                table: "Stages",
                column: "StagiaireId",
                principalTable: "Stagiaires",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_SujetStages_SujetStageId",
                table: "Stages",
                column: "SujetStageId",
                principalTable: "SujetStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stages_Encadrants_EncadrantId",
                table: "Stages");

            migrationBuilder.DropForeignKey(
                name: "FK_Stages_Stagiaires_StagiaireId",
                table: "Stages");

            migrationBuilder.DropForeignKey(
                name: "FK_Stages_SujetStages_SujetStageId",
                table: "Stages");

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_Encadrants_EncadrantId",
                table: "Stages",
                column: "EncadrantId",
                principalTable: "Encadrants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_Stagiaires_StagiaireId",
                table: "Stages",
                column: "StagiaireId",
                principalTable: "Stagiaires",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_SujetStages_SujetStageId",
                table: "Stages",
                column: "SujetStageId",
                principalTable: "SujetStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
