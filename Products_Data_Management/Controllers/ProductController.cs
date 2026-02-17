using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Products_Data_Management.Controllers
{
    public class ProductController : Controller
    {

        Product_Management_SystemEntities db = new Product_Management_SystemEntities();
        // GET: Product
        public ActionResult Product_Details()
        {
           List<Product> list = db.Products.OrderByDescending(x => x.Id).ToList();
            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Product prod)
        {

            db.Products.Add(prod);
            db.SaveChanges();
            return RedirectToAction("Product_Details");
        }


        [HttpGet]
        public ActionResult UpdateProduct(int id)
        {
            Product pd = db.Products.Where(x => x.Id == id).FirstOrDefault();

             return View(pd);
        }

        [HttpPost]
        public ActionResult UpdateProduct(int id, Product prod)
        {

            Product pd = db.Products.Where(x => x.Id == id).FirstOrDefault();
            pd.Product_Name = prod.Product_Name;
            pd.Product_Qunatity = prod.Product_Qunatity;
            db.SaveChanges();
            return RedirectToAction("Product_Details");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            Product pd = db.Products.Where(x => x.Id == id).FirstOrDefault();

            return View(pd);
        }

        [HttpGet]
        public ActionResult DeleteProduct(int id)
        {
            Product pd = db.Products.Where(x => x.Id == id).FirstOrDefault();

            return View(pd);
            
        }

        [HttpPost]
        public ActionResult DeleteProduct(int id, Product pro)
        {

            Product pd = db.Products.Where(x => x.Id == id).FirstOrDefault();
            pd.Product_Name = pro.Product_Name;
            pd.Product_Qunatity = pro.Product_Qunatity;

            db.Products.Remove(pd);
            db.SaveChanges();
            return RedirectToAction("Product_Details");

        }
    }
}