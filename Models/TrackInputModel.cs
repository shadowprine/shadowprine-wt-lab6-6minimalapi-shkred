using System.ComponentModel.DataAnnotations;

namespace WtLab6Music.MinimalApi.Models;

// Id назначается сервером; клиент передаёт только изменяемые поля.
public class TrackInputModel
{
    [Required(ErrorMessage = "Укажите название трека.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 80 символов.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите исполнителя.")]
    [StringLength(80, ErrorMessage = "Имя исполнителя не должно превышать 80 символов.")]
    public string ArtistName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите альбом.")]
    [StringLength(80, ErrorMessage = "Название альбома не должно превышать 80 символов.")]
    public string AlbumTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите жанр.")]
    [StringLength(40, ErrorMessage = "Название жанра не должно превышать 40 символов.")]
    public string Genre { get; set; } = string.Empty;

    [Range(1, 3600, ErrorMessage = "Длительность должна быть от 1 до 3600 секунд.")]
    public int DurationSeconds { get; set; } = 180;

    [Range(1950, 2100, ErrorMessage = "Укажите корректный год выпуска.")]
    public int ReleaseYear { get; set; } = 2026;

    [Required(ErrorMessage = "Выберите тип записи.")]
    [StringLength(40, ErrorMessage = "Тип записи слишком длинный.")]
    public string TrackType { get; set; } = "Студийная запись";

    [Required(ErrorMessage = "Выберите обложку.")]
    [RegularExpression("^/images/covers/[a-z0-9-]+\\.svg$", ErrorMessage = "Укажите корректный путь к SVG-обложке.")]
    public string CoverImage { get; set; } = "/images/covers/default.svg";

    public bool IsAvailable { get; set; } = true;
}
