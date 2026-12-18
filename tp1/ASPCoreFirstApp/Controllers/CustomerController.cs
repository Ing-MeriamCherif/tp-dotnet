using ASPCoreFirstApp.Data;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

public class CustomerController : Controller
{
    public IActionResult CustomerDetails(int id)
    {
        var customer = CinemaData.Customers.FirstOrDefault(c => c.Id == id);
        if (customer is null)
            return Content("Client introuvable");
        return Content(customer.Name!);
    }
}
