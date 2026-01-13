using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapp.Migrations
{
    /// <inheritdoc />
    public partial class AjusteDecimaisEColunas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CargoRemetente",
                table: "PedidosFaturas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmailCliente",
                table: "PedidosFaturas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmpresaRemetente",
                table: "PedidosFaturas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NomeCliente",
                table: "PedidosFaturas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NomeRemetente",
                table: "PedidosFaturas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoRemetente",
                table: "PedidosFaturas");

            migrationBuilder.DropColumn(
                name: "EmailCliente",
                table: "PedidosFaturas");

            migrationBuilder.DropColumn(
                name: "EmpresaRemetente",
                table: "PedidosFaturas");

            migrationBuilder.DropColumn(
                name: "NomeCliente",
                table: "PedidosFaturas");

            migrationBuilder.DropColumn(
                name: "NomeRemetente",
                table: "PedidosFaturas");
        }
    }
}
