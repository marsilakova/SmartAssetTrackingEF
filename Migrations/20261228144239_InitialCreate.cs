using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartAssetTrackingEF.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Offices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrencySymbol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExchangeRateToUsd = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OfficeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Offices_OfficeId",
                        column: x => x.OfficeId,
                        principalTable: "Offices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PriceUSD = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WarrantyExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assets_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Offices",
                columns: new[] { "Id", "Country", "Currency", "CurrencySymbol", "ExchangeRateToUsd", "Name" },
                values: new object[,]
                {
                    { 1, "Sweden", "SEK", "kr", 10.50m, "Stockholm Office" },
                    { 2, "USA", "USD", "$", 1.00m, "New York Office" },
                    { 3, "Germany", "EUR", "€", 0.92m, "Berlin Office" },
                    { 4, "Turkey", "TRY", "₺", 35.00m, "Istanbul Office" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Department", "Email", "FullName", "OfficeId" },
                values: new object[,]
                {
                    { 1, "Engineering", "anna.l@company.com", "Anna Lindqvist", 1 },
                    { 2, "Design", "sofia.b@company.com", "Sofia Berg", 1 },
                    { 3, "Finance", "michael.b@company.com", "Michael Brown", 2 },
                    { 4, "IT Support", "erik.s@company.com", "Erik Svensson", 3 },
                    { 5, "Sales", "mehmet.y@company.com", "Mehmet Yilmaz", 4 }
                });

            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "Id", "Brand", "Discriminator", "EmployeeId", "Model", "PriceUSD", "PurchaseDate", "SerialNumber", "WarrantyExpirationDate" },
                values: new object[,]
                {
                    { 1, "Apple", "Laptop", 1, "MacBook Pro 16", 2200m, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "SN-MBP-1001", new DateTime(2027, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Lenovo", "Laptop", 4, "ThinkPad X1 Carbon", 1850m, new DateTime(2024, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "SN-TPX-1002", new DateTime(2027, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Dell", "DesktopComputer", 3, "OptiPlex 7010", 1300m, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "SN-DEL-2001", new DateTime(2028, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Samsung", "MobilePhone", 5, "Galaxy S24", 950m, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "SN-SAM-3001", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Apple", "MobilePhone", 2, "iPhone 15 Pro", 1199m, new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "SN-IPH-3002", new DateTime(2027, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Apple", "Tablet", 1, "iPad Air M2", 799m, new DateTime(2025, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "SN-IPD-4001", new DateTime(2027, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assets_EmployeeId",
                table: "Assets",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_OfficeId",
                table: "Employees",
                column: "OfficeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Offices");
        }
    }
}
