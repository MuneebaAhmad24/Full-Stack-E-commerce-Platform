using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClothingStore.Models.ViewModels
{
    public class CheckoutViewModel
    {
        // Customer Information
        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string PhoneNumber { get; set; }

        // Shipping Address
        [Required(ErrorMessage = "Shipping address is required")]
        public string ShippingAddress { get; set; }

        // Order Details
        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();
        public decimal Subtotal { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TotalAmount => Subtotal + ShippingCost;

        // Payment
        [Required(ErrorMessage = "Please select a payment method")]
        public string PaymentMethod { get; set; }

        public string OrderNotes { get; set; }

        // Terms
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms and conditions")]
        public bool AcceptTerms { get; set; }
    }
}