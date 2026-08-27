using CareHub.Data;
using CareHub.Models;
using Microsoft.Data.SqlClient;

namespace CareHub.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly DatabaseHelper _databaseHelper;

        public AppointmentService(DatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        public async Task<List<Appointment>> GetAllAppointmentsAsync()
        {
            var appointments = new List<Appointment>();

            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, PatientId, DoctorId, AppointmentDate, Status
                FROM Appointments";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(new Appointment
                {
                    Id = reader.GetInt32(0),
                    PatientId = reader.GetInt32(1),
                    DoctorId = reader.GetInt32(2),
                    AppointmentDate = reader.GetDateTime(3),
                    Status = reader.IsDBNull(4)
                        ? "Scheduled"
                        : reader.GetString(4)
                });
            }

            return appointments;
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, PatientId, DoctorId, AppointmentDate, Status
                FROM Appointments
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Appointment
                {
                    Id = reader.GetInt32(0),
                    PatientId = reader.GetInt32(1),
                    DoctorId = reader.GetInt32(2),
                    AppointmentDate = reader.GetDateTime(3),
                    Status = reader.IsDBNull(4)
                        ? "Scheduled"
                        : reader.GetString(4)
                };
            }

            return null;
        }

        public async Task<int> AddAppointmentAsync(Appointment appointment)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                INSERT INTO Appointments
                (PatientId, DoctorId, AppointmentDate, Status)
                OUTPUT INSERTED.Id
                VALUES
                (@PatientId, @DoctorId, @AppointmentDate, @Status)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PatientId", appointment.PatientId);
            command.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
            command.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
            command.Parameters.AddWithValue("@Status", appointment.Status);

            await connection.OpenAsync();

            int newId = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            return newId;
        }

        public async Task<bool> UpdateAppointmentAsync(
            int id,
            Appointment appointment)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                UPDATE Appointments
                SET
                    PatientId = @PatientId,
                    DoctorId = @DoctorId,
                    AppointmentDate = @AppointmentDate,
                    Status = @Status
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@PatientId", appointment.PatientId);
            command.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
            command.Parameters.AddWithValue(
                "@AppointmentDate",
                appointment.AppointmentDate);
            command.Parameters.AddWithValue("@Status", appointment.Status);

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                DELETE FROM Appointments
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}