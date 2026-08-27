using CareHub.Models;

namespace CareHub.Services
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllDoctorsAsync();

        Task<Doctor?> GetDoctorByIdAsync(int id);

        Task<int> AddDoctorAsync(Doctor doctor);

        Task<bool> UpdateDoctorAsync(int id, Doctor doctor);

        Task<bool> DeleteDoctorAsync(int id);
    }
}