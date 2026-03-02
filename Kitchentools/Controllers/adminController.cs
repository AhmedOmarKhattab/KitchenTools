using Kitchentools.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kitchentools.Controllers
{
    public class adminController : Controller
    {
        KitchenDatabaseEntities db = new KitchenDatabaseEntities();
        // GET: admin
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult adddepartment(string mess="")
        {
            departmentList b = new departmentList();
            b.mess = mess;
            return View(b);
        }
        [HttpPost]
        public ActionResult adddepartment(departmentList d)
        {
            Table n = new Table();
            n.department = d.department;
            db.Table.Add(n);
            db.SaveChanges();
            return RedirectToAction("adddepartment",new{ mess="تم اضافة القسم بنجاح"});
        }
        public ActionResult storedata()
        {
            var list = db.stors.OrderByDescending(x => x.Id).ToList();

            return View(list);
        }
        public ActionResult store(int? id)
        {

            stors ad = new stors();

           
            if (id != null)
            {
                stors p = db.stors.Where(x => x.Id == id).SingleOrDefault();
                ad.storeName = p.storeName;
                ad.Id = p.Id;
                ad.city = p.city;
                ad.government = p.government;

                ad.storeAdress = p.storeAdress;
                p.Id = p.Id;
                ad.storePhone = p.storePhone;
                ad.ModerName = p.ModerName;
                ad.password = p.password;
                return View(ad);

            

            }
            else
            {
                return View(ad);

            }
        }
        [HttpPost]
        public ActionResult store(stors stors)
        {
            if (stors.Id != 0)
            {
                using (KitchenDatabaseEntities dp = new KitchenDatabaseEntities())
                {
                    db.Entry(stors).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                return RedirectToAction("storedata");

            }
            else
            {
                stors p = new stors();
                if (db.stors.Where(x => x.storeName == stors.storeName).FirstOrDefault() != null)
                {
                    // ViewBag.Message("تم اضافة هذا المنتج من قبل");
                    return RedirectToAction("store");
                }
                else
                {
                    p.storeName = stors.storeName;
                    p.city = stors.city;
                    p.government = stors.government;

                    p.storeAdress = stors.storeAdress;

                    p.password = stors.password;
                    p.ModerName = stors.ModerName;
                    p.storePhone = stors.storePhone;
                    db.stors.Add(p);
                    db.SaveChanges();
                    return RedirectToAction("storedata");
                }
            }
        }
        public ActionResult Deletestore(int id, FormCollection collection)
        {
            using (KitchenDatabaseEntities dbmodel = new KitchenDatabaseEntities())
            {
                stors m = dbmodel.stors.Where(x => x.Id == id).FirstOrDefault();
                dbmodel.stors.Remove(m);
                dbmodel.SaveChanges();

            }
            Response.Write("<script>alert('is deleted'); </script>");

            return RedirectToAction("storedata");
        }
    }
}