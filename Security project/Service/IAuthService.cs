using Microsoft.AspNetCore.Identity;
using Security_project.Models.Dtos;

namespace Security_project.Service
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegisterModel model);
        Task<IdentityResult> AddRoleAsync(AddRoleModel model);
        Task<object> LoginAsync(AuthModel model);
        Task<object> RefreshTokenAsync(string token, string refreshToken);
        Task<bool> RevokeTokenAsync(string token);

    }
}
