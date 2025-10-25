using BookAppointmentWithDoctors.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookAppointmentWithDoctors.Data.Config
{
    public class BookedAppointmentsConfiguration : IEntityTypeConfiguration<BookedAppointment>
    {
        public void Configure(EntityTypeBuilder<BookedAppointment> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AppointmentDate).IsRequired();
            builder.Property(x => x.AppointmentTime).IsRequired();
            builder.HasOne(x => x.Doctor).WithMany(x => x.BookedAppointments).HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);

        }
    }
}
