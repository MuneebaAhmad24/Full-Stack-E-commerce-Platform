using System.Collections.Generic;

namespace ClothingStore.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public List<AdminUserViewModel> Users { get; set; }
        public List<Product> Products { get; set; }
        public List<Order> Orders { get; set; }
    }
}
