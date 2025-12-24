using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineClub.Migrations.CineDb
{
    /// <inheritdoc />
    public partial class AddAuthorUsernameToReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuthorUsername",
                table: "Reviews",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorUsername",
                table: "Reviews");
        }
    }
}
