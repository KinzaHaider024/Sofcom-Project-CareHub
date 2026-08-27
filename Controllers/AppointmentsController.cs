using CareHub.Models;
using CareHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(
            IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // GET: api/Appointments
        // Any logged-in user can access
        [HttpGet]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments =
                await _appointmentService.GetAllAppointmentsAsync();

            return Ok(appointments);
        }

        // GET: api/Appointments/5
        // Any logged-in user can access
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppointmentById(int id)
        {
            var appointment =
                await _appointmentService.GetAppointmentByIdAsync(id);

            if (appointment == null)
            {
                return NotFound(new
                {
                    message = "Appointment not found."
                });
            }

            return Ok(appointment);
        }

        // POST: api/Appointments
        // ONLY Admin can create
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> AddAppointment(
            Appointment appointment)
        {
            int id =
                await _appointmentService.AddAppointmentAsync(appointment);

            appointment.Id = id;

            return CreatedAtAction(
                nameof(GetAppointmentById),
                new { id = appointment.Id },
                appointment);
        }

        // PUT: api/Appointments/5
        // ONLY Admin can update
        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(
            int id,
            Appointment appointment)
        {
            bool updated =
                await _appointmentService
                    .UpdateAppointmentAsync(id, appointment);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Appointment not found."
                });
            }

            return Ok(new
            {
                message = "Appointment updated successfully."
            });
        }

        // DELETE: api/Appointments/5
        // ONLY Admin can delete
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            bool deleted =
                await _appointmentService.DeleteAppointmentAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Appointment not found."
                });
            }

            return Ok(new
            {
                message = "Appointment deleted successfully."
            });
        }
    }
}