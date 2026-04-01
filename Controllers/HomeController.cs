using Microsoft.AspNetCore.Mvc;
using livros.Models;

namespace livros.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string searchString)
    {
        var books = new List<Book>
        {
            // Linha 1
            new Book { Title = "A Metamorfose", Price = 35.90m, ImageUrl = "/images/livros/CAPA_3000px_AMetamorfose-scaled.webp", ReviewAuthor = "Ana P." },
            new Book { Title = "A Hora da Estrela", Price = 42.00m, ImageUrl = "/images/livros/35180-525x791.webp", Review = "Clarice é visceral.", ReviewAuthor = "Marcos R." },
            new Book { Title = "1984", Price = 45.50m, ImageUrl = "/images/livros/61t0bwt1s3L.jpg", Review = "Mais atual do que nunca.", ReviewAuthor = "Carla F." },
            new Book { Title = "O Processo", Price = 38.00m, ImageUrl = "https://m.media-amazon.com/images/I/81v5pYdf97L.jpg", Review = "Kafka no seu auge.", ReviewAuthor = "Lucas M." },
            new Book { Title = "Perto do Coração Selvagem", Price = 39.90m, ImageUrl = "https://m.media-amazon.com/images/I/71YvU5tMURL.jpg", Review = "Obra prima nacional.", ReviewAuthor = "Julia W." },
            
            // Linha 2
            new Book { Title = "O Castelo", Price = 44.00m, ImageUrl = "https://m.media-amazon.com/images/I/51v1zVf4-XL.jpg", Review = "Labiríntico e genial.", ReviewAuthor = "Beto G." },
            new Book { Title = "Um Sopro de Vida", Price = 48.00m, ImageUrl = "https://m.media-amazon.com/images/I/81p7-Xy58BL.jpg", Review = "Último fôlego de Clarice.", ReviewAuthor = "Sofia L." },
            new Book { Title = "Admirável Mundo Novo", Price = 37.90m, ImageUrl = "https://m.media-amazon.com/images/I/81Lz6-yXFfL.jpg", Review = "Distopia necessária.", ReviewAuthor = "Ricardo O." },
            new Book { Title = "O Estrangeiro", Price = 34.00m, ImageUrl = "https://m.media-amazon.com/images/I/817Uu8N-9HL.jpg", Review = "Camus é essencial.", ReviewAuthor = "Tati S." },
            new Book { Title = "Fahrenheit 451", Price = 41.00m, ImageUrl = "https://m.media-amazon.com/images/I/61l8L6p6vUL.jpg", Review = "Impactante.", ReviewAuthor = "Daniel X." },

            // Linha 3
            new Book { Title = "Cartas a Milena", Price = 52.00m, ImageUrl = "https://m.media-amazon.com/images/I/81XyL3A6sZL.jpg", Review = "Sensibilidade pura.", ReviewAuthor = "Gabi H." },
            new Book { Title = "Água Viva", Price = 36.50m, ImageUrl = "https://m.media-amazon.com/images/I/71X8kFpD-sL.jpg", Review = "Fluxo de consciência puro.", ReviewAuthor = "Fernando P." },
            new Book { Title = "Crime e Castigo", Price = 59.90m, ImageUrl = "https://m.media-amazon.com/images/I/81p7-Xy58BL.jpg", Review = "Psicologia profunda.", ReviewAuthor = "Paula K." },
            new Book { Title = "O Corvo", Price = 29.90m, ImageUrl = "https://m.media-amazon.com/images/I/51A9A+7-q8L.jpg", Review = "Poesia gótica perfeita.", ReviewAuthor = "Vitor J." },
            new Book { Title = "Ensaio Sobre a Cegueira", Price = 54.00m, ImageUrl = "https://m.media-amazon.com/images/I/81R6-8vF8-L.jpg", Review = "Saramago é mestre.", ReviewAuthor = "Bruna C." }
        };

        if (!string.IsNullOrEmpty(searchString))
    {
        books = books.Where(b => b.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
    }

        return View(books);
    }
}