using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.ViewModels;

public class MovieCustomerViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Customer> Customers { get; set; } = new();
}
