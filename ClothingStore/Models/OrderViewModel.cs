using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClothingStore.Models.ViewModels
{
    public class OrderDetailViewModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? Discount { get; set; }
        public decimal LineTotal => Quantity * (UnitPrice - (Discount ?? 0));
        public string ImageUrl { get; set; }

    }

    public class OrderViewModel
    {
        public int OrderID { get; set; }
        public string UserID { get; set; }

        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; }
        
        [Display(Name = "Total Amount")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal TotalAmount { get; set; }
        
        public string Status { get; set; }
        
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; }
        
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }
        
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }
        
        [Display(Name = "Tracking Number")]
        public string TrackingNumber { get; set; }
        
        public List<OrderDetailViewModel> OrderDetails { get; set; } = new List<OrderDetailViewModel>();
    }

    

    public class OrderHistoryViewModel
    {
        public List<OrderViewModel> Orders { get; set; } = new List<OrderViewModel>();
        public string CurrentUserId { get; set; }
    }
}