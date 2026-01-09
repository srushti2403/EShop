using EShop.Data.Entities;

namespace EShop.Services.Interfaces;

public interface IGenreService
{
    Task<List<Genre>> GetAllGenresAsync();
    Task<Genre?> GetGenreByIdAsync(int id);
}