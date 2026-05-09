using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Euroleague_Uygulaması.Migrations
{
    /// <inheritdoc />
    public partial class AddOverTimeScores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OTAwayScore",
                table: "Matches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OTHomeScore",
                table: "Matches",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OTAwayScore",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "OTHomeScore",
                table: "Matches");
        }
    }
}
