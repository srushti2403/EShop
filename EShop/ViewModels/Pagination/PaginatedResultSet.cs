namespace EShop.ViewModels.Pagination;

public class PaginatedResultSet<T>
{
    public List<T> Items { get; set; } = new();
    public PageInfo PageInfo { get; set; } = new();
}
