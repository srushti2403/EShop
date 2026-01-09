using EShop.Filters;
using EShop.Services.Interfaces;
using EShop.ViewModels.Movies;
using Microsoft.AspNetCore.Mvc;

namespace EShop.Controllers;

public class MoviesController : Controller
{
    private readonly IMovieService _movieService;
    private readonly IGenreService _genreService;

    public MoviesController(IMovieService movieService, IGenreService genreService)
    {
        _movieService = movieService;
        _genreService = genreService;
    }

    [HttpGet]
    public async Task<IActionResult> MoviesByGenre(int id, int pageSize = 30, int pageNumber = 1)
    {
        var genre = await _genreService.GetGenreByIdAsync(id);
        if (genre is null) return NotFound();

        var result = await _movieService.GetMoviesByGenreAsync(id, pageSize, pageNumber);

        var vm = new MoviesByGenreViewModel
        {
            GenreId = id,
            GenreName = genre.Name,
            Result = result
        };

        return View(vm);
    }
    
    [ServiceFilter(typeof(LogCreateMovieFilter))]
    public IActionResult CreateMovie()
    {
        return View();
    }
    
    [HttpPost]
    [ServiceFilter(typeof(LogCreateMovieFilter))]
    public IActionResult CreateMovie(MovieCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // TODO: Save movie logic (service/repository)
    
        return RedirectToAction("Index");
    }

}
