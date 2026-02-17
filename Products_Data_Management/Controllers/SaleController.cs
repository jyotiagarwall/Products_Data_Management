using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Products_Data_Management.Controllers
{
    public class SaleController : Controller
    {

        Product_Management_SystemEntities db = new Product_Management_SystemEntities();
        // GET: Sale
        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public ActionResult DisplaySales()
        {
            List<Sale> sd = db.Sales.OrderByDescending(x => x.Id).ToList();
            return View(sd);

        }

       
        [HttpGet]

        public ActionResult SaleProduct()
        {
            List<string> lst = db.Products.Select(x => x.Product_Name).ToList();
            ViewBag.ProductName = new SelectList(lst);
            return View();
        }

        [HttpPost]
        public ActionResult SaleProduct(Sale s)
        {
            db.Sales.Add(s);
            db.SaveChanges();
            return RedirectToAction("DisplaySales");
        }


        [HttpGet]
        public ActionResult Edit(int id)
        {
           Sale s= db.Sales.Where(x => x.Id == id).FirstOrDefault();
            List<string> lst = db.Products.Select(x => x.Product_Name).ToList();
            ViewBag.ProductName = new SelectList(lst);

            return View(s);
        }

        [HttpPost]
        public ActionResult Edit(int id, Sale S)
        {
            Sale s = db.Sales.Where(x => x.Id == id).FirstOrDefault();
            s.Sale_Prod = S.Sale_Prod;
            s.Sale_Quantity = S.Sale_Quantity;
            s.Sale_date = S.Sale_date;

            db.SaveChanges();
            return RedirectToAction("DisplaySales");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            Sale s = db.Sales.Where(x => x.Id == id).SingleOrDefault();
            return View(s);
        }



        [HttpGet]
        public ActionResult Delete(int id)
        {
            Sale s = db.Sales.Where(x => x.Id == id).SingleOrDefault();
            return View(s);
        }


        [HttpPost]
        public ActionResult Delete(int id, Sale S)
        {
            Sale s = db.Sales.Where(x => x.Id == id).SingleOrDefault();
            db.Sales.Remove(s);
            db.SaveChanges();
            return RedirectToAction("DisplaySales");
        }


    }
}