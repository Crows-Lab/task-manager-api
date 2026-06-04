using System.ComponentModel.DataAnnotations;

namespace TaskManager.api.Dtos.Task
{
    public record CreateTaskDto(
        [Required] int UserId,
        [Required][StringLength(100)] string Description,
        [Required][Range(1, 10)] int CategoryId,
        [Required][Range(1, 10)] int PriorityId,
        DateOnly DueDate,
        [Required] int CompletionStatusId
    );
}