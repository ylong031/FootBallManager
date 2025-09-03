using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootBallManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class Editmodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlayerPosition_Positions_PostionsId",
                table: "PlayerPosition");

            migrationBuilder.RenameColumn(
                name: "PostionsId",
                table: "PlayerPosition",
                newName: "PositionsId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerPosition_PostionsId",
                table: "PlayerPosition",
                newName: "IX_PlayerPosition_PositionsId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerPosition_Positions_PositionsId",
                table: "PlayerPosition",
                column: "PositionsId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlayerPosition_Positions_PositionsId",
                table: "PlayerPosition");

            migrationBuilder.RenameColumn(
                name: "PositionsId",
                table: "PlayerPosition",
                newName: "PostionsId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerPosition_PositionsId",
                table: "PlayerPosition",
                newName: "IX_PlayerPosition_PostionsId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerPosition_Positions_PostionsId",
                table: "PlayerPosition",
                column: "PostionsId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
