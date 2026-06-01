using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppProject.Data;
using WebAppProject.Models;
using WebAppProject.ViewModels;

namespace WebAppProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = new AdminDashboardVM
            {
                MoviesCount = await _context.Movies.CountAsync(),
                UpcomingScreeningsCount = await _context.Screenings.CountAsync(screening => screening.StartTime > DateTime.Now),
                PendingReservationsCount = await _context.Reservations.CountAsync(reservation => reservation.Status == ReservationStatus.Pending),
                ApprovedReservationsCount = await _context.Reservations.CountAsync(reservation => reservation.Status == ReservationStatus.Approved),
                CancelledReservationsCount = await _context.Reservations.CountAsync(reservation => reservation.Status == ReservationStatus.Cancelled),
                LatestReservations = await _context.Reservations
                    .Include(reservation => reservation.User)
                    .Include(reservation => reservation.Screening)
                    .ThenInclude(screening => screening!.Movie)
                    .OrderByDescending(reservation => reservation.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboard);
        }
    }
}
