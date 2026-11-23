using System.ComponentModel.DataAnnotations;

namespace Cinema.Models;

public class Movie
{
    public int Id { get; set; }

    [Display(Name = "Titre")]
    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Le titre doit contenir entre {2} et {1} caractères.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Genre")]
    public Guid GenreId { get; set; }
    public Genre? Genre { get; set; }

    public bool IsAvailable { get; set; } = true;

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];
}
