using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CapTask.Server.Services
{
    public interface ITokenServices
    {
        (string AccessToken, string RefreshToken, DateTime RefreshTokenExpiry) GenerateTokens(string userId);

        //string GenerateAccessToken(string userId);
        //string GenereateRefreshToken();
    }

    public class TokenServices(IConfiguration config) : ITokenServices
    {
        public (string AccessToken, string RefreshToken, DateTime RefreshTokenExpiry) GenerateTokens(string userId)
        {
            var key = config["Jwt:Key"]!;
            var issuer = config["Jwt:Issuer"]!;
            var audience = config["Jwt:Audience"]!;
            var expiryMinutes = int.Parse(config["Jwt:ExpiryMinutes"]!);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );
            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            var randombytes = RandomNumberGenerator.GetBytes(64);
            var rawRefreshToken = Convert.ToBase64String(randombytes);

            var refreshTokenExpiry = DateTime.UtcNow.AddDays(int.Parse(config["Jwt:RefreshTokenExpiryDays"]!));

            return (accessToken, rawRefreshToken, refreshTokenExpiry);
        }

        //public string GenerateAccessToken(string userId)
        //{
        //    var key = config["Jwt:Key"]!;
        //    var issuer = config["Jwt:Issuer"]!;
        //    var audience = config["Jwt:Audience"]!;
        //    var expiryMinutes = int.Parse(config["Jwt:ExpiryMinutes"]!);

        //    var claims = new[]
        //    {
        //        new Claim(JwtRegisteredClaimNames.Sub, userId),
        //    };

        //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        //    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //    var token = new JwtSecurityToken(
        //        issuer: issuer,
        //        audience: audience,
        //        claims: claims,
        //        expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
        //        signingCredentials: credentials
        //    );

        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}

        //public string GenereateRefreshToken()
        //{
        //    var randombytes = RandomNumberGenerator.GetBytes(64);
        //    var rawToken = Convert.ToBase64String(randombytes);

        //    var hashedToken = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));

        //    return Convert.ToBase64String(hashedToken);
        //}
    }
}
