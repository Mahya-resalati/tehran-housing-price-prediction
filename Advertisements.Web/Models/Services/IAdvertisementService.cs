using Advertisements.Web.Models.Entities;
using Advertisements.Web.Models.Services.Dtos;

namespace Advertisements.Web.Models.Services
{
    public interface IAdvertisementService
    {
        Task<AdvertisementListDto> CreateAdvertisementAsync(CreateAdvertisementDto createAdvertisementDto);
        Task<PaginatedAdvertisementsDto> GetAdvertisementsAsync(int pageNumber, int pageSize);
        Task<AdvertisementDetailsDto> GetAdvertisementDetailsAsync(int id);

        Task<IEnumerable<LocationReportDto>> GetLocationReportsAsync();
        Task<int> GetTotalAdvertisementsAsync();
    }

}
