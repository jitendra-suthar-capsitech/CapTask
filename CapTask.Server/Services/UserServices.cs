using CapTask.Server.Data;
using CapTask.Server.Models;
using MongoDB.Driver;
using System.Security.Cryptography;
using System.Text;

namespace CapTask.Server.Services
{
    public interface IUserServices
    {
        Task<User> GetUserByEmailAsync(string email, CancellationToken ct = default);
        Task CreateUserAsync(User user, CancellationToken ct = default);
        Task UpdateUserAsync(string userId, UpdateDefinition<User> update, CancellationToken ct = default);
        Task<APIResponse> ClearRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
        Task<UpdateResult> ResetPasswordAsync(string hashedToken, string newPasswordHash, CancellationToken ct = default);
    }

    public class UserServices(IMongoDatabase db) : IUserServices
    {
        private readonly IMongoCollection<User> userCollection = db.GetCollection<User>("Users");

        public async Task<User> GetUserByEmailAsync(string email, CancellationToken ct)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Email, email);
            return await userCollection.Find(filter).FirstOrDefaultAsync(ct);
        }

        public async Task CreateUserAsync(User user, CancellationToken ct) =>
            await userCollection.InsertOneAsync(user, null, ct);

        public async Task UpdateUserAsync(string userId, UpdateDefinition<User> update, CancellationToken ct = default) =>
             await userCollection.UpdateOneAsync(u => u.Id == userId, update, null, ct);

        public async Task<APIResponse> ClearRefreshTokenAsync(string refreshToken, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return APIResponse.Ok("Logged out successfully.");

            var update = Builders<User>.Update
                .Set(u => u.RefreshToken, null)
                .Set(u => u.RefreshTokenExpiryTime, null);

            var hashedToken = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

            await userCollection.UpdateOneAsync(u => u.RefreshToken == refreshToken, update, null, ct);

            return APIResponse.Ok("Logged out successfully.");
        }

        public async Task<UpdateResult> ResetPasswordAsync(string hashedToken, string newPasswordHash, CancellationToken ct = default)
        {
            var filter = Builders<User>.Filter.And(
                Builders<User>.Filter.Eq(u => u.PasswordRestToken, hashedToken),
                Builders<User>.Filter.Gt(u => u.PasswordRestTokenExpiryAt, DateTime.UtcNow),
                Builders<User>.Filter.Eq(u => u.IsActive, true)
            );

            var update = Builders<User>.Update
                 .Set(u => u.PasswordHash, newPasswordHash)
                 .Set(u => u.PasswordRestToken, null)
                 .Set(u => u.PasswordRestTokenExpiryAt, null);

            return await userCollection.UpdateOneAsync(filter, update, null, ct);
        }
    }
}