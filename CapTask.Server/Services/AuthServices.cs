using CapTask.Server.Data;
using CapTask.Server.DTOs;
using CapTask.Server.Models;
using Microsoft.AspNetCore.WebUtilities;
using MongoDB.Driver;
using System.Security.Cryptography;
using System.Text;

namespace CapTask.Server.Services
{
    public interface IAuthServices
    {
        Task<APIResponse> RegisterAsync(RegisterRequestDTO request, CancellationToken ct);
        Task<APIResponse<AuthResponseDTO>> LoginAsync(HttpResponse res, LoginRequestDTO request, CancellationToken ct);
        Task<APIResponse> ForgotPasswordAsync(string email, CancellationToken ct = default);
        Task<APIResponse> ResetPasswordAsync(ResetPasswordRequestDTO request, CancellationToken ct = default);
    }

    public class AuthServices(IMongoDatabase db, IUserServices _userServices, ITokenServices _tokenService, IEmailService _emailService, IConfiguration config) : IAuthServices
    {
        private readonly IMongoCollection<User> userCollection = db.GetCollection<User>("Users");
        private readonly IUserServices userServices = _userServices;
        private readonly ITokenServices tokenServices = _tokenService;

        public async Task<APIResponse> RegisterAsync(RegisterRequestDTO request, CancellationToken ct = default)
        {
            var existingUser = await userServices.GetUserByEmailAsync(request.Email, ct);

            if (existingUser is not null)
                return APIResponse.Fail("Account already exists.", 409);

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
            };

            await userServices.CreateUserAsync(user, ct);

            return APIResponse.Ok("Account registered successfully.", 201);
        }

        public async Task<APIResponse<AuthResponseDTO>> LoginAsync(HttpResponse res, LoginRequestDTO request, CancellationToken ct = default)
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

            var update = Builders<User>.Update
                .Set(u => u.RefreshToken, refreshToken)
                .Set(u => u.RefreshTokenExpiryTime, refreshTokenExpiry);

            await userServices.UpdateUserAsync(existingUser.Id, update, ct);

            return APIResponse<AuthResponseDTO>.Ok(
                new AuthResponseDTO
                {
                    AccessToken = accessToken,
                    UserId = existingUser.Id,
                },
                    "Login successful"
                );
        }

        public async Task<APIResponse> ForgotPasswordAsync(string email, CancellationToken ct = default)
        {
            const string genericMessage = "We've sent the reset link to your email. Please check your inbox to continue";

            var user = await userServices.GetUserByEmailAsync(email, ct);

            if (user is null)
                return APIResponse.Ok(genericMessage);

            var rawResetToken = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
            var hashedResetToken = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(rawResetToken)));
            var resetTokenExpiryAt = DateTime.UtcNow.AddMinutes(10);

            var update = Builders<User>.Update
                .Set(u => u.PasswordRestToken, hashedResetToken)
                .Set(u => u.PasswordRestTokenExpiryAt, resetTokenExpiryAt);


            await userServices.UpdateUserAsync(user.Id, update, ct);

            var clientURL = config["ClientBaseURL"];
            var resetLink = $"{clientURL}/reset-password?userId={user.Id}&token={rawResetToken}";

            var htmlBody = $"""
            <p>You requested a password reset.</p>
            <p><a href="{resetLink}">Click here to reset your password</a></p>
            <p>This link expires in 10 minutes.</p>
            """;
            var plainTextBody = $"Reset your password using this link (expires in 10 minutes): {resetLink}";

            var emailResult = await _emailService.SendEmailAsync(user.Email, "Reset your password", htmlBody, plainTextBody, ct);

            return APIResponse.Ok(genericMessage, emailResult.StatusCode);
        }

        public async Task<APIResponse> ResetPasswordAsync(ResetPasswordRequestDTO request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.Token))
                return APIResponse.Fail("Password or token is missing");

            var hashedToken = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(request.Token)));

            var user = await userCollection.Find(u => u.PasswordRestToken == hashedToken).FirstOrDefaultAsync(ct);

            var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var result = await userServices.ResetPasswordAsync(hashedToken, newPasswordHash, ct);

            if (result.MatchedCount == 0)
                return APIResponse.Fail("Invalid or expired password reset token.");

            return APIResponse.Ok("Password has been reset succeessfully.");
        }
    }
}