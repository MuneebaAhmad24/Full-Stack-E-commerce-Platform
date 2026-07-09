using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ClothingStore.Models.ViewModels;

namespace ClothingStore.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private Entities db = new Entities();

        // GET: Cart
        public ActionResult Index()
        {
            var currentUserId = User.Identity.GetUserId();
            var cart = GetOrCreateCart(currentUserId);

            var viewModel = new CartViewModel
            {
                Items = cart.CartItems.Select(ci => new CartItemViewModel
                {
                    CartItemID = ci.CartItemID,
                    CartID = ci.CartID,
                    ProductID = ci.ProductID,
                    ProductName = ci.Product.Name,
                    Description = ci.Product.Description,
                    Price = ci.Product.Price,
                    Quantity = ci.Quantity,
                    ImageUrl = ci.Product.ImageUrl,
                    StockQuantity = ci.Product.StockQuantity,
                    DateAdded = ci.DateAdded
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: Cart/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddToCart(AddToCartViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var currentUserId = User.Identity.GetUserId();
                var cart = GetOrCreateCart(currentUserId);
                var product = db.Products.Find(viewModel.ProductID);

                if (product == null || !product.IsAvailable)
                {
                    TempData["ErrorMessage"] = "Product not found or unavailable.";
                    return RedirectToAction("Index", "Products");
                }

                if (viewModel.Quantity > product.StockQuantity)
                {
                    TempData["ErrorMessage"] = $"Sorry, only {product.StockQuantity} units are available in stock.";
                    return RedirectToAction("Details", "Products", new { id = viewModel.ProductID });
                }

                var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductID == viewModel.ProductID);

                if (existingCartItem != null)
                {
                    // Update quantity if item already exists in cart
                    var newQuantity = existingCartItem.Quantity + viewModel.Quantity;
                    if (newQuantity > product.StockQuantity)
                    {
                        TempData["ErrorMessage"] = $"Cannot add more than available stock. You already have {existingCartItem.Quantity} in cart.";
                        return RedirectToAction("Details", "Products", new { id = viewModel.ProductID });
                    }
                    existingCartItem.Quantity = newQuantity;
                    existingCartItem.DateAdded = DateTime.Now;
                }
                else
                {
                    // Add new item to cart
                    var cartItem = new CartItem
                    {
                        CartID = cart.CartID,
                        ProductID = viewModel.ProductID,
                        Quantity = viewModel.Quantity,
                        DateAdded = DateTime.Now
                    };
                    db.CartItems.Add(cartItem);
                }

                db.SaveChanges();
                TempData["SuccessMessage"] = $"{product.Name} added to cart successfully!";
            }

            return RedirectToAction("Index", "Products");
        }

        // POST: Cart/AddToCartFromDetails
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddToCartFromDetails(int productId, int quantity)
        {
            var viewModel = new AddToCartViewModel
            {
                ProductID = productId,
                Quantity = quantity
            };

            return AddToCart(viewModel);
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateQuantity(int cartItemId, int change)
        {
            var cartItem = db.CartItems.Include(ci => ci.Product)
                                       .FirstOrDefault(ci => ci.CartItemID == cartItemId);

            if (cartItem == null)
            {
                TempData["ErrorMessage"] = "Cart item not found.";
                return RedirectToAction("Index");
            }

            var currentUserId = User.Identity.GetUserId();
            if (cartItem.Cart.UserID != currentUserId)
            {
                TempData["ErrorMessage"] = "Unauthorized access.";
                return RedirectToAction("Index");
            }

            int newQuantity = cartItem.Quantity + change;
            if (newQuantity < 1) newQuantity = 1; // Minimum 1
            if (newQuantity > cartItem.Product.StockQuantity)
                newQuantity = cartItem.Product.StockQuantity; // Max stock

            cartItem.Quantity = newQuantity;
            db.SaveChanges();

            return RedirectToAction("Index"); // reload page
        }


        // POST: Cart/RemoveFromCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveFromCart(int cartItemId)
        {
            var cartItem = db.CartItems.Find(cartItemId);

            if (cartItem != null)
            {
                var currentUserId = User.Identity.GetUserId();
                if (cartItem.Cart.UserID != currentUserId)
                {
                    TempData["ErrorMessage"] = "Unauthorized access.";
                    return RedirectToAction("Index");
                }

                db.CartItems.Remove(cartItem);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Item removed from cart successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Cart item not found.";
            }

            return RedirectToAction("Index");
        }

        // POST: Cart/ClearCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearCart()
        {
            var currentUserId = User.Identity.GetUserId();
            var cart = db.Carts.Include(c => c.CartItems)
                              .FirstOrDefault(c => c.UserID == currentUserId);

            if (cart != null && cart.CartItems.Any())
            {
                db.CartItems.RemoveRange(cart.CartItems);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Cart cleared successfully.";
            }
            else
            {
                TempData["InfoMessage"] = "Your cart is already empty.";
            }

            return RedirectToAction("Index");
        }

        // GET: Cart/GetCartCount (for navbar)
        [ChildActionOnly]
        public ActionResult GetCartCount()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Content("0");
            }

            var currentUserId = User.Identity.GetUserId();
            var cart = db.Carts.Include(c => c.CartItems)
                              .FirstOrDefault(c => c.UserID == currentUserId);

            var itemCount = cart?.CartItems.Sum(ci => ci.Quantity) ?? 0;
            return Content(itemCount.ToString());
        }

        // GET: Cart/GetCartTotal (for navbar)
        [ChildActionOnly]
        public ActionResult GetCartTotal()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Content("0.00");
            }

            var currentUserId = User.Identity.GetUserId();
            var cart = db.Carts.Include(c => c.CartItems.Select(ci => ci.Product))
                              .FirstOrDefault(c => c.UserID == currentUserId);

            var total = cart?.CartItems.Sum(ci => ci.Quantity * ci.Product.Price) ?? 0;
            return Content(total.ToString("F2"));
        }

        // GET: Cart/GetCartSummary (for sidebar/mini-cart)
        [ChildActionOnly]
        public ActionResult GetCartSummary()
        {
            if (!User.Identity.IsAuthenticated)
            {
                // Return empty cart structure for theme
                return PartialView("_CartSummary", new CartViewModel());
            }

            var currentUserId = User.Identity.GetUserId();
            var cart = GetOrCreateCart(currentUserId);

            var viewModel = new CartViewModel
            {
                Items = cart.CartItems.Select(ci => new CartItemViewModel
                {
                    CartItemID = ci.CartItemID,
                    CartID = ci.CartID,
                    ProductID = ci.ProductID,
                    ProductName = ci.Product.Name,
                    Price = ci.Product.Price,
                    Quantity = ci.Quantity,
                    ImageUrl = ci.Product.ImageUrl,
                    StockQuantity = ci.Product.StockQuantity
                }).ToList()
            };

            return PartialView("_CartSummary", viewModel);
        }

        // Helper method to get or create cart for user
        private Cart GetOrCreateCart(string userId)
        {
            var cart = db.Carts.Include(c => c.CartItems.Select(ci => ci.Product))
                              .FirstOrDefault(c => c.UserID == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserID = userId,
                    CreatedDate = DateTime.Now
                };
                db.Carts.Add(cart);
                db.SaveChanges();
            }

            return cart;
        }
       

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}