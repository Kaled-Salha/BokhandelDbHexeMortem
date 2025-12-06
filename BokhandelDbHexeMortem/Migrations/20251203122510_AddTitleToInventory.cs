using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BokhandelDbHexeMortem.Migrations
{
    /// <inheritdoc />
    public partial class AddTitleToInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Inventories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_ISBN13",
                table: "Inventories",
                column: "ISBN13");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventories_Books_ISBN13",
                table: "Inventories",
                column: "ISBN13",
                principalTable: "Books",
                principalColumn: "ISBN13",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_Books_ISBN13",
                table: "Inventories");

            migrationBuilder.DropIndex(
                name: "IX_Inventories_ISBN13",
                table: "Inventories");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Inventories");
        }
    }
}
