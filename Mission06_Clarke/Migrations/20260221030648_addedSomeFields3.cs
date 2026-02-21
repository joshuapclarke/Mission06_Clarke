using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mission06_Clarke.Migrations
{
    /// <inheritdoc />
    public partial class addedSomeFields3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_HiltonMovies_CategoryId",
                table: "HiltonMovies",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_HiltonMovies_Categories_CategoryId",
                table: "HiltonMovies",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HiltonMovies_Categories_CategoryId",
                table: "HiltonMovies");

            migrationBuilder.DropIndex(
                name: "IX_HiltonMovies_CategoryId",
                table: "HiltonMovies");
        }
    }
}
