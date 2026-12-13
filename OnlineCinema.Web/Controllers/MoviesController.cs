using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineCinema.Web.Models;
using OnlineCinema.Web.Services;

namespace OnlineCinema.Web.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<IActionResult> Index(string? searchString, int? genreId)
        {
            var movies = await _movieService.GetAllMoviesAsync(searchString, genreId);
            var genres = await _movieService.GetAllGenresAsync();

            ViewBag.Genres = new SelectList(genres, "Id", "Name", genreId);
            ViewBag.CurrentSearch = searchString;


            ViewBag.Ratings = movies.ToDictionary(
                m => m.Id,
                m => _movieService.CalculateAverageRating(m.Reviews)

            );
            return View(movies);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _movieService.GetMovieByIdAsync(id.Value);
            if (movie == null)
                return NotFound();

            ViewBag.AverageRating = _movieService.CalculateAverageRating(movie.Reviews);
            return View(movie);

        }

        public async Task<IActionResult> Create()
        {
            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.GenreId = new SelectList(genres, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                var created = await _movieService.CreateMovieAsync(movie);
                if (created)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Не вдалося створити фільм. Перевірте коректність введених даних.");
            }

            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.GenreId = new SelectList(genres, "Id", "Name", movie.GenreId);
            return View(movie);

        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _movieService.GetMovieByIdAsync(id.Value);
            if (movie == null)
                return NotFound();

            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.GenreId = new SelectList(genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var updated = await _movieService.UpdateMovieAsync(movie);
                if (updated)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Помилка при оновленні фільму.");
            }

            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.GenreId = new SelectList(genres, "Id", "Name", movie.GenreId);

            return View(movie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _movieService.GetMovieByIdAsync(id.Value);
            if (movie == null)
                return NotFound();

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movieService.DeleteMovieAsync(id);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int movieId, string authorName, string comment, int rating)
        {
            var review = new Review
            {
                MovieId = movieId,
                AuthorName = authorName,
                Comment = comment,
                Rating = rating
            };

            var added = await _movieService.AddReviewAsync(review);
            if (!added)
            {
                TempData["ReviewError"] = "Перевірте правильність заповнення полів відгуку";
            }

            return RedirectToAction(nameof(Details), new { id = movieId });
        }
    }
}