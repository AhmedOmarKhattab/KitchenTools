using Kitchentools.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kitchentools.Controllers
{
    public class HomeController : Controller
    {
        KitchenDatabaseEntities db = new KitchenDatabaseEntities();

        public ActionResult Index(int? userphone)
        {
            userstorModel ad = new userstorModel();
            ad.storModels = db.stors.Select(s => new storModel
            {

                Id = s.Id,
                storeName = s.storeName,
                storeAdress=s.storeAdress,
                storePhone=s.storePhone,
                government=s.government

            }).OrderByDescending(x => x.Id).ToList();
            if (userphone != null)
            {
                users b = db.users.Where(x => x.user_Phone == userphone).SingleOrDefault();
                ad.user_name = b.user_name;
                ad.user_Phone = b.user_Phone;

            }
            else
            {
                ad.user_name = "من فضلك سجل دخول";
            }
            return View(ad);
        }
        public ActionResult products(int? userphone, string dept, string storename)
        {
            //storename و userphone = @Model.user_Phone & dept = @item.department
            userstorModel ad = new userstorModel();
            var stors = db.stors.Where(x => x.storeName == storename).SingleOrDefault();
            ad.city = stors.city;
            ad.storeAdress = stors.storeAdress;
            ad.storePhone = stors.storePhone;
            ad.government = stors.government;


            if (userphone != null)
            {
                users b = db.users.Where(x => x.user_Phone == userphone).SingleOrDefault();
                ad.user_name = b.user_name;
                ad.user_Phone = b.user_Phone;
            }
            else
            {
                ad.user_name = "من فضلك سجل دخول";
            }

            ad.storename = storename;
            ad.productsviewmodels = db.Products.Where(x => x.storename == storename && x.quantity > 0&&x.cat==dept).Select(s => new productsviewmodel
            {
                Id = s.Id,
                ProductName = s.ProductName,
                ProductPrice = s.ProductPrice,
                image = s.image,
                quantity = s.quantity,
                storename = s.storename,
                cat = s.cat

            }).OrderByDescending(x => x.Id).ToList();

            return View(ad);
        }

        public ActionResult login()
        {

            return View();
        }
        [HttpPost]
        public ActionResult login(users users)
        {

            users v = db.users.Where(x => x.user_Phone == users.user_Phone && x.user_Password == users.user_Password).SingleOrDefault();
            if (v != null)
            {

                return RedirectToAction("Index", new { userphone = users.user_Phone });

            }
            else
            {
                ViewBag.error = "Invalid username or password";


            }
            return View();
        }
        public ActionResult signup()
        {

            return View();
        }
        [HttpPost]
        public ActionResult signup(users users)
        {
            if (db.users.Where(x => x.user_Phone == users.user_Phone).SingleOrDefault() == null)
           {
               users b = new users();
                b.user_name = users.user_name;
                b.user_city = users.user_city;
                b.user_Phone = users.user_Phone;
                b.user_Password = users.user_Password;
                b.adress = users.adress;
                db.users.Add(b);
                db.SaveChanges();
                return RedirectToAction("Index", new { userphone = users.user_Phone });
            }
            else
            {
                ViewBag.error = "تم تسجيل رقم الهاتف من قبل";
                return View();
            }
            return RedirectToAction("Index", new { userphone = users.user_Phone });


        }

            public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult productStore(string storename, int? userphone)
        {
            userstorModel ad = new userstorModel();
            var stors = db.stors.Where(x => x.storeName == storename).SingleOrDefault();
            ad.city = stors.city;
            ad.storeAdress = stors.storeAdress;
            ad.storePhone = stors.storePhone;
            ad.government = stors.government;


            if (userphone != null)
            {
                users b = db.users.Where(x => x.user_Phone == userphone).SingleOrDefault();
                ad.user_name = b.user_name;
                ad.user_Phone = b.user_Phone;
            }
            else
            {
                ad.user_name = "من فضلك سجل دخول";
            }

            ad.storename = storename;
            //ad.productsviewmodels = db.Products.Where(x => x.storename == storename && x.quantity > 0).Select(s => new productsviewmodel
            //{

            //    Id = s.Id,
            //    ProductName = s.ProductName,
            //    ProductPrice = s.ProductPrice,
            //    image = s.image,
            //    quantity = s.quantity,
            //    storename = s.storename,
            //    cat = s.cat


            //}).OrderByDescending(x => x.Id).ToList();

            ad.departmentLists= db.Table.Select(s => new departmentList
            {

                Id = s.Id,
                department = s.department,


            }).OrderByDescending(x => x.Id).ToList();
            ad.storModels = db.stors.Select(s => new storModel
            {

                Id = s.Id,
                storeName = s.storeName

            }).OrderByDescending(x => x.Id).ToList();
            //if (ad.productsviewmodels.Count == 0)
            //{
            //    ViewBag.error = "لم يقوم صاحب المتجر بنشر منتجاته بعد";
            //}
            return View(ad);

        }
        public ActionResult buyproduct(String storename, int? userphone, int productid, String mess = "")
        {
            productsviewmodel ad = new productsviewmodel();
            ad.storename = storename;
            ad.mess = mess;
            ad.storModels = db.stors.Select(s => new storModel
            {

                Id = s.Id,
                storeName = s.storeName

            }).OrderByDescending(x => x.Id).ToList();
            if (userphone != null)
            {
                users bb = db.users.Where(x => x.user_Phone == userphone).SingleOrDefault();
                ad.user_name = bb.user_name;
                ad.user_Phone = bb.user_Phone;
            }
            else
            {
                ad.user_name = "من فضلك سجل دخول";
            }

            Products b = db.Products.Where(x => x.Id == productid).SingleOrDefault();
            ad.ProductName = b.ProductName;
            ad.Id = productid;
            ad.ProductPrice = b.ProductPrice;
            ad.image = b.image;
            ad.quantity = b.quantity;
            ad.des = b.des;
            ad.cat = b.cat;

            return View(ad);
        }
        [HttpPost]
        public ActionResult buyproduct(productsviewmodel productsviewmodel)
        {
            if (productsviewmodel.user_Phone == 0)
            {
                productsviewmodel gg = new productsviewmodel();
                // ViewBag.error = "من فضلك سجل الدخول لكى تتمكن من الشراء";
                gg.user_name = "من فضلك سجل الدخول لكى تتمكن من الشراء";
                return View(gg);

            }
            else
            {
                if (db.buying.Where(x => x.userphone == productsviewmodel.user_Phone && x.pname == productsviewmodel.ProductName && x.finishfatwra != "true").SingleOrDefault() == null)
                {
                    var Products = db.Products.Where(x => x.Id == productsviewmodel.Id).SingleOrDefault();

                    buying products = new buying();
                    products.productid = productsviewmodel.Id.ToString();
                    products.date = DateTime.Now.ToString();
                    products.patientquantity = productsviewmodel.patientquantity;
                    if (productsviewmodel.patientquantity > Products.quantity)
                    {
                       

                        return RedirectToAction("buyproduct", new { storename = productsviewmodel.storename, userphone = productsviewmodel.user_Phone, productid = productsviewmodel.Id, mess = "الكمية غير متاحة" });

                    }
                    else
                    {
                        products.pname = productsviewmodel.ProductName;
                        products.price = productsviewmodel.ProductPrice;
                        products.total = products.patientquantity * products.price;
                        products.hour = DateTime.Now.Hour;
                        products.minte = DateTime.Now.Minute;
                        products.userphone = productsviewmodel.user_Phone;
                        products.storename = productsviewmodel.storename;
                        db.buying.Add(products);
                        db.SaveChanges();

                        SqlCommand n;
                        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\KitchenDatabase.mdf;Integrated Security=True;MultipleActiveResultSets=True;Application Name=EntityFramework");
                        n = new SqlCommand("update [Products] set quantity=@qu  where Id=@id", con);
                        n.Parameters.AddWithValue("@qu", Products.quantity - productsviewmodel.patientquantity);
                        n.Parameters.AddWithValue("@id", productsviewmodel.Id);


                        con.Open();
                        n.ExecuteNonQuery();
                        con.Close();
                        return RedirectToAction("productStore", new { storename = productsviewmodel.storename, userphone = productsviewmodel.user_Phone });
                    }
                }
                else
                {
                    productsviewmodel gg = new productsviewmodel();

                    //users bb = db.users.Where(x => x.user_Phone == productsviewmodel.user_Phone).SingleOrDefault();
                    //gg.user_name = bb.user_name;
                    //gg.user_Phone = bb.user_Phone;
                    ViewBag.error = "انتظر حتى يتم الموافقة لقد اشتريت هذا المنتج بالفعل";
                    return RedirectToAction("buyproduct", new { storename = productsviewmodel.storename, userphone = productsviewmodel.user_Phone, productid = productsviewmodel.Id, mess = "لقد اشتريت هذا المنتج بالفعل" });
                }
            }

        }
        public ActionResult paylist(int? userphone)
        {
            UserOrderModel ad = new UserOrderModel();
            users u = db.users.Where(x => x.user_Phone == userphone).SingleOrDefault();
            ad.user_name = u.user_name;
            ad.user_Phone = u.user_Phone;
            ad.user_city = u.user_city;
            ad.user_Phone = u.user_Phone;
            ad.orderModels = (
                                from e in db.Products
                                from s in db.buying.Where(c => c.userphone == userphone && c.finishfatwra != "true" && c.pname == e.ProductName && c.storename == e.storename)
                                select new orderModel
                                {
                                    Id = s.Id,
                                    pname = e.ProductName,
                                    storename = s.storename,
                                    date = s.date,
                                    total = s.total,
                                    patientquantity = s.patientquantity,
                                    image = e.image,
                                    productid=s.productid

                                }).Distinct().ToList();
            if (ad.orderModels.Count() == 0)
            {
                return RedirectToAction("nullbuying", new { userphone = ad.user_Phone });

            }
            else
            {
                ad.totalprice = ad.orderModels.Sum(x => x.total);
                ad.count = ad.orderModels.Count();
                return View(ad);
            }
        }
        public ActionResult nullbuying(int userphone)
        {
            users ad = new users();
            users u = db.users.Where(x => x.user_Phone == userphone).SingleOrDefault();
            ad.user_name = u.user_name;
            ad.user_Phone = u.user_Phone;
            ad.user_city = u.user_city;
            ad.user_Phone = u.user_Phone;
            return View(ad);
        }
        public ActionResult deleteorder(int orderid, int? q,int userphone, int proId,FormCollection collection)
        {
            using (KitchenDatabaseEntities dbmodel = new KitchenDatabaseEntities())
            {
                Products mm = db.Products.Where(x => x.Id == proId).SingleOrDefault();
                int? qua = q??0 + mm.quantity;
                mm.quantity = qua;
                db.Entry(mm).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                buying m = dbmodel.buying.Where(x => x.Id == orderid).FirstOrDefault();
                dbmodel.buying.Remove(m);

                dbmodel.SaveChanges();

            }

            return RedirectToAction("paylist", new { userphone = userphone });
        }
        public ActionResult test()
        {
            return View();
        }
    }
}
