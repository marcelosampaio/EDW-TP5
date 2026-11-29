using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDW_TP5.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueQrCodeIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CarteirasDigitais_QrCode",
                table: "CarteirasDigitais",
                column: "QrCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CarteirasDigitais_QrCode",
                table: "CarteirasDigitais");
        }
    }
}
