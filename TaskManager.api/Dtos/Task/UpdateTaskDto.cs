using System.ComponentModel.DataAnnotations;


namespace TaskManager.api.Dtos.Task
{
    public record UpdateTaskDto(
        [Required] int UserId,
        [Required][StringLength(100)] string Description,
        [Required] int CategoryId,
        [Required][Range(1, 10)] int PriorityId,
        DateOnly DueDate,
        int CompletionStatusId
    );
}