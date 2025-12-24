using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineClub.Migrations.CineDb
{
    /// <inheritdoc />
    public partial class AddEditedAtToReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EditedAtUtc",
                table: "Reviews",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EditedAtUtc",
                table: "Reviews");
        }
    }
}
