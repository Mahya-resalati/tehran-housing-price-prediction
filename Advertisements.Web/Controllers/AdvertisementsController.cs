using Advertisements.Web.Models.Extensions;
using Advertisements.Web.Models.ML;
using Advertisements.Web.Models.Services;
using Advertisements.Web.Models.Services.Dtos;
using Advertisements.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.ML;

namespace Advertisements.Web.Controllers
{
    public class AdvertisementsController : Controller
    {
        private readonly IAdvertisementService _advertisementService;

        public AdvertisementsController(IAdvertisementService advertisementService)
        {
            _advertisementService = advertisementService;
        }

        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            int pageSize = 20; // 5 rows with 4 ads per row

            var paginatedAdvertisements = await _advertisementService.GetAdvertisementsAsync(pageIndex, pageSize);
            var totalPages = (int)Math.Ceiling(paginatedAdvertisements.TotalCount / (double)pageSize);

            if (Request.IsAjaxRequest())
            {

                return PartialView("_AdvertisementsPartial", paginatedAdvertisements.Advertisements);
            }
            else
            {

                var viewModel = new AdvertisementsReportViewModel
                {
                    PaginatedAdvertisements = paginatedAdvertisements,
                    PageIndex = pageIndex,
                    TotalPages = totalPages
                };

                return View(viewModel);
            }
        }


        public async Task<IActionResult> Detail(int id)
        {
            var advertisement = await _advertisementService.GetAdvertisementDetailsAsync(id);

            return View(advertisement);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAdvertisementDto createAdvertisementDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createAdvertisementDto);
            }

            var advertisement = await _advertisementService.CreateAdvertisementAsync(createAdvertisementDto);

            return RedirectToAction(nameof(Detail), new { id = advertisement.Id });
        }

        public async Task<IActionResult> AdvertisementReport()
        {
            var locationReports = await _advertisementService.GetLocationReportsAsync();
            var totalAdvertisements = await _advertisementService.GetTotalAdvertisementsAsync();

            var viewModel = new AdvertisementReportViewModel
            {
                LocationReports = locationReports,
                TotalAdvertisements = totalAdvertisements
            };

            return View(viewModel);
        }


        public async Task<IActionResult> Prediction()
        {
        
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Prediction(PredictionViewModel model)
        {
            if (ModelState.IsValid)
            {
                // انجام محاسبات برای پیشبینی قیمت

                MLContext mlContext = new MLContext();
                DataViewSchema modelSchema;
                ITransformer trainedModel = 
                    mlContext.Model.Load("C:\\Users\\KaraPardazesh\\source\\repos\\housing_prediction\\Predict Project\\bin\\Debug\\net7.0\\model.zip"
                    , out modelSchema);

                PredictionEngineWrapper predictionEngine =
                    new PredictionEngineWrapper(trainedModel, mlContext);

                var prediction = predictionEngine.Predict(new MLInputData
                {
                     Area= model.Area,
                     BuildYear= model.BuildYear,
                     Elevator= model.Elevator,
                     Floor= model.Floor,
                     LocationName= model.LocationName,
                     Parking= model.Parking,
                     Rooms= model.Rooms,
                     Storage= model.Storage,
                });

                // قیمت پیشبینی شده
                string predictedPrice = prediction.Price.ToString("n0");

                // برگرداندن نتیجه به صورت JSON
                return Json(new { Price = predictedPrice });
            }

            return BadRequest();
        }

    }
}
