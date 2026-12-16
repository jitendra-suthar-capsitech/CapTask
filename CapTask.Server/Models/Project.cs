using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CapTask.Server.Models
{
    public class Project
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        public List<ProjectMember> Members { get; set; } = [];

        public DateTimeOffset CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTimeOffset? UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ProjectMember
    {
        [Required]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AddedId { get; set; } = null!;

        [Required]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = null!;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
