using CapTask.Server.Data;
using CapTask.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace CapTask.Server.Controllers
{
    [ApiController]
    [Route("API/[controller]")]
    public class AuthController(AuthServices authService, UserServices userServices, ILogger<AuthController> logger) : ControllerBase
    {

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request, CancellationToken ct)
        {
            try
            {
                var result = await authService.RegisterAsync(request, ct);
                if (!result.IsSuccess)
                {
                    return StatusCode(result.StatusCode, result);
                }

                return CreatedAtAction(nameof(Register), result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during registration.");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred during registration."
                );
            }

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequest, CancellationToken ct)
        {
            try
            {
                var result = await authService.LoginAsync(Response,loginRequest, ct);

                if (!result.IsSuccess)
                {
                    return StatusCode(result.StatusCode, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during Login.");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred during registration."
                );
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            try
            {
                Request.Cookies.TryGetValue("refreshToken", out var refreshToken);

                var result = await userServices.ClearRefreshTokenAsync(refreshToken!, ct);

                Response.Cookies.Delete("refreshToken", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Path = "/api/auth"
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during logout.");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred during registration."
                    );
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during forgot password.");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred during registration."
                    );
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(string password)
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during forgot password.");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred during registration."
                    );
            }

        }
    }
}
