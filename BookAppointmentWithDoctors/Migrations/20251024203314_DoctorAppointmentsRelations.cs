using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookAppointmentWithDoctors.Migrations
{
    /// <inheritdoc />
    public partial class DoctorAppointmentsRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DoctorId",
                table: "BookedAppointments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BookedAppointments_DoctorId",
                table: "BookedAppointments",
                column: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookedAppointments_Doctors_DoctorId",
                table: "BookedAppointments",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookedAppointments_Doctors_DoctorId",
                table: "BookedAppointments");

            migrationBuilder.DropIndex(
                name: "IX_BookedAppointments_DoctorId",
                table: "BookedAppointments");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "BookedAppointments");
        }
    }
}
