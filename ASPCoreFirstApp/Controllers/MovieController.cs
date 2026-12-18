using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

public class MovieController : Controller
{
    public IActionResult Index()
    {
        Movie movie = new Movie { Id = 1, Name = "Movie 1" };
        List<Movie> movies = new List<Movie>()
        {
            new Movie { Id = 2, Name = "Movie 2" },
            new Movie { Id = 3, Name = "Movie 3" },
            new Movie { Id = 4, Name = "Movie 4" },
        };
        return View(movies);
    }

    public IActionResult Edit(int id)
    {
        return Content("Test Id " + id);
    }

    public IActionResult ByRelease(int year, int? month)
    {
        if (month is null)
            return Content("Films sortis en " + year);
        return Content("Films sortis en " + month + "/" + year);
    }
}
