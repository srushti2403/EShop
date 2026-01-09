using EShop.Data;
using EShop.Data.Entities;
using EShop.Repositories.Interfaces;
using EShop.ViewModels.Pagination;
using Microsoft.EntityFrameworkCore;

namespace EShop.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly EShopDbContext _db;

    public MovieRepository(EShopDbContext db)
    {
        _db = db;
    }

    public async Task<Movie?> GetByIdAsync(int id)
    {
        return await _db.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<PaginatedResultSet<Movie>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber)
    {
        if (pageSize <= 0) pageSize = 30;
        if (pageNumber <= 0) pageNumber = 1;

        var query = _db.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .OrderBy(m => m.Title);

        var totalItems = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResultSet<Movie>
        {
            Items = items,
            PageInfo = new PageInfo
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems
            }
        };
    }
}