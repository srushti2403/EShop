using EShop.Data.Entities;
using EShop.ViewModels.Pagination;

namespace EShop.Services.Interfaces;

public interface IMovieService
{
    Task<Movie?> GetMovieByIdAsync(int id);
    Task<PaginatedResultSet<Movie>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber);
}