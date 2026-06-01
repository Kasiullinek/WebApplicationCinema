using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppProject.Data;
using WebAppProject.Models;

namespace WebAppProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ScreeningController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ScreeningController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var screenings = await _context.Screenings
                .Include(screening => screening.Movie)
                .Include(screening => screening.Reservations)
                .OrderBy(screening => screening.StartTime)
                .ToListAsync();

            return View(screenings);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            await PopulateMoviesAsync();
            return View(new ScreeningModel { StartTime = DateTime.Now.AddDays(1).Date.AddHours(18), Capacity = 50 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ScreeningModel screening)
        {
            ValidateScreening(screening);

            if (!ModelState.IsValid)
            {
                await PopulateMoviesAsync();
                return View(screening);
            }

            await _context.Screenings.AddAsync(screening);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Screening has been added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var screening = await _context.Screenings.FirstOrDefaultAsync(item => item.ID == id);
            if (screening == null)
            {
                return NotFound();
            }

            await PopulateMoviesAsync();
            return View(screening);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ScreeningModel screening)
        {
            ValidateScreening(screening);

            if (!ModelState.IsValid)
            {
                await PopulateMoviesAsync();
                return View(screening);
            }

            var screeningToEdit = await _context.Screenings.FirstOrDefaultAsync(item => item.ID == screening.ID);
            if (screeningToEdit == null)
            {
                return NotFound();
            }

            screeningToEdit.MovieID = screening.MovieID;
            screeningToEdit.StartTime = screening.StartTime;
            screeningToEdit.HallName = screening.HallName;
            screeningToEdit.Capacity = screening.Capacity;

            _context.Screenings.Update(screeningToEdit);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Screening has been updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var screening = await _context.Screenings.FirstOrDefaultAsync(item => item.ID == id);
            if (screening == null)
            {
                return NotFound();
            }

            _context.Screenings.Remove(screening);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Screening has been deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateMoviesAsync()
        {
            ViewBag.Movies = await _context.Movies
                .OrderBy(movie => movie.Title)
                .Select(movie => new SelectListItem
                {
                    Text = movie.Title,
                    Value = movie.ID.ToString()
                })
                .ToListAsync();
        }

        private void ValidateScreening(ScreeningModel screening)
        {
            if (screening.StartTime <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(ScreeningModel.StartTime), "Screening date must be in the future.");
            }
        }
    }
}
