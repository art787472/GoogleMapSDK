using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using GoogleMapSDK.Contract.ComponentContract;
using GoogleMapSDK.Contract.Models;
using GoogleMapSDK.UI.WPF.Component.Enum;
using GoogleMapSDK.UI.WPF.Utility;
using Newtonsoft.Json.Linq;
using static System.Net.Mime.MediaTypeNames;
using static GoogleMapSDK.Contract.API.Models.ResponseModels.QueryAutoCompleteResponseModel;
using static GoogleMapSDK.Contract.ComponentContract.AutoCompleteContract;

namespace GoogleMapSDK.UI.WPF.Components.AutoCompleteTextBox.Base
{
    public abstract class BaseAutoCompleteBox<T1, T2> : TextBox, AutoCompleteTextBoxBase
    {
        // 建構元
        public BaseAutoCompleteBox() { Initialize(); }
        private AutoTextBoxState state;
        private string _displayMember;
        public string DisplayMember
        {
            get
            {
                return _displayMember;
            }
            set
            {
                this._displayMember = value;
            }
        }
        private string _valueMember;
        public string ValueMember
        {
            get
            {
                return _valueMember;
            }
            set
            {
                this._valueMember = value;

            }
        }
        public BasePresenter Presenter { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        protected ListBox _listBox;
        protected Popup _popup;
        public abstract Action<object, Place> PlaceSelected { get; set; }

        private IEnumerable<T1> _dataSource;
        public IEnumerable<T1> DataSource
        {
            get
            {
                return this._dataSource;
            }
            set
            {
                this._dataSource = value;
                UpdateListBox();
            }
        }
        public EventHandler<T2> SelectedValueChanged;
        public EventHandler<int> SelectedIndexChanged;
        public EventHandler<T2> SelectFinished;

        protected abstract void GetCompleteSource();
        protected abstract T2 GetSelectItem(T1 selectedItem);

        private Func<T1, string> GetDisplayFunc = null;
        private Func<T1, T2> GetValueFunc = null;

        private string GetDisplayName(T1 item)
        {
            if (GetDisplayFunc != null) return GetDisplayFunc(item);
            try
            {
                var parts = DisplayMember.Split('.');
                Type currentType = typeof(T1);
                var chain = new List<PropertyInfo>(parts.Length);
                foreach (var part in parts)
                {
                    var prop = currentType.GetProperty(part);
                    if (prop == null)
                        throw new Exception($"Cannot find the property named '{part}' on {currentType.Name}");
                    chain.Add(prop);
                    currentType = prop.PropertyType;
                }
                GetDisplayFunc = (x) =>
                {
                    object value = x;
                    foreach (var p in chain)
                    {
                        if (value == null) return null;
                        value = p.GetValue(value);
                    }
                    return value?.ToString();
                };
                return GetDisplayFunc(item);
            }
            catch (Exception ex)
            {

            }

            return null;
        }

        private T2 GetValue(T1 item)
        {
            if (GetValueFunc != null) return GetValueFunc.Invoke(item);

            Type itemType = DataSource.GetType().GetGenericArguments()[0];
            var displayInfo = itemType.GetProperty(_valueMember);
            if (displayInfo == null)
            {
                throw new Exception($"Cannot find the property named '{_valueMember}'");
            }
            GetValueFunc = (x) => (T2)displayInfo.GetValue(x);
            return GetValueFunc.Invoke(item);
        }
        public abstract void AutoCompleteFinish<T>(List<T> queries);

        public abstract void GetPlactDetailFinish<T>(T place);

        public void Initialize()
        {
            _listBox = new ListBox();
            _listBox.FontFamily = new System.Windows.Media.FontFamily("微軟正黑體");
            _listBox.SetBinding(FrameworkElement.WidthProperty,
                new Binding(nameof(ActualWidth)) { Source = this });

            _popup = new Popup
            {
                PlacementTarget = this,
                Placement = PlacementMode.Bottom,
                StaysOpen = false,
                AllowsTransparency = true,
                Child = _listBox,
            };

            this.TextChanged += OnTextChanged;
            this.KeyUp += OnKeyUp;
            _listBox.MouseLeftButtonUp += _listBox_MouseLeftButtonUp;
        }

        private void _listBox_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // 只在使用者實際點擊某一筆 ListBoxItem 時才視為「完成選取」，
            // 避免程式化 SelectedIndex = 0 造成的誤觸。
            var clicked = ItemsControl.ContainerFromElement(_listBox, e.OriginalSource as DependencyObject) as ListBoxItem;
            if (clicked == null) return;
            if (_listBox.SelectedItem == null) return;

            this.Text = (string)GetDisplayName((T1)_listBox.SelectedItem);
            _popup.IsOpen = false;
            this.SelectFinished?.Invoke(this, GetSelectItem((T1)_listBox.SelectedItem));
            state = AutoTextBoxState.Complete;
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.state == AutoTextBoxState.Preview) return;


