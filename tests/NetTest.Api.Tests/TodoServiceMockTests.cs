using Moq;
using NetTest.Api.Models;
using NetTest.Api.Services;
namespace NetTest.Api.Tests;
public sealed class TodoServiceMockTests
{
    [Fact] public async Task Consumer_can_mock_todo_service_dependency() { var service = new Mock<ITodoService>(); service.Setup(x => x.GetAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(new Todo { Id = 7, Title = "mocked" }); var result = await service.Object.GetAsync(7); Assert.Equal("mocked", result!.Title); service.Verify(x => x.GetAsync(7, It.IsAny<CancellationToken>()), Times.Once); }
}
