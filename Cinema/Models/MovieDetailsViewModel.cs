using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cinema.Models;

public class MovieDetailsViewModel
{
    public required Movie Movie { get; init; }
    public IReadOnlyList<Review> Reviews { get; init; } = [];
    public double? AverageRating { get; init; }
    public IEnumerable<SelectListItem> Customers { get; init; } = [];
    public ReviewInput NewReview { get; init; } = new();
}
