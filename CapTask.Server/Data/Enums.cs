using System.Text.Json.Serialization;

namespace CapTask.Server.DTOs
{

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UserRole
    {
        User,
        Admin
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskRole
    {
        Assignee,
        Reviewer,
        Observer
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskItemStatus
    {
        ToDo,
        InProgress,
        InReview,
        Done
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskPriority
    {
        Low,
        Medium,
        High,
        Urgent
    }
}
