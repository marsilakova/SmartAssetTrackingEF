using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartAssetTrackingEF.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftwareLicensesManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SoftwareLicenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Vendor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnnualCostUsd = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftwareLicenses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetSoftwareLicenses",
                columns: table => new
                {
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    SoftwareLicenseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetSoftwareLicenses", x => new { x.AssetId, x.SoftwareLicenseId });
                    table.ForeignKey(
                        name: "FK_AssetSoftwareLicenses_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetSoftwareLicenses_SoftwareLicenses_SoftwareLicenseId",
                        column: x => x.SoftwareLicenseId,
                        principalTable: "SoftwareLicenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "SoftwareLicenses",
                columns: new[] { "Id", "AnnualCostUsd", "Name", "Vendor" },
                values: new object[,]
                {
                    { 1, 150m, "Microsoft 365 Business", "Microsoft" },
                    { 2, 289m, "JetBrains All Products", "JetBrains" },
                    { 3, 599m, "Adobe Creative Cloud", "Adobe" }
                });

            migrationBuilder.InsertData(
                table: "AssetSoftwareLicenses",
                columns: new[] { "AssetId", "SoftwareLicenseId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 2, 1 },
                    { 2, 2 },
                    { 3, 1 },
                    { 4, 1 },
                    { 5, 1 },
                    { 6, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetSoftwareLicenses_SoftwareLicenseId",
                table: "AssetSoftwareLicenses",
                column: "SoftwareLicenseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetSoftwareLicenses");

            migrationBuilder.DropTable(
                name: "SoftwareLicenses");
        }
    }
}
