using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartAssetTrackingEF.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastMaintenanceDate",
                table: "Assets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaintenanceNotes",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextMaintenanceDate",
                table: "Assets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "LastMaintenanceDate", "MaintenanceNotes", "NextMaintenanceDate" },
                values: new object[] { new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Battery health check & thermal paste cleaning", new DateTime(2027, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LastMaintenanceDate", "MaintenanceNotes", "NextMaintenanceDate" },
                values: new object[] { new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Keyboard replacement completed", new DateTime(2027, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "LastMaintenanceDate", "MaintenanceNotes", "NextMaintenanceDate" },
                values: new object[] { new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "RAM upgrade to 32GB & dust cleaning", new DateTime(2027, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "LastMaintenanceDate", "MaintenanceNotes", "NextMaintenanceDate" },
                values: new object[] { new DateTime(2026, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Screen protector & charging port inspection", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "LastMaintenanceDate", "MaintenanceNotes", "NextMaintenanceDate" },
                values: new object[] { new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Annual OS diagnostics", new DateTime(2027, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "LastMaintenanceDate", "MaintenanceNotes", "NextMaintenanceDate" },
                values: new object[] { new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Initial setup & MDM profile check", new DateTime(2027, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastMaintenanceDate",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "MaintenanceNotes",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "NextMaintenanceDate",
                table: "Assets");
        }
    }
}
