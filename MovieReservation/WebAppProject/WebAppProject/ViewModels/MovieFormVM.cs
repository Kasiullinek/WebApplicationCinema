using WebAppProject.Models;

namespace WebAppProject.ViewModels
{
    public class MovieFormVM
    {
        public MovieModel Movie { get; set; } = new();

        public IFormFile? PosterFile { get; set; }
    }
}
