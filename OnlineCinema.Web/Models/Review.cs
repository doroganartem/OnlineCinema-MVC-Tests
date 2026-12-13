using System.ComponentModel.DataAnnotations;

namespace OnlineCinema.Web.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть ваше ім'я")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Ім'я має містити від 2 до 60 символів")]
        [Display(Name = "Автор")]
        public string AuthorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Напишіть текст відгуку")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Відгук має містити від 5 до 500 символів")]
        [Display(Name = "Коментар")]
        public string Comment { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Оцінка має бути від 1 до 10")]
        [Display(Name = "Оцінка (1-10)")]
        public int Rating { get; set; }

        [Display(Name = "Дата публікації")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
    }
}
