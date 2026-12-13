using System.ComponentModel.DataAnnotations;

namespace OnlineCinema.Web.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва жанру є обов'язковою")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Назва жанру має містити від 2 до 50 символів")]
        [Display(Name = "Назва жанру")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Опис не може перевищувати 250 символів")]
        [Display(Name = "Опис")]
        public string? Description { get; set; }


        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}