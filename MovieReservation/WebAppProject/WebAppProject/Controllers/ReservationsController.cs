using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppProject.Data;
using WebAppProject.Models;
using WebAppProject.ViewModels;

namespace WebAppProject.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UserModel> _userManager;

        public ReservationsController(ApplicationDbContext context, UserManager<UserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var reservations = await _context.Reservations
                .Include(reservation => reservation.Screening)
                .ThenInclude(screening => screening!.Movie)
                .Where(reservation => reservation.UserID == userId)
                .OrderByDescending(reservation => reservation.CreatedAt)
                .ToListAsync();

            return View(reservations);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> Create(int? movieId, int? screeningId)
        {
            var reservationForm = new ReservationFormVM
            {
                MovieID = movieId,
                ScreeningID = screeningId ?? 0
            };

            await PopulateScreeningsAsync(reservationForm);
            return View(reservationForm);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationFormVM reservationForm)
        {
            await ValidateReservationAsync(reservationForm);

            if (!ModelState.IsValid)
            {
                await PopulateScreeningsAsync(reservationForm);
                return View(reservationForm);
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            var reservation = new ReservationModel
            {
                ScreeningID = reservationForm.ScreeningID,
                UserID = userId,
                Seats = reservationForm.Seats,
                Notes = reservationForm.Notes,
                Status = ReservationStatus.Pending,
                CreatedAt = DateTime.Now
            };

            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reservation has been created and waits for admin approval.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);
            var reservation = await _context.Reservations
                .Include(item => item.Screening)
                .FirstOrDefaultAsync(item => item.ID == id && item.UserID == userId);

            if (reservation == null)
            {
                return NotFound();
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                TempData["AlertMessage"] = "Only pending reservations can be edited.";
                return RedirectToAction(nameof(Index));
            }

            var reservationForm = new ReservationFormVM
            {
                ID = reservation.ID,
                ScreeningID = reservation.ScreeningID,
                MovieID = reservation.Screening?.MovieID,
                Seats = reservation.Seats,
                Notes = reservation.Notes
            };

            await PopulateScreeningsAsync(reservationForm, reservation.ID);
            return View(reservationForm);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ReservationFormVM reservationForm)
        {
            if (reservationForm.ID == null)
            {
                return BadRequest();
            }

            await ValidateReservationAsync(reservationForm, reservationForm.ID);

            if (!ModelState.IsValid)
            {
                await PopulateScreeningsAsync(reservationForm, reservationForm.ID);
                return View(reservationForm);
            }

            var userId = _userManager.GetUserId(User);
            var reservation = await _context.Reservations.FirstOrDefaultAsync(item => item.ID == reservationForm.ID && item.UserID == userId);

            if (reservation == null)
            {
                return NotFound();
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                TempData["AlertMessage"] = "Only pending reservations can be edited.";
                return RedirectToAction(nameof(Index));
            }

            reservation.ScreeningID = reservationForm.ScreeningID;
            reservation.Seats = reservationForm.Seats;
            reservation.Notes = reservationForm.Notes;

            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reservation has been updated.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var reservation = await _context.Reservations.FirstOrDefaultAsync(item => item.ID == id && item.UserID == userId);

            if (reservation == null)
            {
                return NotFound();
            }

            if (reservation.Status == ReservationStatus.Pending || reservation.Status == ReservationStatus.Approved)
            {
                reservation.Status = ReservationStatus.Cancelled;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Reservation has been cancelled.";
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminIndex()
        {
            var reservations = await _context.Reservations
                .Include(reservation => reservation.User)
                .Include(reservation => reservation.Screening)
                .ThenInclude(screening => screening!.Movie)
                .OrderByDescending(reservation => reservation.CreatedAt)
                .ToListAsync();

            return View(reservations);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var reservation = await _context.Reservations
                .Include(item => item.Screening)
                .FirstOrDefaultAsync(item => item.ID == id);

            if (reservation == null)
            {
                return NotFound();
            }

            var reservedSeats = await CountReservedSeatsAsync(reservation.ScreeningID);
            if (reservation.Screening != null && reservedSeats <= reservation.Screening.Capacity)
            {
                reservation.Status = ReservationStatus.Approved;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Reservation has been approved.";
            }
            else
            {
                TempData["AlertMessage"] = "Reservation cannot be approved because there are not enough free seats.";
            }

            return RedirectToAction(nameof(AdminIndex));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var reservation = await _context.Reservations.FirstOrDefaultAsync(item => item.ID == id);
            if (reservation == null)
            {
                return NotFound();
            }

            reservation.Status = ReservationStatus.Rejected;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reservation has been rejected.";
            return RedirectToAction(nameof(AdminIndex));
        }

        private async Task PopulateScreeningsAsync(ReservationFormVM reservationForm, int? excludingReservationId = null)
        {
            var screeningsQuery = _context.Screenings
                .Include(screening => screening.Movie)
                .Where(screening => screening.StartTime > DateTime.Now);

            if (reservationForm.MovieID.HasValue)
            {
                screeningsQuery = screeningsQuery.Where(screening => screening.MovieID == reservationForm.MovieID.Value);
            }

            var screenings = await screeningsQuery
                .OrderBy(screening => screening.StartTime)
                .ToListAsync();

            var activeReservations = await _context.Reservations
                .Where(reservation => ReservationStatus.ActiveStatuses.Contains(reservation.Status)
                    && (!excludingReservationId.HasValue || reservation.ID != excludingReservationId.Value))
                .GroupBy(reservation => reservation.ScreeningID)
                .Select(group => new { ScreeningID = group.Key, Seats = group.Sum(reservation => reservation.Seats) })
                .ToDictionaryAsync(item => item.ScreeningID, item => item.Seats);

            reservationForm.Screenings = screenings
                .Where(screening => screening.ID == reservationForm.ScreeningID
                    || screening.Capacity - activeReservations.GetValueOrDefault(screening.ID) > 0)
                .Select(screening =>
                {
                    var freeSeats = screening.Capacity - activeReservations.GetValueOrDefault(screening.ID);
                    return new SelectListItem
                    {
                        Text = $"{screening.Movie?.Title} - {screening.StartTime:dd.MM.yyyy HH:mm}, {screening.HallName}, free seats: {freeSeats}",
                        Value = screening.ID.ToString(),
                        Selected = screening.ID == reservationForm.ScreeningID
                    };
                })
                .ToList();
        }

        private async Task ValidateReservationAsync(ReservationFormVM reservationForm, int? excludingReservationId = null)
        {
            var screening = await _context.Screenings.FirstOrDefaultAsync(item => item.ID == reservationForm.ScreeningID);

            if (screening == null)
            {
                ModelState.AddModelError(nameof(ReservationFormVM.ScreeningID), "Selected screening does not exist.");
                return;
            }

            if (screening.StartTime <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(ReservationFormVM.ScreeningID), "You cannot reserve a past screening.");
            }

            var reservedSeats = await CountReservedSeatsAsync(screening.ID, excludingReservationId);
            if (reservedSeats + reservationForm.Seats > screening.Capacity)
            {
                ModelState.AddModelError(nameof(ReservationFormVM.Seats), "Not enough free seats for this screening.");
            }
        }

        private async Task<int> CountReservedSeatsAsync(int screeningId, int? excludingReservationId = null)
        {
            return await _context.Reservations
                .Where(reservation => reservation.ScreeningID == screeningId
                    && ReservationStatus.ActiveStatuses.Contains(reservation.Status)
                    && (!excludingReservationId.HasValue || reservation.ID != excludingReservationId.Value))
                .SumAsync(reservation => reservation.Seats);
        }
    }
}
