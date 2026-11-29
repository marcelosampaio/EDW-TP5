using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDW_TP5.Migrations
{
    /// <inheritdoc />
    public partial class AddConsumos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consumos",
                columns: table => new
                {
                    ConsumoId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataHora = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Quantidade = table.Column<int>(type: "INTEGER", nullable: false),
                    Valor = table.Column<decimal>(type: "TEXT", nullable: false),
                    CarteiraDigitalId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProdutoId = table.Column<int>(type: "INTEGER", nullable: false),
                    VendedorId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consumos", x => x.ConsumoId);
                    table.ForeignKey(
                        name: "FK_Consumos_CarteirasDigitais_CarteiraDigitalId",
                        column: x => x.CarteiraDigitalId,
                        principalTable: "CarteirasDigitais",
                        principalColumn: "CarteiraDigitalId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Consumos_Funcionarios_VendedorId",
                        column: x => x.VendedorId,
                        principalTable: "Funcionarios",
                        principalColumn: "FuncionarioId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Consumos_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "ProdutoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consumos_CarteiraDigitalId",
                table: "Consumos",
                column: "CarteiraDigitalId");

            migrationBuilder.CreateIndex(
                name: "IX_Consumos_ProdutoId",
                table: "Consumos",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_Consumos_VendedorId",
                table: "Consumos",
                column: "VendedorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consumos");
        }
    }
}
