using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

public class MovieController : Controller
{
    [HttpGet("movie")]
    [HttpGet("movie/index")]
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

    [HttpGet("movie/edit/{id:int}")]
    public IActionResult Edit(int id)
    {
        return Content("Test Id " + id);
    }

    [HttpGet("movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int year, int? month)
    {
        if (month is null)
            return Content("Films sortis en " + year);
        return Content("Films sortis en " + month + "/" + year);
    }
}
