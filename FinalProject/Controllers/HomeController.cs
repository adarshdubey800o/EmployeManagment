using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FinalProject.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult about()
        {
            return View();
        }
        public ActionResult contact()
        {
            return View();
        }
        public ActionResult team()
        {
            return View();
        }
        public ActionResult opening()
        {
            return View();
        }
        public ActionResult apply()
        {
            return View();
        }
        public ActionResult loggin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult loggin(string userid,string password)
        {
            return RedirectToAction("Dashboard", "admin");
            //if(userid.Equals("adarsh") && password.Equals("1234"))
            //{
            //    return Content("<Script>alert('Welcome admin');location.href='/admin/dashboard'</Script>");
            //}
            //else
            //{
            //    return Content("<Script>alert('invalid user or password');location.href='/home/loggin'</Script>");
            //}
        }
        public ActionResult employeeloggin()
        {
            return View();
        }
        public ActionResult application()
        {
            return View();
        }
        public ActionResult Services()
        {
            return View();
        }
        public ActionResult profile()
        {
            return View();
        }
    }
}