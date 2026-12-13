using Microsoft.AspNetCore.Mvc;
using Moq;
using OnlineCinema.Web.Controllers;
using OnlineCinema.Web.Models;
using OnlineCinema.Web.Services;
using Xunit;

namespace OnlineCinema.UnitTests
{
    public class MoviesControllerTests
    {
        [Fact]
        public async Task Index_ReturnsViewResult_WithListOfMovies()
        {
            // Arrange
            var mockService = new Mock<IMovieService>();
            var sampleMovies = new List<Movie>
            {
                new Movie { Id = 1, Title = "Матриця", ReleaseYear = 1999, DurationMinutes = 136 },
                new Movie { Id = 2, Title = "Початок", ReleaseYear = 2010, DurationMinutes = 148 }
            };

            mockService.Setup(s => s.GetAllMoviesAsync(null, null)).ReturnsAsync(sampleMovies);
            mockService.Setup(s => s.GetAllGenresAsync()).ReturnsAsync(new List<Genre>());
            mockService.Setup(s => s.CalculateAverageRating(It.IsAny<IEnumerable<Review>>())).Returns(8.5);

            var controller = new MoviesController(mockService.Object);

            // Act
            var result = await controller.Index(null, null);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Movie>>(viewResult.ViewData.Model);

            Assert.Equal(2, model.Count());
        }

        [Fact]
        public async Task Details_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var mockService = new Mock<IMovieService>();
            mockService.Setup(s => s.GetMovieByIdAsync(999)).ReturnsAsync((Movie?)null);
            var controller = new MoviesController(mockService.Object);

            // Act
            var result = await controller.Details(999);

            //Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ValidModel_RedirectsToIndex()
        {
            // Arrange
            var mockService = new Mock<IMovieService>();
            var newMovie = new Movie { Title = "Аватар", Description = "Фантастика", ReleaseYear = 2009, DurationMinutes = 162, GenreId = 1 };
            mockService.Setup(s => s.CreateMovieAsync(newMovie)).ReturnsAsync(true);

            var controller = new MoviesController(mockService.Object);

            // Act
            var result = await controller.Create(newMovie);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            mockService.Verify(s => s.CreateMovieAsync(newMovie), Times.Once);
        }

        [Fact]
        public async Task Create_InvalidModelState_ReturnsViewWithModel()
        {
            // Arrange
            var mockService = new Mock<IMovieService>();
            mockService.Setup(s => s.GetAllGenresAsync()).ReturnsAsync(new List<Genre>());

            var controller = new MoviesController(mockService.Object);
            controller.ModelState.AddModelError("Title", "Назва обов'язкова");

            var invalidMovie = new Movie();

            // Act
            var result = await controller.Create(invalidMovie);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(invalidMovie, viewResult.Model);
            mockService.Verify(s => s.CreateMovieAsync(It.IsAny<Movie>()), Times.Never);
        }
    }
}
