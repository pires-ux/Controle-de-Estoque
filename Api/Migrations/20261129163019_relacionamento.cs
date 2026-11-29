using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class relacionamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produtos_Usuarios_usuarioId",
                table: "Produtos");

            migrationBuilder.RenameColumn(
                name: "usuarioId",
                table: "Produtos",
                newName: "UsuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_Produtos_usuarioId",
                table: "Produtos",
                newName: "IX_Produtos_UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produtos_Usuarios_UsuarioId",
                table: "Produtos",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produtos_Usuarios_UsuarioId",
                table: "Produtos");

            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Produtos",
                newName: "usuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_Produtos_UsuarioId",
                table: "Produtos",
                newName: "IX_Produtos_usuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produtos_Usuarios_usuarioId",
                table: "Produtos",
                column: "usuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
