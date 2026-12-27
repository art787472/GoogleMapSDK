using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GoogleMapSDK.Contract.API.Models.RequestModels;
using static GoogleMapSDK.Contract.API.Models.ResponseModels.PlaceDetailResponseModel;

namespace GoogleMapSDK.Contract.Models
{
    public class Place
    {
        public string PlaceId { get; set; }
        public Location Location { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public float Rating { get; set; }
        public Bitmap Photo_Reference { get; set; }
        public string Phone {  get; set; }
        public string Test { get; set; }

        public string Website { get; set; }
        public bool isOpenNow { get; set; }

        public Current_Opening_Hours CurrentOpeningHours { get; set; }
        public Editorial_Summary EditorialSummary { get; set; }
        public Review[] Reviews { get; set; }
    }

    
}
