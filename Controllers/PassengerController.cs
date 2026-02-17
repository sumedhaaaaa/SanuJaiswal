using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class PassengerController : Controller
    {
        FlightDBEntities1 db = new FlightDBEntities1();

        // 🔒 Session Protection
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Allow Book action without login
            if (filterContext.ActionDescriptor.ActionName == "Book")
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            if (Session["UserId"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Passenger")
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }

            base.OnActionExecuting(filterContext);
        }


        [HttpPost]
        public ActionResult SearchAjax(string source, string destination)
        {
            var flights = db.sp_SearchFlights(source, destination).ToList();
            return PartialView("_SearchResultPartial", flights);
        }


        // ================= DASHBOARD =================
        public ActionResult Dashboard()
        {
            return View();
        }

        // ================= SEARCH FLIGHTS =================
        public ActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Search(string source, string destination)
        {
            var flights = db.sp_SearchFlights(source, destination).ToList();
            return View("SearchResult", flights);
        }

        // ================= BOOK TICKET =================
        public ActionResult Book(int flightId)
        {
            // If user not logged in
            if (Session["UserId"] == null)
            {
                Session["PendingFlightId"] = flightId;
                return RedirectToAction("Login", "Account");
            }

            ViewBag.FlightId = flightId;
            return View("SelectSeats");
        }

        [HttpPost]
        public ActionResult Book(int flightId, string[] selectedSeats)
        {
            var flight = db.Flights.Find(flightId);

            if (flight == null)
                return RedirectToAction("Dashboard");

            // ❗ If no seat selected
            if (selectedSeats == null || selectedSeats.Length == 0)
            {
                ModelState.AddModelError("", "Please select at least one seat.");
                ViewBag.FlightId = flightId;
                return View("SelectSeats");
            }

            int seats = selectedSeats.Length;   // Count selected seats

            decimal baseFare = flight.Fare;

            string tripType = Session["TripType"]?.ToString();
            string travelClass = Session["TravelClass"]?.ToString();
            string specialFare = Session["SpecialFare"]?.ToString();

            // Travel Class multiplier
            if (travelClass == "Premium Economy")
                baseFare *= 1.5m;
            else if (travelClass == "Business")
                baseFare *= 2m;
            else if (travelClass == "First Class")
                baseFare *= 3m;

            // Special Fare discount
            if (specialFare == "Student")
                baseFare *= 0.9m;
            else if (specialFare == "Armed Forces")
                baseFare *= 0.85m;

            // Round Trip double
            if (tripType == "RoundTrip")
                baseFare *= 2m;

            decimal totalAmount = seats * baseFare;

            // ✅ Store in Session
            Session["BookingFlightId"] = flightId;
            Session["BookingSeats"] = seats;
            Session["SelectedSeats"] = string.Join(",", selectedSeats);
            Session["PreviewAmount"] = totalAmount;

            return RedirectToAction("Payment");
        }





        // ================= VIEW MY BOOKINGS =================
        public ActionResult MyBookings()
        {
            int userId = (int)Session["UserId"];
            var bookings = db.sp_GetBookingsByUser(userId).ToList();
            return View(bookings);
        }

        public ActionResult Payment()
        {
            if (Session["BookingFlightId"] == null ||
                Session["BookingSeats"] == null)
            {
                return RedirectToAction("Dashboard");
            }

            ViewBag.FlightId = Session["BookingFlightId"];
            ViewBag.Seats = Session["BookingSeats"];

            return View();
        }


        [HttpPost]
        public ActionResult ConfirmPayment(string paymentMethod)
        {
            if (Session["BookingFlightId"] == null ||
                Session["BookingSeats"] == null ||
                Session["UserId"] == null)
            {
                return RedirectToAction("Dashboard");
            }

            int flightId = (int)Session["BookingFlightId"];
            int seats = (int)Session["BookingSeats"];
            int userId = (int)Session["UserId"];

            // 🔥 Get real values from Session
            string tripType = Session["TripType"]?.ToString();
            string travelClass = Session["TravelClass"]?.ToString();
            string specialFare = Session["SpecialFare"]?.ToString();
            DateTime departureDate = (DateTime)Session["DepartureDate"];
            DateTime? returnDate = Session["ReturnDate"] as DateTime?;

            db.sp_BookTicket(userId,
                             flightId,
                             seats,
                             tripType,
                             travelClass,
                             specialFare,
                             departureDate,
                             returnDate);

            db.SaveChanges();

            // Clean booking-related session
            Session.Remove("BookingFlightId");
            Session.Remove("BookingSeats");

            return RedirectToAction("MyBookings");
        }

        // ================= CANCEL BOOKING =================
        public ActionResult Cancel(int bookingId)
        {
            db.sp_CancelTicket(bookingId);
            db.SaveChanges();

            return RedirectToAction("MyBookings");
        }


        

    }
}