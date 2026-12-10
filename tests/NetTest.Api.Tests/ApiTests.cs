using System.Net;
using System.Net.Http.Json;
namespace NetTest.Api.Tests;
public sealed class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient client = factory.CreateClient();
    [Fact] public async Task Post_then_get_todo_over_http() { var response = await client.PostAsJsonAsync("/api/todos", new { title = "ship API" }); Assert.Equal(HttpStatusCode.Created, response.StatusCode); var created = await response.Content.ReadFromJsonAsync<TodoResponse>(); var fetched = await client.GetFromJsonAsync<TodoResponse>($"/api/todos/{created!.Id}"); Assert.Equal("ship API", fetched!.Title); }
    private sealed record TodoResponse(int Id, string Title, bool IsComplete);
}
