using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetTest.Api.Data;
namespace NetTest.Api.Tests;
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.ConfigureServices(services => { var descriptor = services.Single(d => d.ServiceType == typeof(DbContextOptions<TodoDbContext>)); services.Remove(descriptor); services.AddDbContext<TodoDbContext>(o => o.UseSqlite($"Data Source={Path.Combine(Path.GetTempPath(), "api-tests.db")}")); using var provider = services.BuildServiceProvider(); using var scope = provider.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>(); db.Database.EnsureCreated(); });
}
