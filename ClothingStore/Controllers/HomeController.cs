using ClothingStore.Models.ViewModels;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ClothingStore.Controllers
{
    public class HomeController : Controller
    {
        private Entities db = new Entities();

        // GET: Home/Index

        public ActionResult Index()
        {
            // Get latest products (6 most recently added)
            var latestProducts = db.Products
                .Where(p => p.IsAvailable)
                .OrderByDescending(p => p.DateAdded)
                .Take(6)
                .Select(p => new ProductViewModel
                {
                    ProductID = p.ProductID,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    IsAvailable = p.IsAvailable,
                    DateAdded = p.DateAdded
                }).ToList();

            // Get featured products (you might want to add an IsFeatured field to your Product model)
            // For now, I'll use some available products as featured
            var featuredProducts = db.Products
                .Where(p => p.IsAvailable)
                .OrderBy(p => Guid.NewGuid()) // Random order for demo
                .Take(6)
                .Select(p => new ProductViewModel
                {
                    ProductID = p.ProductID,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    IsAvailable = p.IsAvailable,
                    DateAdded = p.DateAdded
                }).ToList();

            ViewBag.LatestProducts = latestProducts;
            ViewBag.FeaturedProducts = featuredProducts;

            return View();
        }
    

        // GET: Home/About
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        // GET: Home/Contact
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(string name, string email, string subject, string message)
        {
            if (ModelState.IsValid)
            {
                // Process the contact form (send email, save to database, etc.)
                // Add your contact form logic here

                ViewBag.Message = "Thank you for your message! We'll get back to you soon.";
                return View();
            }

            return View();
        }

        // GET: Home/Shop
        public ActionResult Shop()
        {
            return View();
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