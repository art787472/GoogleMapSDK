using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GoogleMapSDK.API.Context;

using GoogleMapSDK.Contract.API;
using GoogleMapSDK.Contract.API.Models.RequestModels;
using GoogleMapSDK.Contract.Models;

using static GoogleMapSDK.Contract.ComponentContract.AutoCompleteContract;

namespace GoogleMapSDK.Core.Presenters
{
    public class PlaceAutoCompletePresenter : BasePresenter
    {
        private IGoogleMapContext context;
        private AutoCompleteTextBoxBase _view;
        public PlaceAutoCompletePresenter(AutoCompleteTextBoxBase placeDetailView, IGoogleMapContext googleMapContext) 
        {
            _view = placeDetailView;
            context = googleMapContext;
        }


        public AutoCompleteTextBoxBase View { get => _view; set => _view = value; }

        public async void AutoComplete(string query)
        {
            var model = new QueryAutoCompleteRequestModel
            {
                Input = query
            };
            var response = await context.placesAPI.QueryAutoComplete(model);
            View.AutoCompleteFinish(response.predictions.ToList());
        }

        public async void GetDataSource(string query)
        {
            var model = new QueryAutoCompleteRequestModel
            {
                Input = query
            };
            var response = await context.placesAPI.QueryAutoComplete(model);
            View.AutoCompleteFinish(response.predictions.ToList());

        }

        public async void GetPlaceDetail(string placeID)
        {
            var placeDetailModel = new PlaceDetailRequestModel()
            {
                Place_Id = placeID
               
            };
            var res = await context.placesAPI.PlaceDetailAsync(placeDetailModel);
            var time = res.result.opening_hours;

            var photoRequest = new PhotoRequest { Photo_reference = res.result.photos.FirstOrDefault().photo_reference, MaxWidth = res.result.photos.FirstOrDefault().width };
            var photoResource = await context.placesAPI.PhotoReference(photoRequest);

            var place = new Place()
            {
                PlaceId = placeID,
                Name = res.result.name,
                Location = new Location(res.result.geometry.location.lat, res.result.geometry.location.lng),
                Rating = res.result.rating,
                Address = res.result.formatted_address,
                Photo_Reference = photoResource,
                Phone = res.result.formatted_phone_number,
                Website = res.result.website,
                isOpenNow = res.result.current_opening_hours?.open_now ?? false ,
                CurrentOpeningHours = res.result.current_opening_hours,
                EditorialSummary = res.result.editorial_summary,
                Reviews = res.result.reviews
            };
            this.View.GetPlactDetailFinish(place);
        }
    }
}
