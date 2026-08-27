using CareHub.Data;
using CareHub.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CareHub.Services
{
    public class AuthService : IAuthService
    {
        private readonly DatabaseHelper _databaseHelper;
        private readonly IConfiguration _configuration;

        public AuthService(
            DatabaseHelper databaseHelper,
            IConfiguration configuration)
        {
            _databaseHelper = databaseHelper;
            _configuration = configuration;
        }

        public async Task<string?> LoginAsync(LoginRequest request)
        {
            using SqlConnection connection =
                _databaseHelper.GetConnection();

            string query = @"
                SELECT Id, Username, PasswordHash, Role
                FROM Users
                WHERE Username = @Username
                AND PasswordHash = @Password";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Username",
                request.Username);

            command.Parameters.AddWithValue(
                "@Password",
                request.Password);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            int userId = reader.GetInt32(0);
            string username = reader.GetString(1);
            string role = reader.GetString(3);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    userId.ToString()),

                new Claim(ClaimTypes.Name,
                    username),

                new Claim(ClaimTypes.Role,
                    role)
            };

            string? jwtKey =
                _configuration["Jwt:Key"];

            string? issuer =
                _configuration["Jwt:Issuer"];

            string? audience =
                _configuration["Jwt:Audience"];

            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new InvalidOperationException(
                    "JWT Key is not configured.");
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}