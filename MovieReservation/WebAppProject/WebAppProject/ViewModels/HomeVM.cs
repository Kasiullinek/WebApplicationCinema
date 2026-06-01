using WebAppProject.Models;

namespace WebAppProject.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<MovieModel> MovieList { get; set; } = new List<MovieModel>();

        public string? SearchTitle { get; set; }

        public int? CurrentPage { get; set; }

        public int? TotalPages { get; set; }
    }
}
