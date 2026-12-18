using CapTask.Server.DTOs;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace CapTask.Server.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [Required]
        [MinLength(6, ErrorMessage = "Must be at least 6 characters long."), MaxLength(100, ErrorMessage = "Cannot exceed 100 characters")]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6, ErrorMessage = "Must be at least 6 characters long.")]
        public string PasswordHash { get; set; } = null!;

        [BsonRepresentation(BsonType.String)]
        public UserRole Role { get; set; } = UserRole.User;

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }

        public string? PasswordRestToken { get; set; } = string.Empty;

        public DateTime? PasswordRestTokenExpiryAt { get; set; }

        public bool IsActive { get; set; } = true;

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? CreatedAt { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? LastLoginAt { get; set; }
    }


}
