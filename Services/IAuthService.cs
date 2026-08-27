using CareHub.Models;

namespace CareHub.Services
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginRequest request);
    }
}