using EShop.Data.Entities;
using EShop.Repositories.Interfaces;
using EShop.Services.Interfaces;

namespace EShop.Services;

public class GenreService : IGenreService
{
    private readonly IGenreRepository _genreRepository;

    public GenreService(IGenreRepository genreRepository)
    {
        _genreRepository = genreRepository;
    }

    public Task<List<Genre>> GetAllGenresAsync()
        => _genreRepository.GetAllAsync();

    public Task<Genre?> GetGenreByIdAsync(int id)
        => _genreRepository.GetByIdAsync(id);
}