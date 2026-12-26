using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EXAMMM.Migrations
{
    /// <inheritdoc />
    public partial class CreateStageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Encadrants_Departements_Id_Dep",
                table: "Encadrants");

            migrationBuilder.AddColumn<int>(
                name: "StageId",
                table: "Stages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stages_StageId",
                table: "Stages",
                column: "StageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Encadrants_Departements_Id_Dep",
                table: "Encadrants",
                column: "Id_Dep",
                principalTable: "Departements",
                principalColumn: "Id_Dep",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_Stages_StageId",
                table: "Stages",
                column: "StageId",
                principalTable: "Stages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Encadrants_Departements_Id_Dep",
                table: "Encadrants");

            migrationBuilder.DropForeignKey(
                name: "FK_Stages_Stages_StageId",
                table: "Stages");

            migrationBuilder.DropIndex(
                name: "IX_Stages_StageId",
                table: "Stages");

            migrationBuilder.DropColumn(
                name: "StageId",
                table: "Stages");

            migrationBuilder.AddForeignKey(
                name: "FK_Encadrants_Departements_Id_Dep",
                table: "Encadrants",
                column: "Id_Dep",
                principalTable: "Departements",
                principalColumn: "Id_Dep",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
