using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebAppProject.ViewModels
{
    public class ReservationFormVM
    {
        public int? ID { get; set; }

        [Required(ErrorMessage = "Choose a screening.")]
        [Display(Name = "Screening")]
        public int ScreeningID { get; set; }

        [Range(1, 10, ErrorMessage = "You can reserve from 1 to 10 seats.")]
        [Display(Name = "Seats")]
        public int Seats { get; set; } = 1;

        [StringLength(300, ErrorMessage = "Notes cannot be longer than 300 characters.")]
        public string? Notes { get; set; }

        public int? MovieID { get; set; }

        public IEnumerable<SelectListItem> Screenings { get; set; } = new List<SelectListItem>();
    }
}
