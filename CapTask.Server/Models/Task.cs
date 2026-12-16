using CapTask.Server.DTOs;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CapTask.Server.Models
{
    public class ProjectTask
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonRepresentation(BsonType.ObjectId)]
        public string ProjectId { get; set; } = null!;

        [Required]
        [MinLength(6, ErrorMessage = "Title must be at least 6 characters long.")]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string CreatedBy { get; set; } = null!;

        [BsonRepresentation(BsonType.String)]
        public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;

        [BsonRepresentation(BsonType.String)]
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public List<TaskAssignment> Assignments { get; set; } = [];

        public DateTimeOffset? DueDate { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTimeOffset UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class TaskAssignment
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string AssignedBy { get; set; } = null!;

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = null!;

        [BsonRepresentation(BsonType.String)]
        public TaskRole Role { get; set; } = TaskRole.Assignee;

        public DateTimeOffset AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
