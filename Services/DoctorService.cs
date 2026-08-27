using CareHub.Data;
using CareHub.Models;
using Microsoft.Data.SqlClient;

namespace CareHub.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly DatabaseHelper _databaseHelper;

        public DoctorService(DatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        public async Task<List<Doctor>> GetAllDoctorsAsync()
        {
            var doctors = new List<Doctor>();

            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, UserId, FullName, Specialization, Phone
                FROM Doctors";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                doctors.Add(new Doctor
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                    FullName = reader.GetString(2),
                    Specialization = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }

            return doctors;
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, UserId, FullName, Specialization, Phone
                FROM Doctors
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Doctor
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                    FullName = reader.GetString(2),
                    Specialization = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4)
                };
            }

            return null;
        }

        public async Task<int> AddDoctorAsync(Doctor doctor)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                INSERT INTO Doctors
                (UserId, FullName, Specialization, Phone)
                OUTPUT INSERTED.Id
                VALUES
                (@UserId, @FullName, @Specialization, @Phone)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserId",
                (object?)doctor.UserId ?? DBNull.Value);

            command.Parameters.AddWithValue("@FullName", doctor.FullName);

            command.Parameters.AddWithValue("@Specialization",
                (object?)doctor.Specialization ?? DBNull.Value);

            command.Parameters.AddWithValue("@Phone",
                (object?)doctor.Phone ?? DBNull.Value);

            await connection.OpenAsync();

            int newId = Convert.ToInt32(await command.ExecuteScalarAsync());

            return newId;
        }

        public async Task<bool> UpdateDoctorAsync(int id, Doctor doctor)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                UPDATE Doctors
                SET
                    UserId = @UserId,
                    FullName = @FullName,
                    Specialization = @Specialization,
                    Phone = @Phone
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            command.Parameters.AddWithValue("@UserId",
                (object?)doctor.UserId ?? DBNull.Value);

            command.Parameters.AddWithValue("@FullName", doctor.FullName);

            command.Parameters.AddWithValue("@Specialization",
                (object?)doctor.Specialization ?? DBNull.Value);

            command.Parameters.AddWithValue("@Phone",
                (object?)doctor.Phone ?? DBNull.Value);

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                DELETE FROM Doctors
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}