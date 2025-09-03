using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootBallManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameModelName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayerPostion");

            migrationBuilder.CreateTable(
                name: "PlayerPosition",
                columns: table => new
                {
                    PlayersId = table.Column<int>(type: "int", nullable: false),
                    PostionsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerPosition", x => new { x.PlayersId, x.PostionsId });
                    table.ForeignKey(
                        name: "FK_PlayerPosition_Players_PlayersId",
                        column: x => x.PlayersId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayerPosition_Postions_PostionsId",
                        column: x => x.PostionsId,
                        principalTable: "Postions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerPosition_PostionsId",
                table: "PlayerPosition",
                column: "PostionsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayerPosition");

            migrationBuilder.CreateTable(
                name: "PlayerPostion",
                columns: table => new
                {
                    PlayersId = table.Column<int>(type: "int", nullable: false),
                    PostionsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerPostion", x => new { x.PlayersId, x.PostionsId });
                    table.ForeignKey(
                        name: "FK_PlayerPostion_Players_PlayersId",
                        column: x => x.PlayersId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayerPostion_Postions_PostionsId",
                        column: x => x.PostionsId,
                        principalTable: "Postions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerPostion_PostionsId",
                table: "PlayerPostion",
                column: "PostionsId");
        }
    }
}
