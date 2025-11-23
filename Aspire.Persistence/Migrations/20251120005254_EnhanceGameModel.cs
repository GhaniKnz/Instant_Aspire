using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aspire.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceGameModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "T_Games",
                newName: "ThumbnailUrl");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "T_Games",
                newName: "DescriptionLong");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "T_Games",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Subtitle",
                table: "T_Games",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<string>(
                name: "CoverUrl",
                table: "T_Games",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionShort",
                table: "T_Games",
                type: "nvarchar(350)",
                maxLength: 350,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Genre",
                table: "T_Games",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "T_Games",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "T_Games",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Publisher",
                table: "T_Games",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ReleaseDate",
                table: "T_Games",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "T_Games",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverUrl",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "DescriptionShort",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "Genre",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "Publisher",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "ReleaseDate",
                table: "T_Games");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "T_Games");

            migrationBuilder.RenameColumn(
                name: "ThumbnailUrl",
                table: "T_Games",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "DescriptionLong",
                table: "T_Games",
                newName: "Description");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "T_Games",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Subtitle",
                table: "T_Games",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);
        }
    }
}
