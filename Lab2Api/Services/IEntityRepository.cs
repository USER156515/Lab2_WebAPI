using Lab2Api.Models;

namespace Lab2Api.Services;

public interface IEntityRepository
{
    Task<Entity?> GetByIdAsync(int id);
    Task RemoveAsync(Entity entity);
}