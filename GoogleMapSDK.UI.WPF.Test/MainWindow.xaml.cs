using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GMap.NET;
using GoogleMapSDK.Contract.API;
using GoogleMapSDK.Contract.Models;

using static GoogleMapSDK.Contract.ComponentContract.GoogleMapContract;
using static GoogleMapSDK.Contract.ComponentContract.AutoCompleteContract;

namespace GoogleMapSDK.UI.WPF.Test
{
    /// <summary>
    /// MainWindow.xaml 的互動邏輯
    /// </summary>
    public partial class MainWindow : Window
    {
        private IGoogleMap _googleMap;
        private IGoogleMapContext _googleMapContext;
        private AutoCompleteTextBoxBase _autoCompleteTextBox;
        
        public MainWindow(IGoogleMap googleMap, IGoogleMapContext googleMapContext, AutoCompleteTextBoxBase autoCompleteTextBox)
        {
            InitializeComponent();

            _googleMap = googleMap;
            _googleMapContext = googleMapContext;
            _autoCompleteTextBox = autoCompleteTextBox;

            var TaipeiStation = new PointLatLng(25.0475613, 121.5173399);
            //this.googleMap.Position = TaipeiStation;
            this._googleMap.AddMarker(new Place
            {
                Name = "台北車站",
                Location = new Location(25.0475613, 121.5173399)
            });

            this._googleMap.MovePosition(new Location(25.0475613, 121.5173399));

            Grid.SetRow((UserControl)_googleMap, 1);
            Grid.SetRow((TextBox)_autoCompleteTextBox, 0);
            container.Children.Add((UserControl)_googleMap);
            container.Children.Add((TextBox)_autoCompleteTextBox);

            Panel.SetZIndex((UserControl)_googleMap, 0);
            Panel.SetZIndex((TextBox)_autoCompleteTextBox, 1);

            _autoCompleteTextBox.PlaceSelected += PlaceSelected;

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        public void PlaceSelected(object sender, Place place)
        {
            Console.WriteLine(place.Name);
            this._googleMap.MovePosition(place.Location);
            this._googleMap.AddMarker(place);
        }
    }
}
