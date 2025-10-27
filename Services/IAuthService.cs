using _4EC_Seguridad.Models.Dtos;
using _4EC_Seguridad.Models.Responses;

namespace _4EC_Seguridad.Services
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<bool> VerifyCredentials(LoginDto dto);
        Task<(bool ok, string? token)> LoginAsync(LoginDto dto);
    }
}
