namespace TaskManager.api.Models
{
    public class TaskManagement
    {
        public int Id {get; set;}
        public User? User {get; set;}
        public int UserId {get; set;}
        public required string Description {get; set;}
        public Category? Category {get; set;}
        public int CategoryId {get; set;}
        public Priority? Priority {get; set;}
        public int PriorityId {get; set;}
        public DateOnly DueDate {get; set;}
        public CompletionStatus? CompletionStatus {get; set;}
        public int CompletionStatusId {get; set;}


    }
}