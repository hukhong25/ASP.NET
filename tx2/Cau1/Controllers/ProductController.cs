using Cau1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace Cau1.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            using (WineStoreContext db = new WineStoreContext())
            {
                var products = db.Products.Include(p => p.Category).ToList();
                return View(products);
            }
        }
        public ActionResult BestSelling()
        {
            using (WineStoreContext db = new WineStoreContext())
            {
                var products = db.Products
                                    .Include(p => p.Category)
                                    .OrderBy(p=>p.ProductID)
                                    .Take(5)
                                    .ToList();
                return PartialView("_BestSellingProducts", products);
            }
        }
        public ActionResult CategoryList()
        {
            using (WineStoreContext db = new WineStoreContext())
            {
                return PartialView("_Categories", db.Categories.ToList());
            }
        }
        public ActionResult Details(int iD)
        {
            using (WineStoreContext db = new WineStoreContext())
            {
                var product = db.Products
                                .Include(p => p.Category)
                                .SingleOrDefault(p => p.ProductID == iD);

                if (product == null)
                    return HttpNotFound();
                return View(product);
            }
        }
    }
}