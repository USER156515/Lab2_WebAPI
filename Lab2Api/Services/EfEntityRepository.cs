using Lab2Api.Infrastructure;
using Lab2Api.Models;

namespace Lab2Api.Services;

public class EfEntityRepository : IEntityRepository
{
    private readonly AppDbContext _context;
    public EfEntityRepository(AppDbContext context) => _context = context;

    public async Task<Entity?> GetByIdAsync(int id)
        => await _context.Entities.FindAsync(id);

    public async Task RemoveAsync(Entity entity)
    {
        _context.Entities.Remove(entity);
        await _context.SaveChangesAsync();
    }
}