using NetTest.Api.Models;
namespace NetTest.Api.Services;
public interface ITodoService { Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken = default); Task<Todo?> GetAsync(int id, CancellationToken cancellationToken = default); Task<Todo> AddAsync(string title, CancellationToken cancellationToken = default); }
