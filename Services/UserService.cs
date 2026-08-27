using CareHub.Data;
using CareHub.Models;
using Microsoft.Data.SqlClient;

namespace CareHub.Services
{
    public class UserService : IUserService
    {
        private readonly DatabaseHelper _databaseHelper;

        public UserService(DatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();

            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, Username, PasswordHash, Role
                FROM Users";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = reader.GetString(3)
                });
            }

            return users;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, Username, PasswordHash, Role
                FROM Users
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = reader.GetString(3)
                };
            }

            return null;
        }

        public async Task<int> AddUserAsync(User user)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                INSERT INTO Users
                (Username, PasswordHash, Role)
                OUTPUT INSERTED.Id
                VALUES
                (@Username, @PasswordHash, @Role)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Username",
                user.Username);

            command.Parameters.AddWithValue(
                "@PasswordHash",
                user.PasswordHash);

            command.Parameters.AddWithValue(
                "@Role",
                user.Role);

            await connection.OpenAsync();

            int newId = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            return newId;
        }

        public async Task<bool> UpdateUserAsync(int id, User user)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                UPDATE Users
                SET
                    Username = @Username,
                    PasswordHash = @PasswordHash,
                    Role = @Role
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            command.Parameters.AddWithValue(
                "@Username",
                user.Username);

            command.Parameters.AddWithValue(
                "@PasswordHash",
                user.PasswordHash);

            command.Parameters.AddWithValue(
                "@Role",
                user.Role);

            await connection.OpenAsync();

            int rowsAffected =
                await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            using SqlConnection connection = _databaseHelper.GetConnection();

            string query = @"
                DELETE FROM Users
                WHERE Id = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            int rowsAffected =
                await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}