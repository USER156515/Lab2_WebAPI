using Lab2Api.Models;
using Lab2Api.Services;
using Moq;

namespace Lab2Api.Tests;

public class EntityServiceDeleteMockTests
{
    [Fact]
    public async Task DeleteAsync_ExistingEntity_CallsRemove()
    {
        var repo = new Mock<IEntityRepository>();
        repo.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(new Entity { Id = 5, Name = "X" });
        var service = new EntityService(repo.Object);

        await service.DeleteAsync(5);

        repo.Verify(r => r.RemoveAsync(It.Is<Entity>(e => e.Id == 5)), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NotFound_ThrowsAndDoesNotRemove()
    {
        var repo = new Mock<IEntityRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Entity?)null);
        var service = new EntityService(repo.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.DeleteAsync(1));

        repo.Verify(r => r.RemoveAsync(It.IsAny<Entity>()), Times.Never);
    }
}