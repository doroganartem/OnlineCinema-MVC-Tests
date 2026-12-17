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

        [Theory]
        [InlineData(44, "Короткометражний")] 
        [InlineData(120, "Повнометражний")] 
        [InlineData(181, "Епічний")]         
        public void GetMovieLengthCategory_ValidDuration_ReturnsExpectedCategory(int duration, string expected)
        {
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);

            var result = service.GetMovieLengthCategory(duration);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetMovieLengthCategory_ZeroDuration_ThrowsException()
        {
            using var context = GetInMemoryDbContext();

            var service = new MovieService(context);

            Assert.Throws<ArgumentOutOfRangeException>(() => service.GetMovieLengthCategory(0));
        }

        [Theory]
        [InlineData(1999, "Класика")]  
        [InlineData(2024, "Новинка")] 
        public void GetMovieEraBadge_ValidYear_ReturnsExpectedBadge(int year, string expected)
        {
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);

            var result = service.GetMovieEraBadge(year);

            Assert.Equal(expected, result);
        }

        [Fact]
        public async Task CreateMovieAsync_DuplicateTitleAndYear_ReturnsFalse()
        {
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);

            var movie1 = new Movie { Title = "Дюна", Description = "Опис 1", ReleaseYear = 2021, DurationMinutes = 155, GenreId = 1 };
            var movie2 = new Movie { Title = "  дюна  ", Description = "Інший", ReleaseYear = 2021, DurationMinutes = 150, GenreId = 1 };

            await service.CreateMovieAsync(movie1);

            var result = await service.CreateMovieAsync(movie2);

            Assert.False(result);
        }

        [Theory]
        [InlineData(59, true, 64)]   
        [InlineData(60, true, 75)]  
        [InlineData(120, false, 120)] 
        public void CalculateTotalSessionDuration_ValidInput_ReturnsExpectedMinutes(int duration, bool includeAds, int expected)
        {
            using var context = GetInMemoryDbContext();
            var service = new MovieService(context);

            var result = service.CalculateTotalSessionDuration(duration, includeAds);

            Assert.Equal(expected, result);
        }

        [Fact]
        public async Task AddReviewAsync_CommentTooShort_ReturnsFalse()
        {
            using var context = GetInMemoryDbContext();
            context.Movies.Add(new Movie { Id = 1, Title = "Тест", Description = "Опис", ReleaseYear = 2020, DurationMinutes = 100, GenreId = 1 });
            await context.SaveChangesAsync();

            var service = new MovieService(context);
            var review = new Review { MovieId = 1, AuthorName = "Артем", Rating = 8, Comment = "Ок" };

            var result = await service.AddReviewAsync(review);

            Assert.False(result);
        }

        [Fact]
        public async Task AddReviewAsync_AuthorExceedsThreeReviewsLimit_ReturnsFalseOnFourth()
        {
            using var context = GetInMemoryDbContext();
            context.Movies.Add(new Movie { Id = 1, Title = "Тест", Description = "Опис", ReleaseYear = 2020, DurationMinutes = 100, GenreId = 1 });
            await context.SaveChangesAsync();

            var service = new MovieService(context);

            for (int i = 1; i <= 3; i++)
                await service.AddReviewAsync(new Review { MovieId = 1, AuthorName = "Артем", Rating = 9, Comment = $"Коментар номер {i}" });

            var fourthResult = await service.AddReviewAsync(new Review { MovieId = 1, AuthorName = "артем", Rating = 10, Comment = "Четвертий коментар" });

            Assert.False(fourthResult);
        }
    }
}