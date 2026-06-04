using Microsoft.EntityFrameworkCore;
using TaskManager.api.Data;
using TaskManager.api.Dtos.User;
using TaskManager.api.Models;

namespace TaskManager.api.Endpoints
{
    public static class UserEndPoints
    {
        const string GetUserEndpointName = "GetUser";

        public static void MapUserEndPoints(this WebApplication app)
        {
            var group = app.MapGroup("/users");

            // GET /users
            group.MapGet("/", async (TaskManagerContext dbContext)
            => await dbContext.Users
                                    .Select(user => new UserDto(
                                        user.Id,
                                        user.Name
                                    ))
                                    .AsNoTracking()
                                    .ToListAsync());

            // GET /users/1
            group.MapGet("/{id}", async (int id, TaskManagerContext dbContext) =>
            {
                var user = await dbContext.Users.FindAsync(id);

                return user is null ? Results.NotFound() : Results.Ok(
                    new UserDto(
                    user.Id,
                    user.Name
                ));

            }).WithName(GetUserEndpointName);

            // POST /users
            group.MapPost("/", async (CreateUserDto newUser, TaskManagerContext dbContext) =>
            {
                User user = new()
                {
                    Name = newUser.Name
                };

                dbContext.Users.Add(user);
                await dbContext.SaveChangesAsync();

                UserDto userDto = new(
                    user.Id,
                    user.Name
                );

                return Results.CreatedAtRoute(GetUserEndpointName, new { id = userDto.Id }, userDto);

            });

            // PUT /user/1
            group.MapPut("/{id}", async (int id, UpdateUserDto updatedUser, TaskManagerContext dbContext) =>
            {
                var existingUser = await dbContext.Users.FindAsync(id);

                if (existingUser == null)
                {
                    return Results.NotFound();
                }

                existingUser.Name = updatedUser.Name;

                await dbContext.SaveChangesAsync();

                return Results.NoContent();

            });

            // DELETE /user
            group.MapDelete("/{id}", async (int id, TaskManagerContext dbContext) =>
            {
                var user = await dbContext.Users.FindAsync(id);

                if (user == null)
                {
                    return Results.NotFound();
                }

                dbContext.Users.Remove(user);
                await dbContext.SaveChangesAsync();

                return Results.NoContent();

            });
        }
    }

}