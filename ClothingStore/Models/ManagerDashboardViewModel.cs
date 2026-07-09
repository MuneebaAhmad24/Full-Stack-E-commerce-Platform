using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClothingStore.Models
{
    public class ManagerDashboardViewModel
    {
        public List<Product> Products { get; set; }
        public List<Order> Orders { get; set; }
    }
}