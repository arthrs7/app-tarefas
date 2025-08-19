using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app_tarefas.Migrations
{
    /// <inheritdoc />
    public partial class AddNomeDeExibicaoToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NomeDeExibicao",
                table: "AspNetUsers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NomeDeExibicao",
                table: "AspNetUsers");
        }
    }
}
