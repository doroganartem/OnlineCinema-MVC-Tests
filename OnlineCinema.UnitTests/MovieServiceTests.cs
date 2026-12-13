using Microsoft.EntityFrameworkCore;
using OnlineCinema.Web.Data;
using OnlineCinema.Web.Models;
using OnlineCinema.Web.Services;
using Xunit;

namespace OnlineCinema.UnitTests
{
    public class MovieServiceTests
    {
        private CinemaDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<CinemaDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new CinemaDbContext(options);
        }

        [Fact]
        public void CalculateAverageRating_WithValidReviews_ReturnsCorrectAverage()
        {
            // Arrange 
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);
            var reviews = new List<Review>
            {
                new Review { Rating = 8 },
                new Review { Rating = 9 },
                new Review { Rating = 10 }
            };

            //Act 
            var result = service.CalculateAverageRating(reviews);

            // Assert 
            Assert.Equal(9.0, result);
        }

        [Fact]
        public void CalculateAverageRating_EmptyList_ReturnsZero()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);
            var reviews = new List<Review>();

            // Act
            var result = service.CalculateAverageRating(reviews);

            // Assert
            Assert.Equal(0.0, result);
        }

        [Fact]
        public async Task CreateMovieAsync_ValidMovie_ReturnsTrueAndSavesToDb()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);
            var movie = new Movie
            {
                Title = "Дюна: Частина друга",
                Description = "Продовження подорожі Пола Атріда.",
                ReleaseYear = 2024,
                DurationMinutes = 166,
                GenreId = 1
            };

            // Act
            var result = await service.CreateMovieAsync(movie);

            //Assert
            Assert.True(result);
            Assert.Equal(1, await context.Movies.CountAsync());
        }

        [Theory]
        [InlineData("", 2020, 120)]     
        [InlineData("Тест", 1800, 120)] 
        [InlineData("Тест", 2030, 120)] 
        [InlineData("Тест", 2020, 0)]     
        public async Task CreateMovieAsync_InvalidData_ReturnsFalse(string title, int year, int duration)
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);
            var invalidMovie = new Movie
            {
                Title = title,
                Description = "Опис",
                ReleaseYear = year,
                DurationMinutes = duration,
                GenreId = 1
            };

            // Act
            var result = await service.CreateMovieAsync(invalidMovie);

            // Assert
            Assert.False(result);

            Assert.Equal(0, await context.Movies.CountAsync());
        }

        [Fact]
        public async Task AddReviewAsync_RatingOutOfRange_ReturnsFalse()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var movie = new Movie { Id = 1, Title = "Тестовий фільм", Description = "Опис", ReleaseYear = 2022, DurationMinutes = 100, GenreId = 1 };
            context.Movies.Add(movie);
            await context.SaveChangesAsync();

            var service = new MovieService(context);

            var badReview = new Review
            {
                MovieId = 1,
                AuthorName = "Олексій",
                Comment = "Чудовий фільм!",
                Rating = 15 
            };

            // Act
            var result = await service.AddReviewAsync(badReview);

            // Assert
            Assert.False(result);
        }
    }
}