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

            var normalizedTitle = movie.Title.Trim().ToLower();
            bool isDuplicate = await _context.Movies
                .AnyAsync(m => m.ReleaseYear == movie.ReleaseYear && m.Title.ToLower() == normalizedTitle);

            if (isDuplicate)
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

            if (string.IsNullOrWhiteSpace(review.Comment) || review.Comment.Trim().Length < 5 || review.Comment.Trim().Length > 500)
                return false;

            var normalizedAuthor = (review.AuthorName ?? string.Empty).Trim().ToLower();
            int authorReviewsCount = await _context.Reviews
                .CountAsync(r => r.MovieId == review.MovieId && r.AuthorName.ToLower() == normalizedAuthor);

            if (authorReviewsCount >= 3)
                return false;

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

        public string GetMovieLengthCategory(int durationMinutes)
        {
            if (durationMinutes <= 0 || durationMinutes > 600)
                throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Тривалість має бути від 1 до 600 хвилин.");

            if (durationMinutes < 45)
                return "Короткометражний";
            if (durationMinutes <= 180)
                return "Повнометражний";

            return "Епічний";
        }

        public string GetMovieEraBadge(int releaseYear)
        {
            int currentYear = DateTime.Now.Year;
            if (releaseYear < 1895 || releaseYear > currentYear)
                throw new ArgumentOutOfRangeException(nameof(releaseYear), $"Рік випуску має бути від 1895 до {currentYear}.");

            if (releaseYear < 2000)
                return "Класика";
            if (releaseYear >= 2024)
                return "Новинка";

            return "Сучасний";
        }

        public int CalculateTotalSessionDuration(int movieDuration, bool includeAds)
        {
            if (movieDuration <= 0 || movieDuration > 600)
                throw new ArgumentOutOfRangeException(nameof(movieDuration), "Тривалість має бути від 1 до 600 хвилин.");

            if (!includeAds)
                return movieDuration;

            int adsMinutes = movieDuration >= 60 ? 15 : 5;
            return movieDuration + adsMinutes;
        }
    }
}
