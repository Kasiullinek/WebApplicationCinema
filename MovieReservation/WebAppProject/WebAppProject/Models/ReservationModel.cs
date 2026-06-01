using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppProject.Models
{
    public class ReservationModel
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "Screening")]
        public int ScreeningID { get; set; }

        [ForeignKey("ScreeningID")]
        public ScreeningModel? Screening { get; set; }

        [Required]
        [Display(Name = "User")]
        public string UserID { get; set; } = string.Empty;

        [ForeignKey("UserID")]
        public UserModel? User { get; set; }

        [Range(1, 10, ErrorMessage = "You can reserve from 1 to 10 seats.")]
        [Display(Name = "Seats")]
        public int Seats { get; set; } = 1;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = ReservationStatus.Pending;

        [StringLength(300, ErrorMessage = "Notes cannot be longer than 300 characters.")]
        public string? Notes { get; set; }

        [Display(Name = "Created at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
