using Kitchentools.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kitchentools.Controllers
{
    public class storeController : Controller
    {
        KitchenDatabaseEntities db = new KitchenDatabaseEntities();
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\KitchenDatabase.mdf;Integrated Security=True;MultipleActiveResultSets=True;Application Name=EntityFramework");

        // GET: store
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Home(string storename)
        {
            productsStors ad = new productsStors();
            ad.storename = storename;
            ad.productsviewmodel = db.Products.Where(x => x.storename == storename).Select(s => new productsviewmodel
            {

                Id = s.Id,
                ProductName = s.ProductName,
                ProductPrice = s.ProductPrice,
                quantity = s.quantity,
                cat = s.cat,
                image = s.image,



            }).OrderByDescending(x => x.Id).ToList();
            return View(ad);
        }
        public ActionResult Deleteproducts(int id, String storename, FormCollection collection)
        {
            using (KitchenDatabaseEntities dbmodel = new KitchenDatabaseEntities())
            {
                Products m = dbmodel.Products.Where(x => x.Id == id).FirstOrDefault();
                dbmodel.Products.Remove(m);
                dbmodel.SaveChanges();

            }
            Response.Write("<script>alert('is deleted'); </script>");

            return RedirectToAction("Home", new { storename = storename });
        }
        public ActionResult loginstore()
        {
            return View();
        }

        [HttpPost]
        public ActionResult loginstore(stors stors)
        {
            stors v = db.stors.Where(x => x.Id == stors.Id && x.password == stors.password).SingleOrDefault();
            if (v != null)
            {

                Session["ad_id"] = v.storeName.ToString();
                return RedirectToAction("Home", new { storename = Session["ad_id"] });

            }
            else
            {
                ViewBag.error = "Invalid username or password";


            }
            return View();

        }
        public string uploadimgfile(HttpPostedFileBase file)
        {
            Random r = new Random();
            string path = "-1";
            int random = r.Next();

            string extension = Path.GetExtension(file.FileName);


            path = Path.Combine(Server.MapPath("~/img"), random + Path.GetFileName(file.FileName));
            file.SaveAs(path);
            path = "~/img/" + random + Path.GetFileName(file.FileName);

            //    ViewBag.Message = "File uploaded successfully";




            return path;
        }
        public ActionResult addproducts(int? id, string storename)
        {

            Products ad = new Products();
            using (KitchenDatabaseEntities db = new KitchenDatabaseEntities())
            {
                ad.productcollection = db.Table.ToList<Table>();
            }
            ad.storename = storename;
            if (id != null)
            {
                Products p = db.Products.Where(x => x.Id == id).SingleOrDefault();
                ad.ProductName = p.ProductName;
                ad.ProductPrice = p.ProductPrice;
                ad.quantity = p.quantity;
                ad.image = p.image;
                ad.Id = p.Id;
                ad.cat = p.cat;
                ad.des = p.des;
                return View(ad);
            }
            else
            {
                return View(ad);

            }
        }
        [HttpPost]
        public ActionResult addproducts(Products products, HttpPostedFileBase imgfile)
        {
            if (products.Id != 0)
            {
                using (KitchenDatabaseEntities dp = new KitchenDatabaseEntities())
                {
                    db.Entry(products).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                return RedirectToAction("Home", new { storename = products.storename });

            }
            else
            {
                string path = uploadimgfile(imgfile);
                Products p = new Products();
                if (db.Products.Where(x => x.ProductName == products.ProductName&&x.storename==products.storename).FirstOrDefault() != null)
                {
                    // ViewBag.Message("تم اضافة هذا المنتج من قبل");
                    return RedirectToAction("addproducts", new { storename = products.storename });
                }
                else
                {
                    p.ProductName = products.ProductName;
                    p.ProductPrice = products.ProductPrice;
                    p.quantity = products.quantity;
                    p.storename = products.storename;
                    p.image = path;
                    p.des = products.des;
                    p.cat = products.cat;
                    db.Products.Add(p);
                    db.SaveChanges();
                    return RedirectToAction("Home", new { storename = products.storename });
                }

            }

        }

        public ActionResult myaccount(String storename)
        {
            stors ad = new stors();
            stors u = db.stors.Where(x => x.storeName == storename).SingleOrDefault();
            ad.storeName = u.storeName;
            ad.Id = u.Id;
            ad.city = u.city;
            ad.government = u.government;
            ad.storeAdress = u.storeAdress;
            ad.storePhone = u.storePhone;
            ad.ModerName = u.ModerName;
            ad.password = u.password;

            return View(ad);
        }
        [HttpPost]
        public ActionResult updateaccount(String storename, stors stors)
        {
            using (KitchenDatabaseEntities dp = new KitchenDatabaseEntities())
            {
                db.Entry(stors).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("myaccount", new { storename = storename });

        }
        public ActionResult userorders(string storename)
        {
            UserOrderModel ad = new UserOrderModel();
            ad.storename = storename;
            ad.orderModels = db.buying.Where(x => x.storename == storename&& x.finishfatwra !="true").Select(s => new orderModel
            {

                date = s.date,
                hour = s.hour,
                userphone = s.userphone,

            }).Distinct().ToList();
            return View(ad);

        }
        public ActionResult userorderdetails(int hour, String date, int userphone, String storename)
        {
            UserOrderModel ad = new UserOrderModel();
            users b = db.users.Where(x => x.user_Phone == userphone).SingleOrDefault();
            ad.user_name = b.user_name;
            ad.user_Phone = b.user_Phone;
            ad.adress = b.adress;
            ad.user_city = b.user_city;

            ad.storename = storename;
            ad.orderModels = db.buying.Where(x => x.finishfatwra == null && x.storename == storename && x.hour == hour && x.userphone == userphone && x.date == date).Select(s => new orderModel
            {

                pname = s.pname,
                patientquantity = s.patientquantity,
                price = s.price,
                total = s.price * s.patientquantity,

                userphone = s.userphone,

            }).Distinct().ToList();
            ad.totalprice = ad.orderModels.Sum(x => x.total);
            return View(ad);

        }
        public ActionResult deleteorderdetials(int hour, String date, int userphone, String storename, FormCollection collection)
        {
            buying v = new buying();
            SqlCommand n;
            n = new SqlCommand("update [buying] set finishfatwra=@qu  where [date]=@date and hour=@hour and userphone=@userphone and storename=@storename and finishfatwra Is Null", con);
            n.Parameters.AddWithValue("@qu", "true");
            n.Parameters.AddWithValue("@date", date);
            n.Parameters.AddWithValue("@hour", hour);
            n.Parameters.AddWithValue("@userphone", userphone);
            n.Parameters.AddWithValue("@storename", storename);

            con.Open();
            n.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("userorders", new { storename = storename });

        }
    }
}
