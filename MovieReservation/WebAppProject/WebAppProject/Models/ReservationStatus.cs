namespace WebAppProject.Models
{
    public static class ReservationStatus
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Cancelled = "Cancelled";

        public static readonly string[] ActiveStatuses = { Pending, Approved };
    }
}
