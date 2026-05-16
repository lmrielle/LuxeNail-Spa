using LuxeNail_Spa.Data;
using LuxeNail_Spa.Models;
using LuxeNail_Spa.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxeNail_Spa.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public AppointmentsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddAppointmentViewModel viewModel)
        {
            var appointment = new Appointment
            {
                CustomerName = viewModel.CustomerName,
                Email = viewModel.Email,
                Phone = viewModel.Phone,
                Service = viewModel.Service,
                AppointmentDate = viewModel.AppointmentDate
            };

            await dbContext.Appointments.AddAsync(appointment);
            await dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] =
            "Your appointment has been successfully booked. We will contact you through email to confirm your appointment.";

            return RedirectToAction("List");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var appointments = await dbContext.Appointments.ToListAsync();

            return View(appointments);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var appointment = await dbContext.Appointments.FindAsync(id);

            return View(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Appointment viewModel)
        {
            var appointment = await dbContext.Appointments.FindAsync(viewModel.Id);

            if (appointment != null)
            {
                appointment.CustomerName = viewModel.CustomerName;
                appointment.Email = viewModel.Email;
                appointment.Phone = viewModel.Phone;
                appointment.Service = viewModel.Service;
                appointment.AppointmentDate = viewModel.AppointmentDate;

                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var appointment = await dbContext.Appointments.FindAsync(id);

            if (appointment != null)
            {
                dbContext.Appointments.Remove(appointment);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }
    }
}