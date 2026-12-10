using Microsoft.EntityFrameworkCore;
using NetTest.Api.Data;
using NetTest.Api.Models;
namespace NetTest.Api.Services;
public sealed class TodoService(TodoDbContext db) : ITodoService
{
    public async Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken ct = default) => await db.Todos.AsNoTracking().OrderBy(t => t.Id).ToListAsync(ct);
    public Task<Todo?> GetAsync(int id, CancellationToken ct = default) => db.Todos.AsNoTracking().SingleOrDefaultAsync(t => t.Id == id, ct);
    public async Task<Todo> AddAsync(string title, CancellationToken ct = default) { var todo = new Todo { Title = title.Trim() }; db.Todos.Add(todo); await db.SaveChangesAsync(ct); return todo; }
}
