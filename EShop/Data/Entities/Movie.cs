namespace EShop.Data.Entities;

public class Movie
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? PosterUrl { get; set; }
    
    //FK
    public int GenreId { get; set; }
    
    //navigation property
    public Genre? Genre { get; set; }
}