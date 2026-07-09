using ClothingStore.Models;
using ClothingStore.Models.ViewModels;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;           // <-- required for Any(), Sum(), Select(), etc.
using System.Net;
using System.Web.Mvc;

namespace ClothingStore.Controllers

{
    [Authorize]
    public class OrdersController : Controller
    {
        private Entities db = new Entities();

        // GET: Orders/Checkout
        public ActionResult Checkout()
        {
            var currentUserId = User.Identity.GetUserId();
            var cart = db.Carts
                         .Include(c => c.CartItems.Select(ci => ci.Product))
                         .FirstOrDefault(c => c.UserID == currentUserId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty. Please add items to your cart before checkout.";
                return RedirectToAction("Index", "Cart");
            }

            var viewModel = new CheckoutViewModel
            {
                CartItems = cart.CartItems.Select(ci => new CartItemViewModel
                {
                    ProductID = ci.ProductID,
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    Price = ci.Product.Price,
                    ImageUrl = ci.Product.ImageUrl
                }).ToList(),

                // subtotal computed from EF cart items:
                Subtotal = cart.CartItems.Sum(ci => ci.Quantity * ci.Product.Price),
                ShippingCost = 0,
                PaymentMethod = "CashOnDelivery"
            };

            var user = db.AspNetUsers.Find(currentUserId);
            if (user != null)
            {
                viewModel.Email = user.Email;
            }

            return View(viewModel);
        }

        // POST: Orders/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var currentUserId = User.Identity.GetUserId();
                var cart = db.Carts.Include(c => c.CartItems.Select(ci => ci.Product))
                                  .FirstOrDefault(c => c.UserID == currentUserId);

                if (cart == null || !cart.CartItems.Any())
                {
                    TempData["ErrorMessage"] = "Your cart is empty.";
                    return RedirectToAction("Index", "Cart");
                }

                foreach (var cartItem in cart.CartItems)
                {
                    if (cartItem.Quantity > cartItem.Product.StockQuantity)
                    {
                        TempData["ErrorMessage"] = $"Sorry, only {cartItem.Product.StockQuantity} units of {cartItem.Product.Name} are available.";
                        return RedirectToAction("Index", "Cart");
                    }
                }

                var order = new Order
                {
                    UserID = currentUserId,
                    OrderDate = DateTime.Now,
                    TotalAmount = cart.CartItems.Sum(ci => ci.Quantity * ci.Product.Price),
                    Status = "Pending",
                    ShippingAddress = viewModel.ShippingAddress,
                    PhoneNumber = viewModel.PhoneNumber,
                    PaymentMethod = viewModel.PaymentMethod,
                    TrackingNumber = GenerateTrackingNumber()
                };

                db.Orders.Add(order);
                db.SaveChanges();

                foreach (var cartItem in cart.CartItems.ToList())
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderID = order.OrderID,
                        ProductID = cartItem.ProductID,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Product.Price
                    };

                    db.OrderDetails.Add(orderDetail);

