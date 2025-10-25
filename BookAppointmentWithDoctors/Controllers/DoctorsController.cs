using BookAppointmentWithDoctors.Data;
using BookAppointmentWithDoctors.Models;
using BookAppointmentWithDoctors.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAppointmentWithDoctors.Controllers
{
    public class DoctorsController : Controller
    {
        readonly AppDbContext _context;
        public DoctorsController(AppDbContext context) 
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult BookAppointment(string Name, string Specialization, int page = 1)
        {
            
            var doctors = _context.Doctors.AsQueryable();
            #region Filter Section
            if (Name is not null)
            {
                doctors = doctors.Where(d => d.Name.Contains(Name));
                ViewBag.Name = Name;
            }
            if(Specialization is not null)
            {
                doctors = doctors.Where(d => d.Specialization.Contains(Specialization));
                ViewBag.Specialization = Specialization;
            }
            #endregion
            #region pagination
            ViewBag.totalPages = Math.Ceiling(doctors.Count() / 2.0);
            if(page > ViewBag.totalPages || page <1)
            {
                return NotFound();
            }
            ViewBag.currentPage = page;
            doctors = doctors.Skip((page - 1) * 2).Take(2);
            #endregion
            return View(doctors.AsEnumerable());
        }

        [HttpGet]
        public IActionResult CompleteAppointment(int id)
        {
            var doctor = _context.Doctors.Find(id);

            if (doctor == null)
            {
                return NotFound();
            }
            ViewBag.DoctorId = id;
            ViewBag.DoctorName = doctor.Name;
            return View();
        }
        [HttpPost]
        public IActionResult CompleteAppointment(ComleteAppointmentVM comleteAppointmentVM)
        {
            BookedAppointment bookAppointment = new BookedAppointment
            {
                DoctorId = comleteAppointmentVM.doctorId,
                PatientName = comleteAppointmentVM.patientName,
                AppointmentDate = comleteAppointmentVM.appointmentDate,
                AppointmentTime = comleteAppointmentVM.appointmentTime,
            };
            _context.BookedAppointments.Add(bookAppointment);
            _context.SaveChanges();
            return RedirectToAction(nameof(ReservationsManagement));
        }
        public IActionResult ReservationsManagement()
        {
            var bookedAp = _context.BookedAppointments.AsEnumerable();
            return View(bookedAp);
        }
    }
}
