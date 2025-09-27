using System.ComponentModel.DataAnnotations;

namespace ProductivityFlow.Core.Entities;

public class TaskItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    public TaskCategory Category { get; set; } = TaskCategory.Personal;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? DueDate { get; set; }

    public string UserId { get; set; } = "user1"; //Simple for Stage 1

}

public enum TaskStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2
}

public enum TaskCategory
{
    Personal = 0,
    Work = 1,
    Shopping = 2,
    Health= 3
}