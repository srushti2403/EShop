using EShop.Data.Entities;
using EShop.ViewModels.Pagination;

namespace EShop.ViewModels.Movies;

public class MoviesByGenreViewModel
{
    public int GenreId { get; set; }
    public string GenreName { get; set; } = string.Empty;

    public PaginatedResultSet<Movie> Result { get; set; } = new();
}