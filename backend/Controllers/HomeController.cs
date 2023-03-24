using Registration.Models;
using Registration.Models.ViewModle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;


namespace Registration.Controllers
{
    public class HomeController : Controller
    {

         RegistrationEntities db = new RegistrationEntities();


        public ActionResult Admin()
        {
            return View();
        }
        public ActionResult Home2()
        {
            return View();
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult About()
        {
            ViewBag.Message = "Cours Registration System.";

            return View();
        }
        public ActionResult Contact()
        {
            ViewBag.Message = " contact us.";

            return View();
        }
        public ActionResult Student()
        {
            
            return View();
        }


        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User user)
        {
            var checklogin = db.Users.Where(x => x.user_name.Equals(user.user_name) && x.user_password.Equals(user.user_password)).FirstOrDefault();
            if(checklogin != null)
            {
                Session["user_id"] = user.user_id.ToString();
                Session["user_name"] = user.user_name.ToString();
                
                if(checklogin.user_type_id == "1")
                {
                    return View("Student");
                }
                if (checklogin.user_type_id == "3")
                {
                    return View("Admin");
                }

            }
            else
            {
                ViewBag.Notification = "wrong user name or user password";
            }
            return View();
        }



        
        public ActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Signup(User user)
        {
            if(db.Users.Any(x=> x.user_name == user.user_name))
            {
                ViewBag.Notification = "this account has already exist";
                return View();
            }
            else
            {
                db.Users.Add(user);
                db.SaveChanges();
                

                Session["user_id"] = user.user_id.ToString();
                Session["user_name"] = user.user_name.ToString();
                
                
            }
            return RedirectToAction("Home2");

        }








        public ActionResult Logout()
        {
            return View();
        }
        [HttpDelete]
        public ActionResult Logout(User user)
        {
            db.Users.Remove(user);
            db.SaveChanges();
            //Session.Clear();
            return RedirectToAction("Index");
        }
    }
}