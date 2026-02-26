using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Movie_Collection_App.Data;
using Movie_Collection_App.Models;
using Movie_Collection_App.Helpers;
using System.Linq;
using System.Threading.Tasks;

namespace Movie_Collection_App.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public MoviesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===========================
        // DISPLAY MOVIE LIST (INDEX)
        // ===========================
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var movies = from m in _context.Movies
                         select m;

            // Search by Title or Genre
            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(s =>
                    s.Title!.Contains(searchString) ||
                    s.Genre!.Contains(searchString));
            }

            // Check if Admin is logged in
            ViewBag.CanAddMovie =
                HttpContext.Session.GetString("Role") == "Admin";

            return View(await movies.ToListAsync());
        }

        // ===========================
        // LOGIN
        // ===========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (email == "admin@movie.com" && password == "admin123")
            {
                HttpContext.Session.SetString("Role", "Admin");
                return RedirectToAction("Index", "Movies");
            }

            TempData["Error"] = "Invalid Credentials";
            return View();
        }

        // ===========================
        // LOGOUT
        // ===========================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["LogoutMessage"] =
                "You have been logged out successfully!";

            return RedirectToAction("Index", "Home");
        }

        // ===========================
        // CREATE MOVIE
        // ===========================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                // Auto-correct YouTube URL before saving
                movie.TrailerUrl =
                    MovieUrlHelper.GetEmbedUrl(movie.TrailerUrl);

                _context.Add(movie);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(movie);
        }

        // ===========================
        // EDIT MOVIE
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                // Auto-correct YouTube URL before updating
                movie.TrailerUrl =
                    MovieUrlHelper.GetEmbedUrl(movie.TrailerUrl);

                _context.Update(movie);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(movie);
        }

        // ===========================
        // DELETE MOVIE
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies
                                      .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie != null)
                _context.Movies.Remove(movie);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ===========================
        // HELPER METHOD
        // ===========================
        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }
    }
}