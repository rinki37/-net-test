using Microsoft.EntityFrameworkCore;
using NetTest.Api.Models;
namespace NetTest.Api.Data;
public sealed class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options) { public DbSet<Todo> Todos => Set<Todo>(); }
