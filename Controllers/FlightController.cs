using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class FlightController : Controller
    {
        FlightDBEntities1 db = new FlightDBEntities1();

        // GET: Flight
        public ActionResult Index()
        {
            return View();
        }

        // Public Search (No Login Required)
        [HttpPost]
        public ActionResult Search(string source,
                            string destination,
                            string tripType,
                            DateTime departureDate,
                            DateTime? returnDate,
                            string travelClass,
                            string specialFare)
        {
            // Store selections in Session for later booking flow
            Session["TripType"] = tripType;
            Session["DepartureDate"] = departureDate;
            Session["ReturnDate"] = returnDate;
            Session["TravelClass"] = travelClass;
            Session["SpecialFare"] = specialFare;

            // 🔥 ADD THESE VIEWBAG LINES HERE
            ViewBag.TripType = tripType;
            ViewBag.DepartureDate = departureDate;
            ViewBag.ReturnDate = returnDate;
            ViewBag.TravelClass = travelClass;
            ViewBag.SpecialFare = specialFare;

            var flights = db.Flights
                .Where(f => f.Source == source &&
                            f.Destination == destination &&
                            f.AvailableSeats > 0)
                .ToList();

            return View("AvailableFlights", flights);
        }


    }
}
