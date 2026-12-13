using System.ComponentModel.DataAnnotations;

namespace OnlineCinema.Web.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть назву фільму")]
        [StringLength(120, MinimumLength = 1, ErrorMessage = "Назва має містити від 1 до 120 символів")]
        [Display(Name = "Назва фільму")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Додайте опис сюжету")]
        [StringLength(1000, ErrorMessage = "Опис не може перевищувати 1000 символів")]
        [Display(Name = "Опис")]
        public string Description { get; set; } = string.Empty;

        [Range(1895, 2026, ErrorMessage = "Рік випуску має бути в межах від 1895 до 2026")]
        [Display(Name = "Рік випуску")]
        public int ReleaseYear { get; set; }

        [Range(1, 600, ErrorMessage = "Тривалість має бути від 1 до 600 хвилин")]
        [Display(Name = "Тривалість (хв)")]
        public int DurationMinutes { get; set; }

        [Display(Name = "Посилання на постер (URL)")]
        [Url(ErrorMessage = "Введіть коректну URL-адресу")]
        public string? PosterUrl { get; set; }

        [Required(ErrorMessage = "Оберіть жанр")]
        [Display(Name = "Жанр")]
        public int GenreId { get; set; }

        public Genre? Genre { get; set; }

        // Навігаційна властивість (один фільм -> багато відгуків)
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}