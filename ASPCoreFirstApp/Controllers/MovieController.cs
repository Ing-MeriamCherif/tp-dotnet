using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

public class MovieController : Controller
{
    [HttpGet("movie")]
    [HttpGet("movie/index")]
    public IActionResult Index()
    {
        return View(CinemaData.Movies);
    }

    [HttpGet("movie/details/{id:int}")]
    public IActionResult Details(int id)
    {
        var movie = CinemaData.Movies.FirstOrDefault(m => m.Id == id);
        if (movie is null)
            return NotFound();
        return View(movie);
    }

    [HttpGet("movie/{id:int}/customers")]
    public IActionResult MovieCustomers(int id)
    {
        var movie = CinemaData.Movies.FirstOrDefault(m => m.Id == id);
        if (movie is null)
            return NotFound();

        var viewModel = new MovieCustomerViewModel
        {
            Movie = movie,
            Customers = CinemaData.CustomersWhoReserved(id),
        };
        return View(viewModel);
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
