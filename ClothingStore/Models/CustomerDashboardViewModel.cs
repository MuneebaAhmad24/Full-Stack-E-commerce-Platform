using System.Collections.Generic;
using ClothingStore.Models.ViewModels;

namespace ClothingStore.Models
{
    public class CustomerDashboardViewModel
    {
        public List<OrderViewModel> Orders { get; set; } = new List<OrderViewModel>();
        public IEnumerable<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
    }
}
