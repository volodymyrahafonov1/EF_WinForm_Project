using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PZ_2_NET.Migrations
{
    /// <inheritdoc />
    public partial class CustomersMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumberOfSessions = table.Column<int>(type: "int", nullable: false),
                    FavoriteWeaponID = table.Column<int>(type: "int", nullable: false),
                    LocationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerID);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerID", "CustomerName", "FavoriteWeaponID", "LocationID", "NumberOfSessions" },
                values: new object[,]
                {
                    { 1, "John", 0, 0, 5 },
                    { 2, "Eugene", 2, 0, 3 },
                    { 3, "Alexandr", 0, 1, 10 },
                    { 4, "Danylo", 0, 0, 14 },
                    { 5, "Igor", 1, 0, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
