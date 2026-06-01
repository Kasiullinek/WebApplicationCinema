using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppProject.Data;
using WebAppProject.ViewModels;

namespace WebAppProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(string? searchTitle)
        {
            var moviesQuery = _context.Movies
                .Include(movie => movie.Screenings)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTitle))
            {
                moviesQuery = moviesQuery.Where(movie => movie.Title.Contains(searchTitle));
            }

            ViewData["searchTitle"] = searchTitle;

            var movies = await moviesQuery
                .OrderBy(movie => movie.Title)
                .ToListAsync();

            return View(movies);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new MovieFormVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(MovieFormVM movieForm)
        {
            if (await _context.Movies.AnyAsync(movie => movie.Title == movieForm.Movie.Title))
            {
                ModelState.AddModelError("Movie.Title", "Movie with this title already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(movieForm);
            }

            if (movieForm.PosterFile != null)
            {
                movieForm.Movie.PosterUrl = UploadPoster(movieForm.PosterFile);
            }

            await _context.Movies.AddAsync(movieForm.Movie);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Movie has been added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.Movies.FirstOrDefaultAsync(movie => movie.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(new MovieFormVM { Movie = movie });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MovieFormVM movieForm)
        {
            if (await _context.Movies.AnyAsync(movie => movie.Title == movieForm.Movie.Title && movie.ID != movieForm.Movie.ID))
            {
                ModelState.AddModelError("Movie.Title", "Movie with this title already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(movieForm);
            }

            var movieToEdit = await _context.Movies.FirstOrDefaultAsync(movie => movie.ID == movieForm.Movie.ID);
            if (movieToEdit == null)
            {
                return NotFound();
            }

            movieToEdit.Title = movieForm.Movie.Title;
            movieToEdit.Description = movieForm.Movie.Description;
            movieToEdit.Genre = movieForm.Movie.Genre;
            movieToEdit.DurationMinutes = movieForm.Movie.DurationMinutes;
            movieToEdit.Price = movieForm.Movie.Price;

            if (movieForm.PosterFile != null)
            {
                movieToEdit.PosterUrl = UploadPoster(movieForm.PosterFile);
            }

            _context.Movies.Update(movieToEdit);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Movie has been updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.Movies
                .Include(item => item.Screenings)
                .FirstOrDefaultAsync(item => item.ID == id);

            if (movie == null)
            {
                return NotFound();
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Movie has been deleted.";
            return RedirectToAction(nameof(Index));
        }

        private string UploadPoster(IFormFile poster)
        {
            var uploadDirectory = Path.Combine(_webHostEnvironment.WebRootPath, "img");
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(poster.FileName)}";
            var filePath = Path.Combine(uploadDirectory, fileName);

            using var fileStream = new FileStream(filePath, FileMode.Create);
            poster.CopyTo(fileStream);

            return fileName;
        }
    }
}
