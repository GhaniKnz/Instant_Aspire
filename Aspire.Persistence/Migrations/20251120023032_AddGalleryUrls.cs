using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aspire.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGalleryUrls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GalleryUrls",
                table: "T_Games",
                type: "nvarchar(1500)",
                maxLength: 1500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GalleryUrls",
                table: "T_Games");
        }
    }
}
