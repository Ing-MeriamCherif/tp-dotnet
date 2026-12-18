using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Data;

public static class CinemaData
{
    public static readonly List<Movie> Movies = new()
    {
        new Movie { Id = 1, Name = "Inception", ImageUrl = "/images/inception.svg" },
        new Movie { Id = 2, Name = "The Matrix", ImageUrl = "/images/the-matrix.svg" },
        new Movie { Id = 3, Name = "Interstellar", ImageUrl = "/images/interstellar.svg" },
        new Movie { Id = 4, Name = "Blade Runner 2049", ImageUrl = "/images/blade-runner-2049.svg" },
    };

    public static readonly List<Customer> Customers = new()
    {
        new Customer { Id = 1, Name = "Amira Ben Salah" },
        new Customer { Id = 2, Name = "Youssef Trabelsi" },
        new Customer { Id = 3, Name = "Lina Gharbi" },
        new Customer { Id = 4, Name = "Omar Jaziri" },
    };

    public static readonly List<(int MovieId, int CustomerId)> Reservations = new()
    {
        (1, 1), (1, 2), (1, 4),
        (2, 3),
        (3, 1), (3, 3),
    };

    public static List<Customer> CustomersWhoReserved(int movieId) =>
        Reservations.Where(r => r.MovieId == movieId)
            .Join(Customers, r => r.CustomerId, c => c.Id, (r, c) => c)
            .ToList();
}
