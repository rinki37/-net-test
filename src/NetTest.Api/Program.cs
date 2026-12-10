using Microsoft.EntityFrameworkCore;
using NetTest.Api.Data;
using NetTest.Api.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Todos") ?? "Data Source=todos.db"));
builder.Services.AddScoped<ITodoService, TodoService>();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) await scope.ServiceProvider.GetRequiredService<TodoDbContext>().Database.EnsureCreatedAsync();
app.MapGet("/api/todos", async (ITodoService s, CancellationToken ct) => Results.Ok(await s.GetAllAsync(ct)));
app.MapGet("/api/todos/{id:int}", async (int id, ITodoService s, CancellationToken ct) => await s.GetAsync(id, ct) is { } todo ? Results.Ok(todo) : Results.NotFound());
app.MapPost("/api/todos", async (CreateTodoRequest request, ITodoService s, CancellationToken ct) => { if (string.IsNullOrWhiteSpace(request.Title)) return Results.BadRequest("Title is required."); var todo = await s.AddAsync(request.Title, ct); return Results.Created($"/api/todos/{todo.Id}", todo); });
app.Run();
public sealed record CreateTodoRequest(string Title);
public partial class Program { }
