using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebAppProject.Data;
using WebAppProject.Models;
using WebAppProject.ViewModels;

namespace WebAppProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchTitle, int pageNumber = 1, int pageSize = 6)
        {
            var moviesQuery = _context.Movies
                .Include(movie => movie.Screenings)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTitle))
            {
                moviesQuery = moviesQuery.Where(movie => movie.Title.Contains(searchTitle) || movie.Genre.Contains(searchTitle));
            }

            var totalMovies = await moviesQuery.CountAsync();
            var movies = await moviesQuery
                .OrderBy(movie => movie.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["searchTitle"] = searchTitle;

            return View(new HomeVM
            {
                MovieList = movies,
                SearchTitle = searchTitle,
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(totalMovies / (double)pageSize)
            });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(item => item.Screenings.Where(screening => screening.StartTime > DateTime.Now))
                .ThenInclude(screening => screening.Reservations)
                .FirstOrDefaultAsync(item => item.ID == id);

            if (movie == null)
            {
                return NotFound();
            }

            movie.Screenings = movie.Screenings.OrderBy(screening => screening.StartTime).ToList();
            return View(movie);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
