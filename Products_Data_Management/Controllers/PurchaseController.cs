using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Products_Data_Management.Controllers
{
    public class PurchaseController : Controller
    {
        Product_Management_SystemEntities db = new Product_Management_SystemEntities();
        // GET: Purchase
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult DisplayPurchase()
        {
            List<Purchase> lst = db.Purchases.OrderByDescending(x => x.Id).ToList();
            return View(lst);
        }

        [HttpGet]
        public ActionResult PurchaseProduct()
        {
            List<string> lst = db.Products.Select(x => x.Product_Name).ToList();
            ViewBag.ProductName = new SelectList(lst);
            return View();
        }

        [HttpPost]
        public ActionResult PurchaseProduct(Purchase pur)
        {
            db.Purchases.Add(pur);
            db.SaveChanges();
            return RedirectToAction("DisplayPurchase");
        }

        [HttpGet]
        public ActionResult UpdatePurchasedProduct(int id)
        {
            Purchase pur = db.Purchases.Where(x => x.Id == id).FirstOrDefault();
            List<string> lst = db.Products.Select(x => x.Product_Name).ToList();
            ViewBag.ProductName = new SelectList(lst);
            return View(pur);
        }

        [HttpPost]
        public ActionResult UpdatePurchasedProduct(int id, Purchase pur)
        {
            Purchase pd = db.Purchases.Where(x => x.Id == id).FirstOrDefault();
            pd.Purchase_Prod = pur.Purchase_Prod;
            pd.Purchase_Quantity = pur.Purchase_Quantity;
            pd.Purchase_date = pur.Purchase_date;
            db.SaveChanges();
            return RedirectToAction("DisplayPurchase");
        }

        [HttpGet]
        public ActionResult PurchasedDetails(int id)
        {
            Purchase p = db.Purchases.Where(x => x.Id == id).SingleOrDefault();
            return View(p);
        }



        [HttpGet]
        public ActionResult DeletePurchasedProduct(int id)
        {
            Purchase pd = db.Purchases.Where(x => x.Id == id).SingleOrDefault();
            return View(pd);
        }


        [HttpPost]
        public ActionResult DeletePurchasedProduct(int id, Purchase per)
        {
            Purchase pd = db.Purchases.Where(x => x.Id == id).SingleOrDefault();
            db.Purchases.Remove(pd);
            db.SaveChanges();
            return RedirectToAction("DisplayPurchase");
        }


        

    }
}