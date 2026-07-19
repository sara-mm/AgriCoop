using AgriCoop.Models;

namespace AgriCoop.ViewModels
{
    public class StoreViewModel
    {
        public List<Product> Products { get; set; } = new();

        public List<Service> Services { get; set; } = new();
    }
}