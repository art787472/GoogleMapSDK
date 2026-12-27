using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace GoogleMapSDK.UI.WPF.Utility
{
    internal static class Extension
    {
        // HW: 把WPF的autoComplete也掛上 debounceTime, 其中timer 請使用 Thread.Threading.Timer
        private static System.Threading.Timer timer;
        public static void DebounceTime(this UIElement window, Action callback, double miliseconds)
        {
            
            if (timer != null)
            {
                
                timer.Dispose();
                timer = null;
            }

            if (timer == null)
            {
                timer = new System.Threading.Timer((Object source) => {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        callback.Invoke();

                        timer.Dispose();
                        timer = null;
                    });
                   
                }, null, (int)miliseconds,-1);
                
                
            }


        }
    }
}
