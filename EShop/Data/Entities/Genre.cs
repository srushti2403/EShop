namespace EShop.Data.Entities;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    //navigation property
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}