using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EXAMMM.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departements",
                columns: table => new
                {
                    Id_Dep = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom_Dep = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChefDepartement = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departements", x => x.Id_Dep);
                });

            migrationBuilder.CreateTable(
                name: "Encadrants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Id_Dep = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encadrants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Encadrants_Departements_Id_Dep",
                        column: x => x.Id_Dep,
                        principalTable: "Departements",
                        principalColumn: "Id_Dep",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Encadrants_Id_Dep",
                table: "Encadrants",
                column: "Id_Dep");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Encadrants");

            migrationBuilder.DropTable(
                name: "Departements");
        }
    }
}
