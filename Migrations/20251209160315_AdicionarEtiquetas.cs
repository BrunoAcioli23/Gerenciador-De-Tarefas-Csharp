using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GerenciadorDeTarefas.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarEtiquetas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Situacao",
                table: "Cartoes");

            migrationBuilder.CreateTable(
                name: "Etiquetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiquetas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CardEtiquetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardId = table.Column<int>(type: "int", nullable: false),
                    EtiquetaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardEtiquetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CardEtiquetas_Cartoes_CardId",
                        column: x => x.CardId,
                        principalTable: "Cartoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CardEtiquetas_Etiquetas_EtiquetaId",
                        column: x => x.EtiquetaId,
                        principalTable: "Etiquetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Etiquetas",
                columns: new[] { "Id", "Cor", "Nome" },
                values: new object[,]
                {
                    { 1, "#FF5733", "Urgente" },
                    { 2, "#FFC300", "Importante" },
                    { 3, "#C70039", "Bug" },
                    { 4, "#28B463", "Melhoria" },
                    { 5, "#3498DB", "Documentação" },
                    { 6, "#9B59B6", "Teste" },
                    { 7, "#F39C12", "Em Progresso" },
                    { 8, "#2ECC71", "Concluído" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CardEtiquetas_CardId",
                table: "CardEtiquetas",
                column: "CardId");

            migrationBuilder.CreateIndex(
                name: "IX_CardEtiquetas_EtiquetaId",
                table: "CardEtiquetas",
                column: "EtiquetaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CardEtiquetas");

            migrationBuilder.DropTable(
                name: "Etiquetas");

            migrationBuilder.AddColumn<string>(
                name: "Situacao",
                table: "Cartoes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
