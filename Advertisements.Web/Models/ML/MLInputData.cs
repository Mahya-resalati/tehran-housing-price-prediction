using Microsoft.ML.Data;

namespace Advertisements.Web.Models.ML
{
    public class MLInputData
    {
        public Single Area;
        public Single BuildYear;
        public Single Rooms;
        public Single Floor;
        public Single TotalPrice;
        public bool Elevator;
        public bool Parking;
        public bool Storage;
        public string LocationName;
    }

    public class MLOutpuData
    {
        [ColumnName("Score")]
        public float Price { get; set; }
    }
}
