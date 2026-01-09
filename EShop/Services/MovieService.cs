using EShop.Data.Entities;
using EShop.Repositories.Interfaces;
using EShop.Services.Interfaces;
using EShop.ViewModels.Pagination;

namespace EShop.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movieRepository;

    public MovieService(IMovieRepository movieRepository)
    {
        _movieRepository = movieRepository;
    }

    public Task<Movie?> GetMovieByIdAsync(int id)
        => _movieRepository.GetByIdAsync(id);

    public Task<PaginatedResultSet<Movie>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber)
        => _movieRepository.GetMoviesByGenreAsync(genreId, pageSize, pageNumber);
}