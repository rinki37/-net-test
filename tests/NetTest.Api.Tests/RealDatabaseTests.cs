using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NetTest.Api.Data;
using NetTest.Api.Services;
namespace NetTest.Api.Tests;
public sealed class RealDatabaseTests
{
    [Fact] public async Task SQLite_file_database_round_trips_data() { var path = Path.Combine(Path.GetTempPath(), $"todos-{Guid.NewGuid():N}.db"); try { var cs = new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString(); await using (var db = NewDb(cs)) { await db.Database.EnsureCreatedAsync(); await new TodoService(db).AddAsync("real database"); } await using (var reopened = NewDb(cs)) { Assert.Equal("real database", (await new TodoService(reopened).GetAllAsync()).Single().Title); } } finally { if (File.Exists(path)) File.Delete(path); } }
    private static TodoDbContext NewDb(string cs) => new(new DbContextOptionsBuilder<TodoDbContext>().UseSqlite(cs).Options);
}
