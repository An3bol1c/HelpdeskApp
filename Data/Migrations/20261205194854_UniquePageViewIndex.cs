using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpdeskApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class UniquePageViewIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PageViews_Page",
                table: "PageViews",
                column: "Page",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PageViews_Page",
                table: "PageViews");
        }
    }
}
