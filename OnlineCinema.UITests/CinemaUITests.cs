using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace OnlineCinema.UITests
{
    public class CinemaUITests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private const string BaseUrl = "https://localhost:7180";

        public CinemaUITests()
        {
            var options = new ChromeOptions();
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--start-maximized");

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        private void ScrollAndClick(IWebElement element)
        {
            var js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
            Thread.Sleep(200);
            js.ExecuteScript("arguments[0].click();", element);

        }

        [Fact]
        public void HomePage_LoadsSuccessfully_AndDisplaysInitialMovies()
        {
            //Arrange & Act
            _driver.Navigate().GoToUrl(BaseUrl);

            // Assert
            var title = _wait.Until(d => d.FindElement(By.Id("page-title"))).Text;
            Assert.Equal("Каталог фільмів", title);

            var movieCards = _driver.FindElements(By.ClassName("movie-card"));
            Assert.True(movieCards.Count >= 2, "На головній сторінці має відображатися щонайменше 2 початкові фільми.");
        }

        [Fact]
        public void SearchMovie_ExistingTitle_ReturnsFilteredMovie()
        {
            // Arrange
            _driver.Navigate().GoToUrl(BaseUrl);
            var searchInput = _wait.Until(d => d.FindElement(By.Id("search-input")));
            var searchBtn = _driver.FindElement(By.Id("btn-search"));

            // Act
            searchInput.Clear();
            searchInput.SendKeys("Інтерстеллар");
            ScrollAndClick(searchBtn);

            // Чекаємо, поки браузер перейде на сторінку з параметром пошуку
            _wait.Until(d => d.Url.Contains("searchString="));

            // Assert
            var movieCards = _driver.FindElements(By.ClassName("movie-card"));

            Assert.NotEmpty(movieCards);
            Assert.All(movieCards, card => Assert.Contains("Інтерстеллар", card.Text));
        }

        [Fact]
        public void SearchMovie_NonExistingTitle_DisplaysEmptyAlert()
        {
            // Arrange
            _driver.Navigate().GoToUrl(BaseUrl);
            var searchInput = _wait.Until(d => d.FindElement(By.Id("search-input")));
            var searchBtn = _driver.FindElement(By.Id("btn-search"));

            // Act
            searchInput.Clear();
            searchInput.SendKeys("НеіснуючийФільм12345");
            searchBtn.Click();

            // Assert
            var alert = _wait.Until(d => d.FindElement(By.Id("empty-catalog-alert")));
            Assert.True(alert.Displayed);
            Assert.Contains("не знайдено", alert.Text);
        }

        [Fact]
        public void CreateMovie_ValidData_AddsMovieToCatalog()
        {
            // Arrange
            _driver.Navigate().GoToUrl($"{BaseUrl}/Movies/Create");
            string testMovieTitle = $"Тестовий фільм {Guid.NewGuid().ToString().Substring(0, 5)}";

            // Act
            _wait.Until(d => d.FindElement(By.Id("input-title"))).SendKeys(testMovieTitle);

            var yearInput = _driver.FindElement(By.Id("input-year"));
            yearInput.Clear();
            yearInput.SendKeys("2025");

            var durationInput = _driver.FindElement(By.Id("input-duration"));
            durationInput.Clear();
            durationInput.SendKeys("135");

            _driver.FindElement(By.Id("input-description")).SendKeys("Автоматично створений фільм для перевірки Selenium WebDriver.");

            var saveBtn = _driver.FindElement(By.Id("btn-save-movie"));
            ScrollAndClick(saveBtn);

            //Assert
            _wait.Until(d => d.Url.TrimEnd('/') == BaseUrl);

            Assert.Contains(testMovieTitle, _driver.PageSource);
        }

        [Fact]
        public void CreateMovie_EmptyTitleAndInvalidYear_ShowsValidationErrors()
        {
            // Arrange
            _driver.Navigate().GoToUrl($"{BaseUrl}/Movies/Create");

            // Act
            var yearInput = _wait.Until(d => d.FindElement(By.Id("input-year")));
            yearInput.Clear();
            yearInput.SendKeys("1700");

            var saveBtn = _driver.FindElement(By.Id("btn-save-movie"));
            ScrollAndClick(saveBtn);

            // Assert
            Assert.Contains("/Movies/Create", _driver.Url);
            var titleError = _driver.FindElement(By.Id("error-title")).Text;
            var yearError = _driver.FindElement(By.Id("error-year")).Text;

            Assert.False(string.IsNullOrWhiteSpace(titleError), "Має з'явитися помилка валідації назви.");
            Assert.False(string.IsNullOrWhiteSpace(yearError), "Має з'явитися помилка валідації року випуску.");
        }

        [Fact]
        public void AddReview_ValidData_DisplaysReviewOnDetailsPage()
        {
            // Arrange
            _driver.Navigate().GoToUrl($"{BaseUrl}/Movies/Details/1");

            // Act
            _wait.Until(d => d.FindElement(By.Id("review-author"))).SendKeys("Тестувальник Selenium");

            var ratingInput = _driver.FindElement(By.Id("review-rating"));
            ratingInput.Clear();
            ratingInput.SendKeys("9");

            _driver.FindElement(By.Id("review-comment")).SendKeys("Чудовий фільм, перевірено автотестом!");

            var submitBtn = _driver.FindElement(By.Id("btn-submit-review"));
            ScrollAndClick(submitBtn);

            // Assert
            var reviewsList = _wait.Until(d => d.FindElement(By.Id("reviews-list"))).Text;
            Assert.Contains("Тестувальник Selenium", reviewsList);
            Assert.Contains("Чудовий фільм, перевірено автотестом!", reviewsList);
        }
    }
}
