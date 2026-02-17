using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Security_project.Data;
using Security_project.Entities;
using Security_project.Helpers;
using Security_project.Model.Entities;
using Security_project.Models.Dtos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Security_project.Service
{
    public class AuthService : IAuthService
    {
        public AuthService(UserManager<Appuser> user , AppDbContext context
            , SignInManager<Appuser> signInManager , IOptions<JWTsetting> JWTsetting)
        {
            _context = context;
            _JWTsetting = JWTsetting.Value;
            _signInManager = signInManager;
            _user = user;
        }
        private readonly UserManager<Appuser> _user;
        private readonly AppDbContext   _context;
        private readonly SignInManager<Appuser> _signInManager;
        private readonly JWTsetting _JWTsetting;

        public Task<IdentityResult> RegisterAsync(RegisterModel model)
        {
            var user = new Appuser
            {
                UserName = model.email,
                Email = model.email,
            };
            var result =  _user.CreateAsync(user, model.password);
            if (!result.IsCompletedSuccessfully)
            {
                return Task.FromResult(IdentityResult.Failed(new IdentityError
                {
                    Code = "UserCreationFailed",
                    Description = "User creation failed due to invalid data."
                }));
            }
            else
            {
                return result;
            }
        }
        public async Task<IdentityResult> AddRoleAsync(AddRoleModel model)
        {
           var user = await _user.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "UserNotFound",
                    Description = "User not found."
                });
            }
            var result = await _user.AddToRoleAsync(user, model.role);
            return result;
        }
        public async Task<object> LoginAsync(AuthModel model)
        {
            var user = _user.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return null;
            }
            var result = _signInManager.CheckPasswordSignInAsync(user.Result, model.Role, false);
            if (!result.IsCompletedSuccessfully)
            {
                return null;
            }
            var token = await GenerateTokensAsync(Task.FromResult(user.Result));
            return token;
        }

        public async Task<object> RefreshTokenAsync(string token, string refreshToken)
        {
            var principal = GetPrincipalFromExpiredToken(token);
            if (principal == null)
            {
                return null;
            }
            var userId =  principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return null;
            }
            var user = await _user.FindByIdAsync(userId);
            if (user == null)
            {
                return null;
            }
            var savedrefreshtoke = await _context.RefreshTokens.FindAsync(refreshToken);
            if (savedrefreshtoke == null || savedrefreshtoke.userId != userId ||
                savedrefreshtoke.isrevoked || savedrefreshtoke.isused || savedrefreshtoke
                .Expirydate < DateTime.UtcNow)
                return null;
            savedrefreshtoke.isused = true;
            _context.Update(savedrefreshtoke);
            await _context.SaveChangesAsync();

            return await GenerateTokensAsync(Task.FromResult(user));
        }
        public async Task<bool> RevokeTokenAsync(string token)
        {
            var principal = GetPrincipalFromExpiredToken(token);
            if (principal == null)
                return false;

            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _user.FindByIdAsync(userId);
            if (user == null)
                return false;

            var refreshTokens = user.refreshTokens;
            foreach (var rt in refreshTokens)
            {
                rt.isrevoked = true;
            }
            await _user.UpdateAsync(user);
            return true;
        }
        private async Task<object> GenerateTokensAsync(Task<Appuser?> userTask)
        {
            var user = await userTask;
            if (user == null)
                return null;

            var claims = new[]
            {
                new Claim(Microsoft.IdentityModel.JsonWebTokens
                .JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(System.IdentityModel.Tokens.Jwt
                .JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            };
            var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey
                (System.Text.Encoding.UTF8.GetBytes(_JWTsetting.Key));
            var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials
                (key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _JWTsetting.Issuer,
                audience: _JWTsetting.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_JWTsetting.ExpireInMinute),
                signingCredentials: creds
                );
            var refreshtoken = GenerateTokensAsync();
            user.refreshTokens.Add(new RefreshToken
            {
                Token = refreshtoken.ToString(),
                userId = user.Id,
                Expirydate = DateTime.UtcNow.AddDays(7),
                isrevoked = false,
                isused = false
            });

            await _user.UpdateAsync(user);

            return new
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = refreshtoken,
                Expiry = token.ValidTo
            };
        }
        private object GenerateTokensAsync()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var tokenvalidationparameters 
                = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidIssuer = _JWTsetting.Issuer,
                ValidAudience = _JWTsetting.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey
                (System.Text.Encoding.UTF8.GetBytes(_JWTsetting.Key)),
                ValidateLifetime = false
            };

            var tokenhandler = new JwtSecurityTokenHandler();
            var principal = tokenhandler.ValidateToken(token, tokenvalidationparameters, out var securitytoken);
            if (securitytoken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(
                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }
            else
            {
                return principal;
            }
        }
    }
}
