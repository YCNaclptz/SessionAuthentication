using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserAuthentication",
                keyColumns: new[] { "AuthenticationId", "UserId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 1,
                column: "Action",
                value: "/Read");

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 2,
                column: "Action",
                value: "/Write");

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 3,
                column: "Action",
                value: "/Delete");

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 4,
                column: "Action",
                value: "/Admin");

            migrationBuilder.InsertData(
                table: "Authentications",
                columns: new[] { "Id", "Action", "AuthenticationId" },
                values: new object[] { 5, "/Weatherforecast", "auth005" });

            migrationBuilder.InsertData(
                table: "UserAuthentication",
                columns: new[] { "AuthenticationId", "UserId" },
                values: new object[] { 5, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserAuthentication",
                keyColumns: new[] { "AuthenticationId", "UserId" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 1,
                column: "Action",
                value: "Read");

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 2,
                column: "Action",
                value: "Write");

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 3,
                column: "Action",
                value: "Delete");

            migrationBuilder.UpdateData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 4,
                column: "Action",
                value: "Admin");

            migrationBuilder.InsertData(
                table: "UserAuthentication",
                columns: new[] { "AuthenticationId", "UserId" },
                values: new object[] { 1, 3 });
        }
    }
}
