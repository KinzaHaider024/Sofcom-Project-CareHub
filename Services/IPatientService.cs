using CareHub.Models;

namespace CareHub.Services
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllPatientsAsync();

        Task<Patient?> GetPatientByIdAsync(int id);

        Task<int> AddPatientAsync(Patient patient);

        Task<bool> UpdatePatientAsync(int id, Patient patient);

        Task<bool> DeletePatientAsync(int id);
    }
}