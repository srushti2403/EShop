using EShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EShop.ViewComponents;

public class GenresViewComponent : ViewComponent
{
    private readonly IGenreService _genreService;

    public GenresViewComponent(IGenreService genreService)
    {
        _genreService = genreService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var genres = await _genreService.GetAllGenresAsync();
        return View(genres);
    }
}