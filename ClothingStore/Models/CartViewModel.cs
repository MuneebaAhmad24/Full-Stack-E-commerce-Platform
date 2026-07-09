using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq; // ✅ REQUIRED for Sum(), Any()

namespace ClothingStore.Models.ViewModels
{
    public class CartItemViewModel
    {
        public int CartItemID { get; set; }
        public int CartID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
        public string ImageUrl { get; set; }
        public int StockQuantity { get; set; }
        public DateTime DateAdded { get; set; }
    }

    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();
        public decimal TotalAmount => Items.Sum(item => item.Subtotal);
        public int TotalItems => Items.Sum(item => item.Quantity);
        public bool IsEmpty => !Items.Any();
    }

    public class AddToCartViewModel
    {
        [Required]
        public int ProductID { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }

        // For display purposes
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int StockQuantity { get; set; }
    }

    public class UpdateCartQuantityViewModel
    {
        public int CartItemID { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }
    }
}
