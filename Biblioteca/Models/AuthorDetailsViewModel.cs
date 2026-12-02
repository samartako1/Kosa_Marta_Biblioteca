namespace Biblioteca.Models;

public class AuthorDetailsViewModel
{
    public int ID { get; set; }
    public string FullName { get; set; } = "";
    public int TotalOrders { get; set; }
    public string? MostOrderedBookTitle { get; set; }
    public int MostOrderedBookCount { get; set; }
    public List<BookListItem> Books { get; set; } = [];
}