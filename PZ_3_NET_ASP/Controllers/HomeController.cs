using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PZ_3_NET_ASP.Models;

namespace PZ_3_NET_ASP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MLResult(MushroomFormPage model) {
            if (model.Bruises == null) {
                return RedirectToAction("Index");
            }

            WineModel.ModelInput X = new WineModel.ModelInput()
            {
                Cap_shape = model.CapShape,
                Cap_surface = model.CapSurface,
                Cap_color = model.CapColor,
                Bruises = model.Bruises,
                Odor = model.Odor,
                Gill_attachment = model.GillAttachment,
                Gill_spacing = model.GillSpacing,
                Gill_size = model.GillSize,
                Gill_color = model.GillColor,
                Stalk_shape = model.StalkShape,
                Stalk_root = model.StalkRoot,
                Stalk_surface_above_ring = model.StalkSurfaceAboveRing,
                Stalk_surface_below_ring = model.StalkSurfaceBelowRing,
                Stalk_color_above_ring = model.StalkColorAboveRing,
                Stalk_color_below_ring = model.StalkColorBelowRing,
                Veil_type = model.VeilType,
                Veil_color = model.VeilColor,
                Ring_number = model.RingNumber,
                Ring_type = model.RingType,
                Spore_print_color = model.SporePrintColor,
                Population = model.Population,
                Habitat = model.Habitat,
            };

            WineModel.ModelOutput res = WineModel.Predict(X);

            string? MLPrediction = res.PredictedLabel;

            if (String.Compare(MLPrediction, "p") == 0) {
                ViewData["Message"] = "отруйним, не споживайте його";
            } else if (String.Compare(MLPrediction, "e") == 0) {
                ViewData["Message"] = "їстівним";
            }

            return View();
        }

        public IActionResult MushroomFormPage()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
