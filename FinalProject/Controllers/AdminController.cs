using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;//it is add for database link

namespace FinalProject.Controllers
{
    public class AdminController : Controller
    {
        SqlConnection con=new SqlConnection("Data Source=DESKTOP-PPLM9GB;Initial Catalog=FinalProject;Integrated Security=True;");
        // GET: Admin

        public ActionResult Dashboard()
        {
            return View();
        }
        public ActionResult addopening()
        {
            return View();
        }
        [HttpPost]
        public ActionResult addopening(string title,string detail, string type,string city,int? minsalary,int? maxsalary,string gender,string shift,string exp,string education,int? vacancy,DateTime lastdate)
        {
            string command = $"insert into tbl_opening values('{title}','{detail}','{type}','{city}','{minsalary}','{maxsalary}','{gender}','{shift}','{exp}','{education}','{vacancy}','{lastdate.ToString("yyyy-MM-dd")}','{DateTime.Now.ToString("yyyy-MM-dd")}',1) ";
            SqlCommand cmd=new SqlCommand(command,con);
            con.Open();
            int result=cmd.ExecuteNonQuery();
            con.Close();
            return Content("<Script>alert('Openning added');location.href='/admin/addopening'</Script>");
        }
        public ActionResult applicationdetails()
        {
            return View();
        }
        public ActionResult leaveapplicatio()
        {
            return View();
        }
        public ActionResult emplist()
        {
            return View();
        }
        public ActionResult salaryslip()
        {
            return View();
        }
    }

}