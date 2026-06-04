using TaskManager.api.Data;
using TaskManager.api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.AddTaskManagerDB();

var app = builder.Build();

app.MapTaskManagerEndPoints();

app.MapUserEndPoints();

app.MigrateDb();

app.Run();
