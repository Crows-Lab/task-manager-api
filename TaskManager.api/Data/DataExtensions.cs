using Microsoft.EntityFrameworkCore;
using TaskManager.api.Models;

namespace TaskManager.api.Data
{
    public static class DataExtensions
    {
        public static void MigrateDb(this WebApplication app)
        {
            var scope = app.Services.CreateScope();

            var DbContext = scope.ServiceProvider.GetRequiredService<TaskManagerContext>();

            DbContext.Database.Migrate();
        }

        public static void AddTaskManagerDB(this WebApplicationBuilder builder)
        {
            var connString = builder.Configuration.GetConnectionString("TaskManager");

            builder.Services.AddSqlite<TaskManagerContext>(connString, optionsAction: options => options.UseSeeding((context, _) =>
            {
                // Users (Temp)
                if (!context.Set<User>().Any())
                {
                    context.Set<User>().AddRange(
                        new User { Name = "Adam" },
                        new User { Name = "Jane" },
                        new User { Name = "Mary" },
                        new User { Name = "John" }
                    );
                }
                // Category
                if (!context.Set<Category>().Any())
                {
                    context.Set<Category>().AddRange(
                        new Category { Name = "Food" },
                        new Category { Name = "Maintenance" },
                        new Category { Name = "Finance" },
                        new Category { Name = "Management" }
                    );
                }
                // Priority
                if (!context.Set<Priority>().Any())
                {
                    context.Set<Priority>().AddRange(
                        new Priority { Status = "Low" },
                        new Priority { Status = "Medium" },
                        new Priority { Status = "High" },
                        new Priority { Status = "Urgent" }
                    );
                }
                // Completion Status
                if (!context.Set<CompletionStatus>().Any())
                {
                    context.Set<CompletionStatus>().AddRange(
                        new CompletionStatus { Status = "Complete" },
                        new CompletionStatus { Status = "Pending" }
                    );
                }
                context.SaveChanges();

            }));
        }
    }
}