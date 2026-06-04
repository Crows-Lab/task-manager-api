using Microsoft.EntityFrameworkCore;
using TaskManager.api.Data;
using TaskManager.api.Dtos.Task;
using TaskManager.api.Models;

namespace TaskManager.api.Endpoints
{
    public static class TaskManagerEndPoints
    {
        const string GetTaskEndpointName = "GetTask";

        public static void MapTaskManagerEndPoints(this WebApplication app)
        {
            var group = app.MapGroup("/tasks");

            // GET /tasks
            group.MapGet("/", async (TaskManagerContext dbContext) 
            => await dbContext.Tasks
                                    .Select(task => new TaskDto(
                                        task.Id,
                                        task.User!.Name,
                                        task.Description,
                                        task.Category!.Name,
                                        task.Priority!.Status,
                                        task.DueDate,
                                        task.CompletionStatus!.Status
                                    ))
                                    .AsNoTracking()
                                    .ToListAsync());


            // GET /tasks/1
            group.MapGet("/{id}", async (int id, TaskManagerContext dbContext) =>
            {
                var task = await dbContext.Tasks.FindAsync(id);

                return task is null ? Results.NotFound() : Results.Ok(
                    new TaskDetailsDto(
                    task.Id,
                    task.UserId,
                    task.Description,
                    task.CategoryId,
                    task.PriorityId,
                    task.DueDate,
                    task.CompletionStatusId
                ));

            }).WithName(GetTaskEndpointName);

            // POST /tasks
            group.MapPost("/", async (CreateTaskDto newTask, TaskManagerContext dbContext) =>
            {
                TaskManagement task = new()
                {
                    UserId = newTask.UserId,
                    Description = newTask.Description,
                    CategoryId = newTask.CategoryId,
                    PriorityId = newTask.PriorityId,
                    DueDate = newTask.DueDate,
                    CompletionStatusId = newTask.CompletionStatusId
                };
                
                var userExists = await dbContext.Users.AnyAsync(user => user.Id == newTask.UserId);

                if(!userExists)
                {
                    return Results.BadRequest("User does not exist.");
                }
                
                dbContext.Tasks.Add(task);
                await dbContext.SaveChangesAsync();

                TaskDetailsDto taskDto = new(
                    task.Id,
                    task.UserId,
                    task.Description,
                    task.CategoryId,
                    task.PriorityId,
                    task.DueDate,
                    task.CompletionStatusId
                );
                
                return Results.CreatedAtRoute(GetTaskEndpointName, new { id = taskDto.Id }, taskDto);

            });

            // PUT /tasks/1
            group.MapPut("/{id}", async (int id, UpdateTaskDto updatedTask, TaskManagerContext dbContext) =>
            {
                var existingTask = await dbContext.Tasks.FindAsync(id);

                if (existingTask == null)
                {
                    return Results.NotFound();
                }

                existingTask.UserId = updatedTask.UserId;
                existingTask.Description = updatedTask.Description;
                existingTask.CategoryId = updatedTask.CategoryId;
                existingTask.PriorityId = updatedTask.PriorityId;
                existingTask.DueDate = updatedTask.DueDate;
                existingTask.CompletionStatusId = updatedTask.CompletionStatusId;

                await dbContext.SaveChangesAsync();

                return Results.NoContent();

            });

            // DELETE /tasks/1
            group.MapDelete("/{id}", async (int id, TaskManagerContext dbContext) =>
            {
                var task = await dbContext.Tasks.FindAsync(id);

                if(task == null)
                {
                    return Results.NotFound();
                }
                
                dbContext.Tasks.Remove(task);
                await dbContext.SaveChangesAsync();

                return Results.NoContent();

            });
        }
    }
}