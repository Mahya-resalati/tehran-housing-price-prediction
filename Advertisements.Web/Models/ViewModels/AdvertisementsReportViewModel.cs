using Advertisements.Web.Models.Services.Dtos;

namespace Advertisements.Web.Models.ViewModels
{
    public class AdvertisementsReportViewModel
    {
        public PaginatedAdvertisementsDto PaginatedAdvertisements { get; set; }
        public int PageIndex { get; set; }
        public int TotalPages { get; set; }
    }

}
