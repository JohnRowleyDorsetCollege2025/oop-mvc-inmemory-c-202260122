using Microsoft.AspNetCore.Mvc;
using oop_mvc_inmemory_c_202260122.Data;
using oop_mvc_inmemory_c_202260122.Models;

namespace oop_mvc_inmemory_c_202260122.Controllers
{
    public class MovieController : Controller
    {
        private readonly AppDbContext _db;

        public MovieController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var movies = _db.Movies.ToList();   
            //List<Movie> movies = new List<Movie>()
            //{
            //    new Movie { Id = 1, Title = "Inception", Genre = "Sci-Fi", Year = 2010, Rating = 8.8 },
            //    new Movie { Id = 2, Title = "The Godfather", Genre = "Crime", Year = 1972, Rating = 9.2 },
            //    new Movie { Id = 3, Title = "The Dark Knight", Genre = "Action", Year = 2008, Rating = 9.0 }

            //};

            return View(movies);
        }
    }
}
