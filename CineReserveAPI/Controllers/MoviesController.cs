using CineReserveAPI.Models;
using Microsoft.AspNetCore.Mvc;
using CineReserveAPI.Data;

namespace CineReserveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MoviesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetMovies()
        {
            return Ok(_context.Movies.ToList());
        }
        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
            return Ok(movie);
        }
    }
}