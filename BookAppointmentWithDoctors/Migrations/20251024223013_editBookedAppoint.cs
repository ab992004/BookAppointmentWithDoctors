using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookAppointmentWithDoctors.Migrations
{
    /// <inheritdoc />
    public partial class editBookedAppoint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "BookedAppointments");

            migrationBuilder.DropColumn(
                name: "PatientPhone",
                table: "BookedAppointments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "BookedAppointments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PatientPhone",
                table: "BookedAppointments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
