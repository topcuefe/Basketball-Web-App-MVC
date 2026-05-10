using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Euroleague_Uygulaması.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchWeek : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MatchWeek",
                table: "Matches",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MatchWeek",
                table: "Matches");
        }
    }
}
