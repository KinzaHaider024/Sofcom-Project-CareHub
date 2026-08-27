using CareHub.Models;
using CareHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET: api/Patients
        // Any logged-in user can access
        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _patientService.GetAllPatientsAsync();

            return Ok(patients);
        }

        // GET: api/Patients/5
        // Any logged-in user can access
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
            {
                return NotFound(new
                {
                    message = "Patient not found."
                });
            }

            return Ok(patient);
        }

        // POST: api/Patients
        // ONLY Admin can create
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> AddPatient(Patient patient)
        {
            int id = await _patientService.AddPatientAsync(patient);

            patient.Id = id;

            return CreatedAtAction(
                nameof(GetPatientById),
                new { id = patient.Id },
                patient);
        }

        // PUT: api/Patients/5
        // ONLY Admin can update
        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(
            int id,
            Patient patient)
        {
            bool updated =
                await _patientService.UpdatePatientAsync(id, patient);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Patient not found."
                });
            }

            return Ok(new
            {
                message = "Patient updated successfully."
            });
        }

        // DELETE: api/Patients/5
        // ONLY Admin can delete
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            bool deleted =
                await _patientService.DeletePatientAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Patient not found."
                });
            }

            return Ok(new
            {
                message = "Patient deleted successfully."
            });
        }
    }
}