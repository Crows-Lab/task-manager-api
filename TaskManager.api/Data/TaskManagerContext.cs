using Microsoft.EntityFrameworkCore;
using TaskManager.api.Models;

namespace TaskManager.api.Data
{
    public class TaskManagerContext(DbContextOptions<TaskManagerContext> options) : 
    DbContext(options)
    {
        public DbSet<TaskManagement> Tasks => Set<TaskManagement>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Priority> Priority => Set<Priority>();
        public DbSet<CompletionStatus> CompletionStatus => Set<CompletionStatus>();
    }
}