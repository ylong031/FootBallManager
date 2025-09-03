using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootBallManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class Changedbsetname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlayerPosition_Postions_PostionsId",
                table: "PlayerPosition");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Postions",
                table: "Postions");

            migrationBuilder.RenameTable(
                name: "Postions",
                newName: "Positions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Positions",
                table: "Positions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerPosition_Positions_PostionsId",
                table: "PlayerPosition",
                column: "PostionsId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlayerPosition_Positions_PostionsId",
                table: "PlayerPosition");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Positions",
                table: "Positions");

            migrationBuilder.RenameTable(
                name: "Positions",
                newName: "Postions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Postions",
                table: "Postions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerPosition_Postions_PostionsId",
                table: "PlayerPosition",
                column: "PostionsId",
                principalTable: "Postions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
