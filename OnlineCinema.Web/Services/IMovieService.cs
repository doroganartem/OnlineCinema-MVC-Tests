using OnlineCinema.Web.Models;

namespace OnlineCinema.Web.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync(string? searchString = null, int? genreId = null);
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<bool> CreateMovieAsync(Movie movie);
        Task<bool> UpdateMovieAsync(Movie movie);
        Task<bool> DeleteMovieAsync(int id);
        Task<bool> AddReviewAsync(Review review);
        double CalculateAverageRating(IEnumerable<Review> reviews);
        Task<IEnumerable<Genre>> GetAllGenresAsync();
        string GetMovieLengthCategory(int durationMinutes);
        string GetMovieEraBadge(int releaseYear);
        int CalculateTotalSessionDuration(int movieDuration, bool includeAds);
    }
}