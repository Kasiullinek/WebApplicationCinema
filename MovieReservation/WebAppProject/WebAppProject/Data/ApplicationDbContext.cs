using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebAppProject.Models;

namespace WebAppProject.Data
{
    // Klasa kontekstu aplikacji, dziedzicząca po IdentityDbContext
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Konfiguracja modelu przy tworzeniu modelu
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Stałe identyfikatory ról
            string adminRoleId = "01a683b3-8d2b-4e5a-bafa-31ebdab54fd7";
            string clientRoleId = "bdd6e0b5-3115-4267-b0b1-3fcfe92cb88e";

            // Dodanie roli "Admin" do bazy danych
            var admin = new IdentityRole("Admin");
            admin.NormalizedName = "ADMIN";
            admin.Id = adminRoleId;

            // Dodanie roli "User" do bazy danych
            var user = new IdentityRole("User");
            user.NormalizedName = "USER";
            user.Id = clientRoleId;

            // Dodanie predefiniowanych ról do modelu
            builder.Entity<IdentityRole>().HasData(admin, user);
        }

        // DbSet reprezentujący użytkowników
        public DbSet<UserModel> userModel { get; set; }

        // DbSet reprezentujący filmy
        public DbSet<MovieModel> Movies { get; set; }

        // DbSet reprezentujący terminy seansów
        public DbSet<ScreeningModel> Screenings { get; set; }

        // DbSet reprezentujący rezerwacje miejsc na seanse
        public DbSet<ReservationModel> Reservations { get; set; }
    }
}
