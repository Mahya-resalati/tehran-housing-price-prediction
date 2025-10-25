using Advertisements.Web.Models.Services.Dtos;

namespace Advertisements.Web.Models.ViewModels
{
    public class AdvertisementReportViewModel
    {
        public IEnumerable<LocationReportDto> LocationReports { get; set; }
        public int TotalAdvertisements { get; set; }
    }

}
