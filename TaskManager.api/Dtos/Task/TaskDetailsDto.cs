namespace TaskManager.api.Dtos.Task
{
    public record TaskDetailsDto(
        int Id,
        int UserId,
        string Description,
        int CategoryId,
        int PriorityId,
        DateOnly DueDate,
        int CompletionStatusId
    );
}