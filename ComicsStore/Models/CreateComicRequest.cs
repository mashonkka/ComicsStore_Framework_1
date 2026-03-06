using System.ComponentModel.DataAnnotations;

namespace ComicsStore.Models;

public class CreateComicRequest
{
    [Required(ErrorMessage = "Название комикса обязательно")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Название должно быть от 1 до 200 символов")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Автор обязателен")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Имя автора должно быть от 2 до 150 символов")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Художник обязателен")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Имя художника должно быть от 2 до 150 символов")]
    public string Artist { get; set; } = string.Empty;

    [Required(ErrorMessage = "Издатель обязателен")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Название издателя должно быть от 2 до 150 символов")]
    public string Publisher { get; set; } = string.Empty;

    [Range(1800, 2100, ErrorMessage = "Год издания должен быть между 1800 и 2100")]
    public int Year { get; set; }

    [Range(0, 100000, ErrorMessage = "Цена не может быть отрицательной или превышать 100 000")]
    public decimal Price { get; set; }
}
