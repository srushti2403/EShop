using System.ComponentModel.DataAnnotations;
using EShop.Validators;
using EShop.ViewModels;

namespace EShop.ViewModels.Movies;

public class MovieCreateViewModel
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [FutureOrTodayDateAtrribute]
    public DateTime PurchaseDate { get; set; }
}
