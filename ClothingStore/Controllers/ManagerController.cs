using ClothingStore;
using ClothingStore.Models;
using ClothingStore.Models.ViewModels;
using System.Linq;
using System.Web.Mvc;

namespace ClothingStore.Controllers
{
    [Authorize(Roles = "Manager")]

    public class ManagerController : Controller
    {
        private Entities db = new Entities(); // Use your DB-first context

        // Manager Dashboard: View products and orders
        public ActionResult Dashboard()
        {
            var model = new ManagerDashboardViewModel
            {
                Products = db.Products.ToList(),
                Orders = db.Orders.ToList()
            };
            return View(model);
        }

        // GET: Manager/EditProduct/5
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

        // POST: Manager/EditProduct/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("EditProduct")]
        public ActionResult EditProductPost(ProductCreateEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = db.Products.Find(model.ProductID);
                if (product == null)
                    return HttpNotFound();

                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.StockQuantity = model.StockQuantity;
                product.ImageUrl = model.ImageUrl;
                product.IsAvailable = model.IsAvailable;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Product updated successfully!";
                return RedirectToAction("Dashboard");
            }

            return View(model);
        }
    }
}