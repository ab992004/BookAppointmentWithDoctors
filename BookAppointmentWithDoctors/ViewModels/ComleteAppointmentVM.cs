namespace BookAppointmentWithDoctors.ViewModels
{
    public record ComleteAppointmentVM(int doctorId, string patientName, DateTime appointmentDate, TimeSpan appointmentTime);
}
