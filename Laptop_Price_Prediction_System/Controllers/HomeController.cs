using Laptop_Price_Prediction_System.Models;
using Microsoft.AspNetCore.Mvc;
using Laptop_Price_Prediction_System.MLModel;
using System.Diagnostics;

namespace Laptop_Price_Prediction_System.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Predict(LaptopData data)
        {
            float price = MLModelHelper.Predict(data);
            var metrics = MLModelHelper.GetMetrics();

            ViewBag.Price = Math.Round(price);
            ViewBag.MAE = metrics != null ? Math.Round(metrics.MeanAbsoluteError, 2).ToString() : "N/A";
            ViewBag.RMSE = metrics != null ? Math.Round(metrics.RootMeanSquaredError, 2).ToString() : "N/A";
            ViewBag.R2 = metrics != null ? Math.Round(metrics.RSquared, 4).ToString() : "N/A";
            
            return View("Result", data);
        }
    }
}
