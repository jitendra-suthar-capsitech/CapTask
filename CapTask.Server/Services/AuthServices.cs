using CapTask.Server.Data;
using CapTask.Server.DTOs;
using CapTask.Server.Models;
using System.Security.Cryptography;
using System.Text;

namespace CapTask.Server.Services
{
    public interface IAuthServices
    {
        Task<APIResponse> RegisterAsync(RegisterRequestDTO request, CancellationToken ct);
        Task<APIResponse<AuthResponseDTO>> LoginAsync(HttpResponse res, LoginRequestDTO request, CancellationToken ct);
        Task<APIResponse> ForgotPasswordAsync(string email);
    }

    public class AuthServices(UserServices _userServices, TokenServices _tokenService) : IAuthServices
    {
        private readonly UserServices userServices = _userServices;
        private readonly TokenServices tokenServices = _tokenService;

        public async Task<APIResponse> RegisterAsync(RegisterRequestDTO request, CancellationToken ct)
        {
            var response = new APIResponse();
            var existingUser = await userServices.GetUserByEmailAsync(request.Email, ct);

            if (existingUser is not null)
            {
                response.StatusCode = 409;
                response.IsSuccess = false;
                response.Message = "Account already exists.";

                return response;
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
            };

            await userServices.CreateUserAsync(user, ct);

            response.IsSuccess = true;
            response.StatusCode = 201;
            response.Message = "Account registered successfully.";

            return response;
        }

        public async Task<APIResponse<AuthResponseDTO>> LoginAsync(HttpResponse res, LoginRequestDTO request, CancellationToken ct)
        {
            var existingUser = await userServices.GetUserByEmailAsync(request.Email, ct);

            if (existingUser is null)
                return APIResponse<AuthResponseDTO>.Fail("Invalid credentials", 401);


            var validPass = BCrypt.Net.BCrypt.Verify(request.Password, existingUser.PasswordHash);

            if (!validPass)
                return APIResponse<AuthResponseDTO>.Fail("Invalid credentials", 401);

            if (!existingUser!.IsActive)
                return APIResponse<AuthResponseDTO>.Fail("Account is inactive.", 403);

            var (accessToken, rawRefreshToken, refreshTokenExpiry) = tokenServices.GenerateTokens(existingUser!.Id);

            res.Cookies.Append("refreshToken", rawRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = refreshTokenExpiry,
                Path = "/api/auth"
            });

            var hashedToken = SHA256.HashData(Encoding.UTF8.GetBytes(rawRefreshToken));
            var refreshToken = Convert.ToBase64String(hashedToken);

            await userServices.UpdateRefreshTokenAsync(existingUser.Id, refreshToken, refreshTokenExpiry, ct);

            return APIResponse<AuthResponseDTO>.Ok(
                new AuthResponseDTO
                {
                    AccessToken = accessToken,
                    UserId = existingUser.Id,
                },
                    "Login successful"
                );
        }

        public async Task<APIResponse> ForgotPasswordAsync(string email)
        {

            return APIResponse.Ok();
        }
    }
}