using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        FlightDBEntities1 db = new FlightDBEntities1();

        // ================= REGISTER =================
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                user.Role = "Passenger";   // Only passenger can register
                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // ================= LOGIN =================
        public ActionResult Login(string role)
        {
            ViewBag.SelectedRole = role;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password,string role)
        {
            var user = db.Users
                 .FirstOrDefault(u => u.Email == email
                                   && u.Password == password
                                  );

            if (user != null)
            {
                // ✅ SET SESSION (VERY IMPORTANT)
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.Name;
                Session["Role"] = user.Role;

                // ✅ If user tried to book before login
                if (Session["PendingFlightId"] != null)
                {
                    int flightId = (int)Session["PendingFlightId"];
                    Session.Remove("PendingFlightId");

                    return RedirectToAction("Book", "Passenger", new { flightId = flightId });
                }

                // ✅ Normal flow
                if (user.Role == "Admin")
                    return RedirectToAction("Dashboard", "Admin");

                return RedirectToAction("Dashboard", "Passenger");
            }

            ViewBag.Error = "Invalid Email or Password";
          
            return View();
        }


        // ================= LOGOUT =================
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
