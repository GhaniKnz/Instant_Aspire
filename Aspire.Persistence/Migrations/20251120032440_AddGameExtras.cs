using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aspire.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGameExtras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Editions",
                table: "T_Games",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeatureList",
                table: "T_Games",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Editions",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "FeatureList",
                table: "T_Games");
        }
    }
}
