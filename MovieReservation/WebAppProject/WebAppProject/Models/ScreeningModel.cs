using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppProject.Models
{
    public class ScreeningModel
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "Movie")]
        public int MovieID { get; set; }

        [ForeignKey("MovieID")]
        public MovieModel? Movie { get; set; }

        [Required(ErrorMessage = "Screening date is required.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Screening date")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Hall name is required.")]
        [StringLength(60, ErrorMessage = "Hall name cannot be longer than 60 characters.")]
        [Display(Name = "Hall")]
        public string HallName { get; set; } = string.Empty;

        [Range(1, 300, ErrorMessage = "Capacity must be between 1 and 300 seats.")]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        public List<ReservationModel> Reservations { get; set; } = new();
    }
}
