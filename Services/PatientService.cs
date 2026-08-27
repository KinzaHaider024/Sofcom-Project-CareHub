using CareHub.Data;
using CareHub.Models;
using Microsoft.Data.SqlClient;

namespace CareHub.Services
{
    public class PatientService : IPatientService
    {
        private readonly DatabaseHelper _databaseHelper;

        public PatientService(DatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            var patients = new List<Patient>();

            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, FullName, Age, Gender, Diagnosis
                FROM Patients";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new Patient
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Age = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    Gender = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Diagnosis = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }

            return patients;
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, FullName, Age, Gender, Diagnosis
                FROM Patients
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Patient
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Age = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    Gender = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Diagnosis = reader.IsDBNull(4) ? null : reader.GetString(4)
                };
            }

            return null;
        }

        public async Task<int> AddPatientAsync(Patient patient)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                INSERT INTO Patients
                (FullName, Age, Gender, Diagnosis)
                OUTPUT INSERTED.Id
                VALUES
                (@FullName, @Age, @Gender, @Diagnosis)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FullName", patient.FullName);

            command.Parameters.AddWithValue("@Age",
                (object?)patient.Age ?? DBNull.Value);

            command.Parameters.AddWithValue("@Gender",
                (object?)patient.Gender ?? DBNull.Value);

            command.Parameters.AddWithValue("@Diagnosis",
                (object?)patient.Diagnosis ?? DBNull.Value);

            await connection.OpenAsync();

            int newId = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            return newId;
        }

        public async Task<bool> UpdatePatientAsync(int id, Patient patient)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                UPDATE Patients
                SET
                    FullName = @FullName,
                    Age = @Age,
                    Gender = @Gender,
                    Diagnosis = @Diagnosis
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            command.Parameters.AddWithValue("@FullName", patient.FullName);

            command.Parameters.AddWithValue("@Age",
                (object?)patient.Age ?? DBNull.Value);

            command.Parameters.AddWithValue("@Gender",
                (object?)patient.Gender ?? DBNull.Value);

            command.Parameters.AddWithValue("@Diagnosis",
                (object?)patient.Diagnosis ?? DBNull.Value);

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                DELETE FROM Patients
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}