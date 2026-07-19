using AgriCoop.Models;

namespace AgriCoop.ViewModels
{
    public class MyRequestsViewModel
    {
        public List<Order> Orders { get; set; } = new();

        public List<Booking> Bookings { get; set; } = new();
    }
}