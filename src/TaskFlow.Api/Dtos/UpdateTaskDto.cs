using System.ComponentModel.DataAnnotations;
using TaskFlow.Api.Enums;
namespace TaskFlow.Api.Dtos;

public class UpdateTaskDto
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
   
    public TaskPriority Priority { get; set; } = TaskPriority.Low;
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
}