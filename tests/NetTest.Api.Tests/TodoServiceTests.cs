using Microsoft.EntityFrameworkCore;
using NetTest.Api.Data;
using NetTest.Api.Services;
namespace NetTest.Api.Tests;
public sealed class TodoServiceTests
{
    [Fact] public async Task Add_trims_title_and_persists_it() { await using var db = NewDb(); await db.Database.EnsureCreatedAsync(); var todo = await new TodoService(db).AddAsync("  write tests  "); Assert.Equal("write tests", todo.Title); Assert.Equal("write tests", (await db.Todos.SingleAsync()).Title); }
    private static TodoDbContext NewDb() => new(new DbContextOptionsBuilder<TodoDbContext>().UseSqlite($"Data Source={Path.Combine(Path.GetTempPath(), $"unit-{Guid.NewGuid():N}.db")}").Options);
}
