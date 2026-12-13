using Microsoft.EntityFrameworkCore;
using OnlineCinema.Web.Models;

namespace OnlineCinema.Web.Data
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)   {
        }
     
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Наукова фантастика", Description = "Фільми про космос, майбутнє та технології" },
                new Genre { Id = 2, Name = "Драма", Description = "Глибокі емоційні історії" },
                new Genre { Id = 3, Name = "Бойовик", Description = "Динамічні сцени та пригоди" }

            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Інтерстеллар",
                    Description = "Команда дослідників вирушає крізь червоточину в космосі у пошуках нового дому для людства.",
                    ReleaseYear = 2014,
                    DurationMinutes = 169,
                    GenreId = 1,
                    PosterUrl = "https://via.placeholder.com/300x450?text=Interstellar"

                },
                new Movie
                {
                    Id = 2,
                    Title = "Втеча з Шоушенка",
                    Description = "Історія надії та дружби двох ув'язнених протягом десятиліть.",
                    ReleaseYear = 1994,
                    DurationMinutes = 142,
                    GenreId = 2,
                    PosterUrl = "https://via.placeholder.com/300x450?text=Shawshank"
                }
            );
        }
    }
}