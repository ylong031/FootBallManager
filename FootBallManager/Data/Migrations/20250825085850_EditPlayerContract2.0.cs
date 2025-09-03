using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootBallManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class EditPlayerContract20 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Salary",
                table: "PlayerContracts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Salary",
                table: "PlayerContracts");
        }
    }
}
