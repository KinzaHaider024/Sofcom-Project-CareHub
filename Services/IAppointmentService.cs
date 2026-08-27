using CareHub.Models;

namespace CareHub.Services
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAllAppointmentsAsync();

        Task<Appointment?> GetAppointmentByIdAsync(int id);

        Task<int> AddAppointmentAsync(Appointment appointment);

        Task<bool> UpdateAppointmentAsync(int id, Appointment appointment);

        Task<bool> DeleteAppointmentAsync(int id);
    }
}