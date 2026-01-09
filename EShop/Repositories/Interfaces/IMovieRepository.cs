using EShop.Data.Entities;
using EShop.ViewModels.Pagination;

namespace EShop.Repositories.Interfaces;

public interface IMovieRepository
{
    Task<Movie?> GetByIdAsync(int id);

    Task<PaginatedResultSet<Movie>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber);
}