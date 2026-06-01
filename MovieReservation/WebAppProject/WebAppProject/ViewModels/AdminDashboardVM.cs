using WebAppProject.Models;

namespace WebAppProject.ViewModels
{
    public class AdminDashboardVM
    {
        public int MoviesCount { get; set; }

        public int UpcomingScreeningsCount { get; set; }

        public int PendingReservationsCount { get; set; }

        public int ApprovedReservationsCount { get; set; }

        public int CancelledReservationsCount { get; set; }

        public IEnumerable<ReservationModel> LatestReservations { get; set; } = new List<ReservationModel>();
    }
}
