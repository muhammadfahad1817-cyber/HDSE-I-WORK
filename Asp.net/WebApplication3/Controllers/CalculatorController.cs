
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Title = "Smart Calculator";

            return View(new CalculatorModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CalculatorModel model)
        {
            ViewBag.Title = "Smart Calculator";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            decimal first = model.Number1!.Value;
            decimal second = model.Number2!.Value;

            switch (model.Operation)
            {
                case "+":
                    model.Result = first + second;
                    break;

                case "-":
                    model.Result = first - second;
                    break;

                case "*":
                    model.Result = first * second;
                    break;

                case "/":
                    if (second == 0)
                    {
                        model.ErrorMessage =
                            "Division by zero is not allowed.";
                    }
                    else
                    {
                        model.Result = first / second;
                    }
                    break;

                default:
                    model.ErrorMessage = "Invalid operation selected.";
                    break;
            }

            if (model.ErrorMessage != null)
            {
                ModelState.AddModelError(
                    "Operation", model.ErrorMessage);
            }


            if (model.Result.HasValue)
            {
                double number = (double)model.Result.Value;

                switch (model.MathFunction)
                {
                    case "Square":
                        model.MathResult = (decimal)Math.Pow(number, 2);
                        break;

                    case "SquareRoot":
                        if (number < 0)
                        {
                            model.ErrorMessage =
                                "Square root of a negative number is not supported.";
                        }
                        else
                        {
                            model.MathResult = (decimal)Math.Sqrt(number);
                        }
                        break;

                    case "Absolute":
                        model.MathResult = (decimal)Math.Abs(number);
                        break;

                    case "Round":
                        model.MathResult = (decimal)Math.Round(number);
                        break;

                    case "Ceiling":
                        model.MathResult = (decimal)Math.Ceiling(number);
                        break;

                    case "Floor":
                        model.MathResult = (decimal)Math.Floor(number);
                        break;
                }
            }

            return View(model);
        }
    }


}


