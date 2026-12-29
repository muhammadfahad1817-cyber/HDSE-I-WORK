using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace MyMvcApp.Controllers
{
    public class HomeController : Controller
    {
        // HOME PAGE
        public IActionResult Index()
        {
            return View();
        }

        // PRIVACY PAGE
        public IActionResult Privacy()
        {
            return View();
        }

        // GET: CONTACT FORM
        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        // POST: RECEIVE FORM DATA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(IFormCollection form)
        {
            // Receive all form values
            string name = form["Name"].ToString().Trim();
            string email = form["Email"].ToString().Trim();
            string contact = form["Contact"].ToString().Trim();
            string address = form["Address"].ToString().Trim();
            string houseNumber = form["HouseNumber"].ToString().Trim();
            string cnic = form["CNIC"].ToString().Trim();
            string message = form["Message"].ToString().Trim();

            // Preserve values if validation fails
            ViewBag.Name = name;
            ViewBag.Email = email;
            ViewBag.Contact = contact;
            ViewBag.Address = address;
            ViewBag.HouseNumber = houseNumber;
            ViewBag.CNIC = cnic;
            ViewBag.Message = message;

            // NAME VALIDATION
            if (string.IsNullOrWhiteSpace(name))
                ViewBag.NameError = "Name is required.";
            else if (!Regex.IsMatch(name, @"^[\p{L}\s'-]{3,60}$"))
                ViewBag.NameError = "Enter a valid name (3-60 characters).";

            // EMAIL VALIDATION
            if (string.IsNullOrWhiteSpace(email))
                ViewBag.EmailError = "Email is required.";
            else if (!Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                ViewBag.EmailError = "Enter a valid email address.";

            // CONTACT VALIDATION
            if (string.IsNullOrWhiteSpace(contact))
                ViewBag.ContactError = "Contact number is required.";
            else if (!Regex.IsMatch(contact,
                @"^(03\d{9}|\+923\d{9})$"))
                ViewBag.ContactError = "Enter a valid Pakistani mobile number.";

            // ADDRESS VALIDATION
            if (string.IsNullOrWhiteSpace(address))
                ViewBag.AddressError = "Address is required.";
            else if (address.Length < 5)
                ViewBag.AddressError = "Address must contain at least 5 characters.";

            // HOUSE NUMBER VALIDATION
            if (string.IsNullOrWhiteSpace(houseNumber))
                ViewBag.HouseNumberError = "House number is required.";

            // CNIC VALIDATION
            if (string.IsNullOrWhiteSpace(cnic))
                ViewBag.CNICError = "CNIC is required.";
            else if (!Regex.IsMatch(cnic,
                @"^\d{5}-?\d{7}-?\d{1}$"))
                ViewBag.CNICError = "Enter a valid CNIC (XXXXX-XXXXXXX-X).";

            // MESSAGE VALIDATION
            if (string.IsNullOrWhiteSpace(message))
                ViewBag.MessageError = "Message is required.";
            else if (message.Length < 10)
                ViewBag.MessageError = "Message must contain at least 10 characters.";

            // CHECK ALL VALIDATION ERRORS
            if (
                ViewBag.NameError != null ||
                ViewBag.EmailError != null ||
                ViewBag.ContactError != null ||
                ViewBag.AddressError != null ||
                ViewBag.HouseNumberError != null ||
                ViewBag.CNICError != null ||
                ViewBag.MessageError != null
            )
            {
                return View("Contact");
            }

            // SEND DATA TO RESULT VIEW USING VIEWBAG
            return View("Result");
        }
    }
}