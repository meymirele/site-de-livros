namespace livros.Models;

public class Book
{
    public string Title { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public decimal Price { get; set; }
    public string Review { get; set; } = "";
    public string ReviewAuthor { get; set; } = "";
}