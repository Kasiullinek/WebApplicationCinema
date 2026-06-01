using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebAppProject.Models;

namespace WebAppProject.Data
{
    public static class ExampleDataInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());
            var userManager = serviceProvider.GetRequiredService<UserManager<UserModel>>();

            await EnsureDemoUserAsync(userManager);

            if (await context.Movies.AnyAsync())
            {
                return;
            }

            var movies = new List<MovieModel>
            {
                new MovieModel
                {
                    Title = "Interstellar",
                    Genre = "Sci-Fi",
                    Description = "A team of explorers travels through a wormhole to find a new home for humanity.",
                    DurationMinutes = 169,
                    Price = 32.00m,
                    PosterUrl = "covers/cover1.png"
                },
                new MovieModel
                {
                    Title = "The Grand Budapest Hotel",
                    Genre = "Comedy drama",
                    Description = "A legendary concierge and his lobby boy become involved in a story of theft, loyalty and changing Europe.",
                    DurationMinutes = 99,
                    Price = 28.00m,
                    PosterUrl = "covers/cover2.png"
                },
                new MovieModel
                {
                    Title = "Dune: Part Two",
                    Genre = "Adventure",
                    Description = "Paul Atreides unites with the Fremen while seeking revenge and facing a destiny that can change the galaxy.",
                    DurationMinutes = 166,
                    Price = 35.00m,
                    PosterUrl = "covers/cover3.png"
                },
                new MovieModel
                {
                    Title = "Inside Out 2",
                    Genre = "Animation",
                    Description = "Riley's emotions meet new feelings as she enters her teenage years.",
                    DurationMinutes = 96,
                    Price = 25.00m,
                    PosterUrl = "covers/cover4.png"
                }
            };

            await context.Movies.AddRangeAsync(movies);
            await context.SaveChangesAsync();

            var today = DateTime.Today;
            var screenings = new List<ScreeningModel>
            {
                new ScreeningModel { MovieID = movies[0].ID, StartTime = today.AddDays(1).AddHours(18), HallName = "Hall A", Capacity = 80 },
                new ScreeningModel { MovieID = movies[0].ID, StartTime = today.AddDays(3).AddHours(20), HallName = "Hall B", Capacity = 60 },
                new ScreeningModel { MovieID = movies[1].ID, StartTime = today.AddDays(1).AddHours(16), HallName = "Hall C", Capacity = 45 },
                new ScreeningModel { MovieID = movies[2].ID, StartTime = today.AddDays(2).AddHours(19), HallName = "Hall A", Capacity = 90 },
                new ScreeningModel { MovieID = movies[2].ID, StartTime = today.AddDays(4).AddHours(21), HallName = "Hall B", Capacity = 70 },
                new ScreeningModel { MovieID = movies[3].ID, StartTime = today.AddDays(2).AddHours(12), HallName = "Family Hall", Capacity = 50 }
            };

            await context.Screenings.AddRangeAsync(screenings);
            await context.SaveChangesAsync();
        }

        private static async Task EnsureDemoUserAsync(UserManager<UserModel> userManager)
        {
            if (await userManager.FindByNameAsync("user@example.com") != null)
            {
                return;
            }

            var user = new UserModel
            {
                UserName = "user@example.com",
                NormalizedUserName = "USER@EXAMPLE.COM",
                Email = "user@example.com",
                NormalizedEmail = "USER@EXAMPLE.COM",
                PhoneNumber = "555123456",
                EmailConfirmed = true,
                FirstName = "Demo",
                LastName = "User"
            };

            var result = await userManager.CreateAsync(user, "User@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "User");
            }
        }
    }
}
