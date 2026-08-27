using CareHub.Models;
using CareHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // GET: api/Doctors
        // Any logged-in user can access
        [HttpGet]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();

            return Ok(doctors);
        }

        // GET: api/Doctors/5
        // Any logged-in user can access
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctorById(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);

            if (doctor == null)
            {
                return NotFound(new
                {
                    message = "Doctor not found."
                });
            }

            return Ok(doctor);
        }

        // POST: api/Doctors
        [HttpPost]
        public async Task<IActionResult> AddDoctor(Doctor doctor)
        {
            int id = await _doctorService.AddDoctorAsync(doctor);

            doctor.Id = id;

            return CreatedAtAction(
                nameof(GetDoctorById),
                new { id = doctor.Id },
                doctor);
        }

        // PUT: api/Doctors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctor(
            int id,
            Doctor doctor)
        {
            bool updated =
                await _doctorService.UpdateDoctorAsync(id, doctor);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Doctor not found."
                });
            }

            return Ok(new
            {
                message = "Doctor updated successfully."
            });
        }

        // DELETE: api/Doctors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            bool deleted =
                await _doctorService.DeleteDoctorAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Doctor not found."
                });
            }

            return Ok(new
            {
                message = "Doctor deleted successfully."
            });
        }

        // GET: api/Doctors/admin-only
        // ONLY Admin can access this endpoint
        [HttpGet("admin-only")]
        [Authorize(Roles = "admin")]
        public IActionResult AdminOnly()
        {
            return Ok(new
            {
                message = "Welcome Admin! You have access to this endpoint."
            });
        }
    }
}