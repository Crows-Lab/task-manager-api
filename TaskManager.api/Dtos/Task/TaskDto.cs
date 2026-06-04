namespace TaskManager.api.Dtos.Task
{
    public record TaskDto(
        int Id,
        string User,
        string Description,
        string Category,
        string Priority,
        DateOnly DueDate,
        string CompletionStatus
    );
}