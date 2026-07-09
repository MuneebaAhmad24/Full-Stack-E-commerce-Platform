using ClothingStore.Models;
using ClothingStore.Models.ViewModels;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ClothingStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private Entities db = new Entities();

        // Admin Dashboard: Show all users with their roles
        public ActionResult Dashboard()
        {
            var users = db.AspNetUsers.Include("AspNetRoles").ToList();
            var products = db.Products.ToList();
            var orders = db.Orders.ToList();

            var model = new AdminDashboardViewModel
            {
                Users = users.Select(u => new AdminUserViewModel
                {
                    UserId = u.Id,
                    Email = u.Email,
                    Roles = u.AspNetRoles.Select(r => r.Name).ToList()
                }).ToList(),
                Products = products,
                Orders = orders
            };
            ViewBag.TotalUsers = users.Count;
            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalOrders = orders.Count;
            ViewBag.PendingOrders = orders.Count(o => o.Status == "Pending");

            return View(model);
        }


        // GET: Edit User Roles
        public ActionResult EditRoles(string userId)
        {
            if (userId == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var user = db.AspNetUsers.Find(userId);
            if (user == null) return HttpNotFound();

            var allRoles = db.AspNetRoles.Select(r => r.Name).ToList();

            var model = new EditRolesViewModel
            {
                UserId = user.Id,
                Email = user.Email,
                AllRoles = allRoles,
                SelectedRoles = user.AspNetRoles.Select(r => r.Name).ToList() // navigation property
            };

            return View(model);
        }

        // POST: Update Roles
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditRoles(EditRolesViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = db.AspNetUsers.Include("AspNetRoles").FirstOrDefault(u => u.Id == model.UserId);
            if (user == null) return HttpNotFound();

            // Clear existing roles
            user.AspNetRoles.Clear();

            // Add selected roles
            if (model.SelectedRoles != null)
            {
                foreach (var roleName in model.SelectedRoles)
                {
                    var role = db.AspNetRoles.FirstOrDefault(r => r.Name == roleName);
                    if (role != null)
                    {
                        user.AspNetRoles.Add(role);
                    }
                }
            }

            db.SaveChanges();
            TempData["SuccessMessage"] = "Roles updated successfully!";
            return RedirectToAction("Dashboard");
        }
        // GET: Admin/CreateProduct
        public ActionResult CreateProduct()
        {
            return View(new ProductCreateEditViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateProduct(ProductCreateEditViewModel model, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                string imagePath = null;

                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string folder = Server.MapPath("~/Content/img/categori/");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fileName = Path.GetFileName(ImageFile.FileName);
                    ImageFile.SaveAs(Path.Combine(folder, fileName));
                    imagePath = "~/Content/img/categori/" + fileName;
                }

                var product = new Product
                {
                    Name = model.Name,
                    Description = model.Description,
                    Price = model.Price,
                    StockQuantity = model.StockQuantity,
                    ImageUrl = imagePath,
                    IsAvailable = model.IsAvailable,
                    DateAdded = DateTime.Now   // ✅ Important!
                };

                db.Products.Add(product);
                db.SaveChanges();

                TempData["Success"] = "Product added successfully!";
                return RedirectToAction("Dashboard");
            }

            return View(model);
        }
        // GET: Admin/EditProduct/5
        // GET: Admin/EditProduct/5
        public ActionResult EditProduct(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            var model = new ProductCreateEditViewModel
            {
                ProductID = product.ProductID,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                IsAvailable = product.IsAvailable
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProduct(ProductCreateEditViewModel model, HttpPostedFileBase ImageFile)
        {
            if (!ModelState.IsValid)
                return View(model);

            var product = db.Products.FirstOrDefault(p => p.ProductID == model.ProductID);
            if (product == null)
                return HttpNotFound();

            // ✅ Handle image upload
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                string folder = Server.MapPath("~/Content/img/categori/");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Path.GetFileName(ImageFile.FileName);
                ImageFile.SaveAs(Path.Combine(folder, fileName));
                product.ImageUrl = "~/Content/img/categori/" + fileName;
            }

            // ✅ Update text fields
            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.StockQuantity = model.StockQuantity;
            product.IsAvailable = model.IsAvailable;

            db.Entry(product).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();

            TempData["SuccessMessage"] = "✅ Product updated successfully!";
            return RedirectToAction("Dashboard");
        }


        // GET: Admin/DeleteProduct/5
        public ActionResult DeleteProduct(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            db.Products.Remove(product);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateOrderStatus(int OrderID, string NewStatus)
        {
            var order = db.Orders.FirstOrDefault(o => o.OrderID == OrderID);
            if (order != null)
            {
                order.Status = NewStatus;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Order status updated successfully!";
            }
            return RedirectToAction("OrderDetails", new { id = OrderID });
        }

        // GET: Admin/OrderDetails/5
        public ActionResult OrderDetails(int id)
        {
            var order = db.Orders
                .Include("OrderDetails.Product")
                .FirstOrDefault(o => o.OrderID == id);

            if (order == null)
                return HttpNotFound();

            // Convert to ViewModel
            var viewModel = new ClothingStore.Models.ViewModels.OrderViewModel
            {
                OrderID = order.OrderID,
                UserID = order.UserID, 
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                ShippingAddress = order.ShippingAddress,
                PhoneNumber = order.PhoneNumber,
                PaymentMethod = order.PaymentMethod,
                TrackingNumber = order.TrackingNumber,

                // ✅ Include Order Details with Image
                OrderDetails = order.OrderDetails.Select(od => new ClothingStore.Models.ViewModels.OrderDetailViewModel
                {
                    ProductID = od.ProductID,
                    ProductName = od.Product?.Name,
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    Discount = od.Discount,
                    ImageUrl = od.Product?.ImageUrl // ✅ include product image
                }).ToList()
            };

            return View(viewModel);
        }

    }
}
