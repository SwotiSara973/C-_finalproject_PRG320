using System.ComponentModel.DataAnnotations;

namespace Movie_Collection_App.Models
{
    public class Movie
    {
        [Key] // Primary key for the Movie table
        public int Id { get; set; }

        [Required(ErrorMessage = "Movie Title is required.")]
        public string Title { get; set; } = string.Empty; // Movie name

        [Required(ErrorMessage = "Genre is required.")]
        public string Genre { get; set; } = string.Empty; // Movie category (Action, Drama, etc.)

        public int ReleaseYear { get; set; } // Year the movie was released

        public string Director { get; set; } = string.Empty; // Director name

        public double Rating { get; set; } // Movie rating (e.g., 8.5)

        public string? PosterUrl { get; set; } // Path or URL of movie poster image

        public string? TrailerUrl { get; set; } // YouTube trailer link (embedded format)
    }
}