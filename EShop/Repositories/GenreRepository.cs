using EShop.Data;
using EShop.Data.Entities;
using EShop.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EShop.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly EShopDbContext _db;

    public GenreRepository(EShopDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<Genre>> GetAllAsync()
    {
        return await _db.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .ToListAsync();
    }

    public async Task<Genre?> GetByIdAsync(int id)
    {
        return await _db.Genres
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id);
    }
}