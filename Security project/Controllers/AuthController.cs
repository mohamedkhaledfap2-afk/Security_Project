using Microsoft.AspNetCore.Mvc;
using Security_project.Models.Dtos;
using Security_project.Service;
using System.Threading.Tasks;

namespace MySecureAuthProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            var result = await _authService.RegisterAsync(model);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthModel model)
        {
            var token = await _authService.LoginAsync(model);
            if (token == null)
            {
                return Unauthorized("Invalid credentials.");
            }
            return Ok(token);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] TokenRequest model)
        {
            var token = await _authService.RefreshTokenAsync(model.Token, model.RefreshToken);
            if (token == null)
            {
                return Unauthorized("Invalid token.");
            }
            return Ok(token);
        }

        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke([FromBody] Revoketoken model)
        {
            var result = await _authService.RevokeTokenAsync(model.Token);
            if (!result)
            {
                return BadRequest("Failed to revoke token.");
            }
            return Ok("Token revoked.");
        }

        [HttpPost("add-role")]
        public async Task<IActionResult> AddRole([FromBody] AddRoleModel model)
        {
            var result = await _authService.AddRoleAsync(model);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("Role added successfully.");
        }
    }
}