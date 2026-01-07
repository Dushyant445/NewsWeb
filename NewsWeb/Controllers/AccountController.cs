using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NewsWeb.Controllers;
using System.Data.SqlClient;
using System.Configuration;
namespace NewsWeb.Controllers
{
    
    public class AccountController : Controller
    {
       
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Dush"].ConnectionString);

            public ActionResult Login()
            {
                return View();
            }

            [HttpPost]
            public ActionResult Login(string Username, string Password)
            {
                SqlCommand cmd = new SqlCommand("select * from Users where Username=@u and Password=@p", con);
                cmd.Parameters.AddWithValue("@u", Username);
                cmd.Parameters.AddWithValue("@p", Password);

                con.Open();
                SqlDataReader data = cmd.ExecuteReader();

                if (data.Read())
                {
                    Session["Users"] = Username;
                    con.Close();
                    return RedirectToAction("Index", "News"); 
                }
                else
                {
                    con.Close();
                    ViewBag.msg = "Invalid UserName or Password";
                    return View();
                }
                
            }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(string Username, string Password)
        {
            SqlCommand dush = new SqlCommand("select count(*) from Users where Username=@u", con);

            dush.Parameters.AddWithValue("@u", Username);

            con.Open();
            int count = (int)dush.ExecuteScalar();
            con.Close();

            if (count > 0)
            {
                ViewBag.msg = "Username already exists";
                return View();
            }
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into Users(Username,Password) values(@u,@p)", con);
            cmd.Parameters.AddWithValue("@u", Username);
            cmd.Parameters.AddWithValue("@p", Password);
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("Login");

        }

        
    }
}