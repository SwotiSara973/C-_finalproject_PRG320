using Microsoft.AspNetCore.Mvc;
using Movie_Collection_App.Models;
using System.Collections.Generic;
using System.Linq;

namespace Movie_Collection_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieApiController : ControllerBase
    {
        private static List<Movie> _movies = new List<Movie>();

        [HttpGet]
        public IActionResult GetMovies()
        {
            return Ok(_movies);
        }

        [HttpGet("{id}")]
        public IActionResult GetMovieById(int id) // Changed to int
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound("Movie not found.");
            return Ok(movie);
        }

        [HttpPost]
        public IActionResult AddMovie([FromBody] Movie movie)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            movie.Id = _movies.Count > 0 ? _movies.Max(m => m.Id) + 1 : 1;
            _movies.Add(movie);
            return Ok(new { message = "Movie added successfully!", movie });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMovie(int id, [FromBody] Movie updatedMovie) // Changed to int
        {
            var existingMovie = _movies.FirstOrDefault(m => m.Id == id);
            if (existingMovie == null) return NotFound();

            existingMovie.Title = updatedMovie.Title;
            existingMovie.Genre = updatedMovie.Genre;
            existingMovie.ReleaseYear = updatedMovie.ReleaseYear;
            existingMovie.Rating = updatedMovie.Rating;

            return Ok("Movie updated successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMovie(int id) // Changed to int
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();

            _movies.Remove(movie);
            return Ok("Movie deleted successfully.");
        }
    }
}