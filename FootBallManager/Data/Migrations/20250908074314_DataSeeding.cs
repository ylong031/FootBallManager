using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FootBallManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class DataSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "00fe64fc-5fe5-4c57-9c42-7467f072329c", null, "Manager", "Manager" },
                    { "6fb4f8bd-053f-49b2-913f-e8328357b4a2", null, "Player", "Player" },
                    { "889e93dc-ddca-47f1-bd27-8c2e8cd40a1d", null, "Administrator", "Administrator" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "72689a89-0739-4534-834c-23964c08d148", 0, "c8631fed-0326-4f8c-a955-decaac2a020c", "admin@gmail.com", true, false, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEEQMkz3m8mdSLDmKfdhaae179Mv36OWWcenNGB45ShQQPzpBsFeciJJKhb6vGMZRhA==", null, false, "9713deb3-8046-4cdd-94d9-491bb9b6b006", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "889e93dc-ddca-47f1-bd27-8c2e8cd40a1d", "72689a89-0739-4534-834c-23964c08d148" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00fe64fc-5fe5-4c57-9c42-7467f072329c");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6fb4f8bd-053f-49b2-913f-e8328357b4a2");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "889e93dc-ddca-47f1-bd27-8c2e8cd40a1d", "72689a89-0739-4534-834c-23964c08d148" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "889e93dc-ddca-47f1-bd27-8c2e8cd40a1d");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "72689a89-0739-4534-834c-23964c08d148");
        }
    }
}
