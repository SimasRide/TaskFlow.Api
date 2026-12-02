//Esta file pertence a Models, TaskItem.cs define as propriedas de uma tarefa
using TaskFlow.Api.Enums;
namespace TaskFlow.Api.Models;

public class TaskItem //classe que representa cada tarefa
{
    public int Id {get; set;} 

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; } = TaskPriority.Low;

    public bool IsCompleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

       public DateTime? DueDate {get; set;}
public void UpdateDescription(string newDescription)
{
    /*Uma regra de negócio através de encapsulamento: 
    A própria classe controla como a minha descrição pode ser alterada.*/
if (string.IsNullOrWhiteSpace(newDescription))
{
    throw new ArgumentException("Description cannot be empty.");
    }
Description = newDescription;
    }
}