            this.DebounceTime(() => {
                GetCompleteSource();
            }, 1000);

        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            WPFKeyConverter.TryConvert(e.Key, out ConsoleKey key);
            this_KeyUp(sender, key);

        }



        public void this_KeyUp(object sender, ConsoleKey e)
        {


            // keyup不斷監聽使用者輸入，在debouncetime 結束後，將輸入的字串內容發送給使用者(使用者必須監聽keyup事件)
            // 使用者根據收到的字串結果，進行api發送，將api response 結果傳入 DataSource
            // DataSource 收到之後進行畫面渲染
            UpdateListBox();
            switch (e)
            {
                case ConsoleKey.Tab:
                    if (!_popup.IsOpen) return;
                    //e.SuppressKeyPress = true;
                    state = AutoTextBoxState.Complete;
                    this.Text = (string)GetDisplayName((T1)_listBox.SelectedItem);
                    this.SelectionStart = this.Text.Length;
                    _popup.IsOpen = false;
                    var item = GetSelectItem((T1)_listBox.SelectedItem);
                    this.SelectFinished?.Invoke(this, item);
                    break;

                case ConsoleKey.DownArrow:
                    {
                        if (!_popup.IsOpen) return;
                        _listBox.SelectedIndex =
                            _listBox.SelectedIndex < _listBox.Items.Count - 1 ?
                            _listBox.SelectedIndex + 1 :
                            0;
                        state = AutoTextBoxState.Preview;
                        this.Text = (string)GetDisplayName((T1)_listBox.SelectedItem);
                        this.SelectionStart = this.Text.Length;
                        break;
                    }
                case ConsoleKey.UpArrow:
                    {
                        if (!_popup.IsOpen) return;
                        _listBox.SelectedIndex =
                            _listBox.SelectedIndex > 0 ?
                            _listBox.SelectedIndex - 1 :
                            _listBox.Items.Count - 1;
                        this.Text = (string)GetDisplayName((T1)_listBox.SelectedItem); ;
                        this.SelectionStart = this.Text.Length;
                        break;
                    }

                case ConsoleKey.Backspace:
                    {
                        state = AutoTextBoxState.Editing;
                        break;
                    }
            }
        }



        public void UpdateListBox()
        {
            if (state != AutoTextBoxState.Editing) return;

            if (DataSource == null) return;
            string inputText = this.Text;


            if (inputText.Length < 1)
            {
                _popup.IsOpen = false;
                return;
            }
            if (DataSource == null) return;

            var matches = new List<object>();
            foreach (var item in DataSource)
            {
                if (GetDisplayName(item).ToString().ToLower().Contains(inputText.ToLower()))
                { matches.Add(item); }
            }

            if (matches.Count == 0)
            {
                _popup.IsOpen = false;
                return;
            }

            _popup.IsOpen = true;
            _listBox.ItemsSource = matches;

            _listBox.DisplayMemberPath = DisplayMember;

            _listBox.SelectedIndex = 0;

            //int itemheghit = TextRenderer.MeasureText("測試", _listBox.Font).Height + 5;
            int itemheghit = 15;
            _listBox.Height = itemheghit * matches.Count;
        }
    }
}
