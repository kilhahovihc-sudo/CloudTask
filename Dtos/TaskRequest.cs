using System.ComponentModel.DataAnnotations;

namespace CloudTask.Dtos;

public class TaskRequest
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    [Range(1, 3)]
    public int Priority { get; set; } = 1;
}