                    var product = db.Products.Find(cartItem.ProductID);
                    product.StockQuantity -= cartItem.Quantity;
                }

                db.CartItems.RemoveRange(cart.CartItems.ToList());
                db.Carts.Remove(cart);
                db.SaveChanges();

                TempData["SuccessMessage"] = $"Order placed successfully! Your order ID is: {order.OrderID}";
                return RedirectToAction("Confirmation", new { id = order.OrderID });

            }

            // ModelState invalid -> repopulate cart info to show on Checkout page
            var currentUserIdReload = User.Identity.GetUserId();
            var cartReload = db.Carts.Include(c => c.CartItems.Select(ci => ci.Product))
                                    .FirstOrDefault(c => c.UserID == currentUserIdReload);

            if (cartReload != null)
            {
                // project EF cart items into view model list:
                viewModel.CartItems = cartReload.CartItems.Select(ci => new CartItemViewModel
                {
                    ProductID = ci.ProductID,
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    Price = ci.Product.Price,
                    ImageUrl = ci.Product.ImageUrl
                }).ToList();

                // compute subtotal from the viewModel list:
                viewModel.Subtotal = viewModel.CartItems.Sum(ci => ci.Quantity * ci.Price);
                viewModel.ShippingCost = 0;
            }

            return View(viewModel);
        }

        // rest of controller (OrderHistory, OrderDetails, etc.)...
        // (unchanged except ensure System.Linq is present at top)
        // ADD THESE METHODS TO YOUR EXISTING ORDERS CONTROLLER:

        // GET: Orders/Confirmation/5
        public ActionResult Confirmation(int? id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return RedirectToAction("OrderHistory");
            }

            var currentUserId = User.Identity.GetUserId();
            var order = db.Orders.Include(o => o.OrderDetails.Select(od => od.Product))
                                 .FirstOrDefault(o => o.OrderID == id && o.UserID == currentUserId);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("OrderHistory");
            }

           


        var viewModel = new OrderViewModel
            {
                OrderID = order.OrderID,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                PhoneNumber = order.PhoneNumber,
                PaymentMethod = order.PaymentMethod,
                TrackingNumber = order.TrackingNumber,
                OrderDetails = order.OrderDetails.Select(od => new OrderDetailViewModel
                {
                    ProductID = od.ProductID,
                    ProductName = od.Product.Name,
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    Discount = od.Discount, // if you have discount in DB
                    ImageUrl = od.Product.ImageUrl
                }).ToList()
            };

            return View(viewModel);
        }


        // GET: Orders/OrderDetails/5
        public ActionResult OrderDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var currentUserId = User.Identity.GetUserId();
            var order = db.Orders.Include(o => o.OrderDetails.Select(od => od.Product))
                                .FirstOrDefault(o => o.OrderID == id && o.UserID == currentUserId);

            if (order == null)
            {
                return HttpNotFound();
            }

            var viewModel = new OrderViewModel
            {
                OrderID = order.OrderID,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                PhoneNumber = order.PhoneNumber,
                PaymentMethod = order.PaymentMethod,
                TrackingNumber = order.TrackingNumber,
                OrderDetails = order.OrderDetails.Select(od => new OrderDetailViewModel
                {
                    ProductID = od.ProductID,
                    ProductName = od.Product.Name,
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    ImageUrl = od.Product.ImageUrl
                }).ToList()
            };

            return View(viewModel);
        }

        // GET: Orders/OrderHistory
        public ActionResult OrderHistory()
        {
            var currentUserId = User.Identity.GetUserId();
            var orders = db.Orders.Include(o => o.OrderDetails.Select(od => od.Product))
                                 .Where(o => o.UserID == currentUserId)
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToList();

            var viewModel = new OrderHistoryViewModel
            {
                CurrentUserId = currentUserId,
                Orders = orders.Select(o => new OrderViewModel
                {
                    OrderID = o.OrderID,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    ShippingAddress = o.ShippingAddress,
                    PhoneNumber = o.PhoneNumber,
                    PaymentMethod = o.PaymentMethod,
                    TrackingNumber = o.TrackingNumber,
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailViewModel
                    {
                        ProductID = od.ProductID,
                        ProductName = od.Product.Name,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        ImageUrl = od.Product.ImageUrl
                    }).ToList()
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: Orders/CancelOrder/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelOrder(int id)
        {
            var currentUserId = User.Identity.GetUserId();
            var order = db.Orders.Include(o => o.OrderDetails)
                                .FirstOrDefault(o => o.OrderID == id && o.UserID == currentUserId);

            if (order == null)
            {
                return HttpNotFound();
            }

            if (order.Status == "Pending" || order.Status == "Processing")
            {
                // Restore product stock
                foreach (var orderDetail in order.OrderDetails)
                {
                    var product = db.Products.Find(orderDetail.ProductID);
                    product.StockQuantity += orderDetail.Quantity;
                }

                order.Status = "Cancelled";
                db.SaveChanges();

                TempData["SuccessMessage"] = "Order cancelled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "This order cannot be cancelled.";
            }

            return RedirectToAction("OrderHistory");
        }
        private string GenerateTrackingNumber()
        {
            return "TRK" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(1000, 9999);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
