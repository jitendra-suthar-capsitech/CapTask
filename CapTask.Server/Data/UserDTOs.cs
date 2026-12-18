using CapTask.Server.DTOs;
using System.ComponentModel.DataAnnotations;

namespace CapTask.Server.Data;

public class UserDTO
{
    public string Id { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsActive { get; set; } = true;
    public DateTime? CreatedAt { get; set; }
}

public class RegisterRequestDTO
{
    [Required]
    public string FullName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}

public class LoginRequestDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}

public class ForgotPasswordRequestDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}

public class ResetPasswordRequestDTO
{
    [Required]
    public string Token { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}

public class AuthResponseDTO
{
    public string AccessToken { get; set; } = null!;
    public string UserId { get; set; } = null!;
}

public class APIResponse
{
    public string Message { get; set; } = null!;

    public bool IsSuccess { get; set; }

    public int StatusCode { get; set; }

    public static APIResponse Ok(string message = "Success", int statusCode = 200) => new()
    {
        IsSuccess = true,
        Message = message,
        StatusCode = statusCode
    };
    public static APIResponse Fail(string message, int statusCode = 400) => new()
    {
        IsSuccess = false,
        Message = message,
        StatusCode = statusCode
    };
}

public class APIResponse<T> : APIResponse
{
    public T? Data { get; set; }

    public static APIResponse<T> Ok(T? data, string message = "Success", int statusCode = 200) => new()
    {
        IsSuccess = true,
        Data = data,
        Message = message,
        StatusCode = statusCode
    };

    public static APIResponse<T> Fail(string message, int statusCode = 400) => new()
    {
        IsSuccess = false,
        Message = message,
        StatusCode = statusCode
    };
}

