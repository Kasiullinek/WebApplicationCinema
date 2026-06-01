using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppProject.Models
{
    public class MovieModel
    {
        [Key]
        [Description("Primary key for the movie")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Movie title is required.")]
        [StringLength(120, ErrorMessage = "Title cannot be longer than 120 characters.")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(800, ErrorMessage = "Description cannot be longer than 800 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(60, ErrorMessage = "Genre cannot be longer than 60 characters.")]
        [Display(Name = "Genre")]
        public string Genre { get; set; } = string.Empty;

        [Range(30, 300, ErrorMessage = "Duration must be between 30 and 300 minutes.")]
        [Display(Name = "Duration (minutes)")]
        public int DurationMinutes { get; set; }

        [Range(0, 999.99, ErrorMessage = "Price must be a positive value.")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Ticket price")]
        public decimal Price { get; set; }

        [Display(Name = "Poster URL")]
        public string? PosterUrl { get; set; }

        public List<ScreeningModel> Screenings { get; set; } = new();
    }
}
