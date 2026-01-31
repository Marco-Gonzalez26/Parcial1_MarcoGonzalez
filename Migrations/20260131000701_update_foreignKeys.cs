using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parcial1_MarcoGonzalez.Migrations
{
    /// <inheritdoc />
    public partial class update_foreignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alquiler_Cliente_cliente_id1",
                table: "Alquiler");

            migrationBuilder.DropForeignKey(
                name: "FK_Alquiler_Vehiculo_vehiculo_id1",
                table: "Alquiler");

            migrationBuilder.DropIndex(
                name: "IX_Alquiler_cliente_id1",
                table: "Alquiler");

            migrationBuilder.DropIndex(
                name: "IX_Alquiler_vehiculo_id1",
                table: "Alquiler");

            migrationBuilder.DropColumn(
                name: "cliente_id1",
                table: "Alquiler");

            migrationBuilder.DropColumn(
                name: "vehiculo_id1",
                table: "Alquiler");

            migrationBuilder.CreateIndex(
                name: "IX_Alquiler_cliente_id",
                table: "Alquiler",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "IX_Alquiler_vehiculo_id",
                table: "Alquiler",
                column: "vehiculo_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Alquiler_Cliente_cliente_id",
                table: "Alquiler",
                column: "cliente_id",
                principalTable: "Cliente",
                principalColumn: "cliente_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Alquiler_Vehiculo_vehiculo_id",
                table: "Alquiler",
                column: "vehiculo_id",
                principalTable: "Vehiculo",
                principalColumn: "vehiculo_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alquiler_Cliente_cliente_id",
                table: "Alquiler");

            migrationBuilder.DropForeignKey(
                name: "FK_Alquiler_Vehiculo_vehiculo_id",
                table: "Alquiler");

            migrationBuilder.DropIndex(
                name: "IX_Alquiler_cliente_id",
                table: "Alquiler");

            migrationBuilder.DropIndex(
                name: "IX_Alquiler_vehiculo_id",
                table: "Alquiler");

            migrationBuilder.AddColumn<int>(
                name: "cliente_id1",
                table: "Alquiler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "vehiculo_id1",
                table: "Alquiler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Alquiler_cliente_id1",
                table: "Alquiler",
                column: "cliente_id1");

            migrationBuilder.CreateIndex(
                name: "IX_Alquiler_vehiculo_id1",
                table: "Alquiler",
                column: "vehiculo_id1");

            migrationBuilder.AddForeignKey(
                name: "FK_Alquiler_Cliente_cliente_id1",
                table: "Alquiler",
                column: "cliente_id1",
                principalTable: "Cliente",
                principalColumn: "cliente_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Alquiler_Vehiculo_vehiculo_id1",
                table: "Alquiler",
                column: "vehiculo_id1",
                principalTable: "Vehiculo",
                principalColumn: "vehiculo_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
