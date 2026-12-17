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

        [Fact]
        public void Complex1_CreateSearchOpenDetailsAndAddReview_WorkflowSucceeds()
        {
            string uniqueTitle = $"E2E Фільм {Guid.NewGuid().ToString().Substring(0, 5)}";

            _driver.Navigate().GoToUrl($"{BaseUrl}/Movies/Create");
            _wait.Until(d => d.FindElement(By.Id("input-title"))).SendKeys(uniqueTitle);

            var yearInput = _driver.FindElement(By.Id("input-year"));
            yearInput.Clear();
            yearInput.SendKeys("2025");

            var durationInput = _driver.FindElement(By.Id("input-duration"));
            durationInput.Clear();
            durationInput.SendKeys("125");

            _driver.FindElement(By.Id("input-description")).SendKeys("Комплексний сценарій: створення, пошук, деталі та відгук.");
            ScrollAndClick(_driver.FindElement(By.Id("btn-save-movie")));

            _wait.Until(d => d.Url.TrimEnd('/') == BaseUrl);
            var searchInput = _wait.Until(d => d.FindElement(By.Id("search-input")));
            searchInput.Clear();
            searchInput.SendKeys(uniqueTitle);
            ScrollAndClick(_driver.FindElement(By.Id("btn-search")));

            _wait.Until(d => d.Url.Contains("searchString="));
            Assert.Contains(uniqueTitle, _driver.PageSource);

            var detailsLink = _driver.FindElement(By.XPath($"//div[contains(@class,'movie-card') and contains(., '{uniqueTitle}')]//a[contains(@href, '/Movies/Details')]"));
            ScrollAndClick(detailsLink);
            _wait.Until(d => d.Url.Contains("/Movies/Details"));

            _wait.Until(d => d.FindElement(By.Id("review-author"))).SendKeys("Тестер E2E");
            var ratingInput = _driver.FindElement(By.Id("review-rating"));
            ratingInput.Clear();
            ratingInput.SendKeys("9");
            _driver.FindElement(By.Id("review-comment")).SendKeys("Чудовий тестовий фільм для комплексної перевірки!");

            var submitReviewBtn = _driver.FindElement(By.Id("btn-submit-review"));
            ScrollAndClick(submitReviewBtn);

            var reviewsList = _wait.Until(d => d.FindElement(By.Id("reviews-list"))).Text;
            Assert.Contains("Тестер E2E", reviewsList);
            Assert.Contains("Чудовий тестовий фільм для комплексної перевірки!", reviewsList);
        }

        [Fact]
        public void Complex2_CreateEditAndDeleteMovie_RemovesFromCatalog()
        {
            string suffix = Guid.NewGuid().ToString().Substring(0, 5);
            string originalTitle = $"ДляРед {suffix}";
            string updatedTitle = $"Оновлений {suffix}";

            _driver.Navigate().GoToUrl($"{BaseUrl}/Movies/Create");
            _wait.Until(d => d.FindElement(By.Id("input-title"))).SendKeys(originalTitle);
            _driver.FindElement(By.Id("input-year")).Clear();
            _driver.FindElement(By.Id("input-year")).SendKeys("2022");
            _driver.FindElement(By.Id("input-duration")).Clear();
            _driver.FindElement(By.Id("input-duration")).SendKeys("100");
            _driver.FindElement(By.Id("input-description")).SendKeys("Початковий опис для тесту редагування.");
            ScrollAndClick(_driver.FindElement(By.Id("btn-save-movie")));

            _wait.Until(d => d.Url.TrimEnd('/') == BaseUrl);
            Assert.Contains(originalTitle, _driver.PageSource);

            var editLink = _driver.FindElement(By.XPath($"//div[contains(@class,'movie-card') and contains(., '{originalTitle}')]//a[contains(@href, '/Movies/Edit')]"));
            ScrollAndClick(editLink);
            _wait.Until(d => d.Url.Contains("/Movies/Edit"));

            var titleInput = _wait.Until(d => d.FindElement(By.Name("Title")));
            titleInput.Clear();
            titleInput.SendKeys(updatedTitle);
            ScrollAndClick(_driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")));

            _wait.Until(d => d.Url.TrimEnd('/') == BaseUrl);
            Assert.Contains(updatedTitle, _driver.PageSource);

            var deleteLink = _driver.FindElement(By.XPath($"//div[contains(@class,'movie-card') and contains(., '{updatedTitle}')]//a[contains(@href, '/Movies/Delete')]"));
            ScrollAndClick(deleteLink);
            _wait.Until(d => d.Url.Contains("/Movies/Delete"));

            var confirmDeleteBtn = _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']"));
            ScrollAndClick(confirmDeleteBtn);

            _wait.Until(d => d.Url.TrimEnd('/') == BaseUrl);

            Assert.DoesNotContain(updatedTitle, _driver.PageSource);
        }

        [Fact]
        public void Complex3_CreateGenreAndNavigateBackToCatalog_Succeeds()
        {
            string genreName = $"Кіберпанк {Guid.NewGuid().ToString().Substring(0, 4)}";

            _driver.Navigate().GoToUrl(BaseUrl);
            var genresNav = _wait.Until(d => d.FindElement(By.LinkText("Жанри")));
            ScrollAndClick(genresNav);
            _wait.Until(d => d.Url.Contains("/Genres"));

            _driver.Navigate().GoToUrl($"{BaseUrl}/Genres/Create");
            _wait.Until(d => d.FindElement(By.Name("Name"))).SendKeys(genreName);
            var descField = _driver.FindElement(By.Name("Description"));
            descField.SendKeys("Жанр, створений під час комплексного UI-тесту.");
            ScrollAndClick(_driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")));

            _wait.Until(d => d.Url.Contains("/Genres"));
            Assert.Contains(genreName, _driver.PageSource);

            _driver.Navigate().GoToUrl(BaseUrl);
            _wait.Until(d => d.PageSource.Contains(genreName));
            Assert.Contains(genreName, _driver.PageSource);
        }

        [Fact]
        public void Complex4_InvalidCreateThenNavigateSearchAndOpenDetails_WorksCorrectly()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/Movies/Create");
            var saveBtn = _wait.Until(d => d.FindElement(By.Id("btn-save-movie")));
            ScrollAndClick(saveBtn);

            Assert.Contains("/Movies/Create", _driver.Url);

            var catalogNav = _driver.FindElement(By.LinkText("Каталог фільмів"));
            ScrollAndClick(catalogNav);
            _wait.Until(d => d.Url.TrimEnd('/') == BaseUrl);

            var searchInput = _wait.Until(d => d.FindElement(By.Id("search-input")));
            searchInput.Clear();
            searchInput.SendKeys("Інтерстеллар");
            ScrollAndClick(_driver.FindElement(By.Id("btn-search")));

            _wait.Until(d => d.Url.Contains("searchString="));

            var detailsBtn = _driver.FindElement(By.XPath("//div[contains(@class,'movie-card') and contains(., 'Інтерстеллар')]//a[contains(@href, '/Movies/Details')]"));
            ScrollAndClick(detailsBtn);
            _wait.Until(d => d.Url.Contains("/Movies/Details"));

            Assert.Contains("Інтерстеллар", _driver.PageSource);
        }
    }
}
