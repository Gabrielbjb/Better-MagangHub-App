using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace maganghub
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ContentFrame.Navigate(typeof(FirstPage.Beranda), null, new Microsoft.UI.Xaml.Media.Animation.EntranceNavigationTransitionInfo());
        }
        private void NavigationViewControl_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
        {
            if (ContentFrame.CanGoBack) ContentFrame.GoBack();
        }

        private void NavigationViewControl_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            try
            {
                if (args.IsSettingsInvoked)
                {
                    ContentFrame.Navigate(typeof(DaftarSetting.UniversalSetting), null, args.RecommendedNavigationTransitionInfo);
                }
                else if (args.InvokedItemContainer != null && (args.InvokedItemContainer.Tag != null))
                {
                    Type newPage = Type.GetType(args.InvokedItemContainer.Tag.ToString());
                    if (ContentFrame.SourcePageType == newPage)
                    {
                        return;
                    }
                    ContentFrame.Navigate(newPage, null, args.RecommendedNavigationTransitionInfo);
                    //GC.Collect();
                }
            }
            catch (Exception ex)
            {

            }

        }

        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            try
            {
                NavigationViewControl.IsBackEnabled = ContentFrame.CanGoBack;
                if (ContentFrame.SourcePageType == typeof(DaftarSetting.UniversalSetting))
                {
                    NavigationViewControl.SelectedItem = (NavigationViewItem)NavigationViewControl.SettingsItem;
                    NavigationViewControl.Header = "Pengaturan";
                }
                else if (ContentFrame.SourcePageType != null)
                {
                    NavigationViewControl.Header = ((NavigationViewItem)NavigationViewControl.SelectedItem)?.Content?.ToString();
                    var selectedItem = NavigationViewControl.MenuItems
                                    .OfType<NavigationViewItem>()
                                    .FirstOrDefault(n => n.Tag != null && n.Tag.Equals(ContentFrame.SourcePageType.FullName));
                    if (selectedItem == null) return;
                    NavigationViewControl.SelectedItem = selectedItem;
                }

            }
            catch (Exception ex)
            {

            }
        }
    }
}
