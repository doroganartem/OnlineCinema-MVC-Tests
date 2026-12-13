using Microsoft.EntityFrameworkCore;
using OnlineCinema.Web.Data;
using OnlineCinema.Web.Models;

namespace OnlineCinema.Web.Services
{
    public class MovieService : IMovieService
    {
        private readonly CinemaDbContext _context;

        public MovieService(CinemaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync(string? searchString = null, int? genreId = null)
        {
            var query = _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Reviews)
                .AsQueryable();

            if (genreId.HasValue && genreId.Value > 0)
            {
                query = query.Where(m => m.GenreId == genreId.Value);
            }

            var movies = await query.OrderByDescending(m => m.Id).ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                movies = movies
                    .Where(m => m.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                                m.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return movies;
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> CreateMovieAsync(Movie movie)
        {
            if (movie == null || string.IsNullOrWhiteSpace(movie.Title))
                return false;

            if (movie.ReleaseYear < 1895 || movie.ReleaseYear > DateTime.Now.Year)
                return false;

            if (movie.DurationMinutes <= 0)
                return false;

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateMovieAsync(Movie movie)
        {
            if (movie == null || movie.Id <= 0 || string.IsNullOrWhiteSpace(movie.Title))
                return false;

            var existing = await _context.Movies.FindAsync(movie.Id);
            if (existing == null)
                return false;

            existing.Title = movie.Title;
            existing.Description = movie.Description;
            existing.ReleaseYear = movie.ReleaseYear;
            existing.DurationMinutes = movie.DurationMinutes;
            existing.GenreId = movie.GenreId;
            existing.PosterUrl = movie.PosterUrl;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
                return false;

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddReviewAsync(Review review)
        {
            if (review == null || string.IsNullOrWhiteSpace(review.AuthorName) || string.IsNullOrWhiteSpace(review.Comment))
                return false;

            if (review.Rating < 1 || review.Rating > 10)
                return false;

            var movieExists = await _context.Movies.AnyAsync(m => m.Id == review.MovieId);
            if (!movieExists)
                return false;

            review.CreatedAt = DateTime.Now;
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public double CalculateAverageRating(IEnumerable<Review> reviews)
        {
            if (reviews == null || !reviews.Any())
                return 0.0;

            return Math.Round(reviews.Average(r => r.Rating), 1);
        }

        public async Task<IEnumerable<Genre>> GetAllGenresAsync()
        {
            return await _context.Genres.OrderBy(g => g.Name).ToListAsync();
        }
    }
}
