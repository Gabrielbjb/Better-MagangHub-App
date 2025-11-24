using CommunityToolkit.WinUI.Controls;
using maganghub.AppFunctionality;
using maganghub.DaftarClasses;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using static maganghub.FirstPage.Beranda;


namespace maganghub.DaftarContentDialog;

public sealed partial class ContentDialogFilterLocation : Page
{
    public LocationFilterData FilterLocationData { get; set; }
    public ContentDialogFilterLocation(LocationFilterData LocationFilterData)
    {
        FilterLocationData = new LocationFilterData
        {
            KodeWilayahProvinsi = new List<string>(LocationFilterData.KodeWilayahProvinsi),
            KodeWilayahKotaKab = new List<string>(LocationFilterData.KodeWilayahKotaKab)
        };
        InitializeComponent();
        foreach (var child in DaftarProvinsi.Children)
        {
            if (child is ToggleButton toggle)
            {
                if (LocationFilterData.KodeWilayahProvinsi.Contains(toggle.Tag.ToString()))
                {
                    toggle.IsChecked = true;
                }
            }
        }
        CheckKotaKabFirstTime();
    }

    public async void CheckKotaKabFirstTime()
    {
        if (FilterLocationData.KodeWilayahProvinsi.Count == 0)
        {
            MyItemsRepeater.ItemsSource = null;
            KotaKabInfoTextBlock.Visibility = Visibility.Visible;
            return;
        }
        var kotaKabupatenData = await DataKotaKab.getKotaKab(FilterLocationData.KodeWilayahProvinsi);
        KotaKabInfoTextBlock.Visibility = Visibility.Collapsed;
        MyItemsRepeater.ItemsSource = kotaKabupatenData;
        for (int i = 0; i < MyItemsRepeater.ItemsSourceView.Count; i++)
        {
            var element = MyItemsRepeater.GetOrCreateElement(i);
            if (element is ToggleButton toggle)
            {
                if (FilterLocationData.KodeWilayahKotaKab.Contains(toggle.Tag.ToString()))
                {
                    toggle.IsChecked = true;
                }
            }
        }

    }

    public async void ProvinsiButton(object sender, RoutedEventArgs e)
    {
        var provinsiButton = sender as ToggleButton;
        if (provinsiButton != null)
        {
            if (provinsiButton.IsChecked == true)
            {
                if (!FilterLocationData.KodeWilayahProvinsi.Contains(provinsiButton.Tag.ToString()))
                    FilterLocationData.KodeWilayahProvinsi.Add(provinsiButton.Tag.ToString());
            }
            else
            {
                if (FilterLocationData.KodeWilayahProvinsi.Contains(provinsiButton.Tag.ToString()))
                    FilterLocationData.KodeWilayahProvinsi.Remove(provinsiButton.Tag.ToString());
            }
            if (FilterLocationData.KodeWilayahProvinsi.Count == 0)
            {
                MyItemsRepeater.ItemsSource = null;
                KotaKabInfoTextBlock.Visibility = Visibility.Visible;
                return;
            }
            var kotaKabupatenData = await DataKotaKab.getKotaKab(FilterLocationData.KodeWilayahProvinsi);
            KotaKabInfoTextBlock.Visibility = Visibility.Collapsed;
            MyItemsRepeater.ItemsSource = kotaKabupatenData;

        }
    }

    public void KotaKabButton(object sender, RoutedEventArgs e)
    {
        var kotaKabButton = sender as ToggleButton;
        if (kotaKabButton != null)
        {
            if (kotaKabButton.IsChecked == true)
            {
                if (!FilterLocationData.KodeWilayahKotaKab.Contains(kotaKabButton.Tag.ToString()))
                    FilterLocationData.KodeWilayahKotaKab.Add(kotaKabButton.Tag.ToString());
            }
            else
            {
                if (FilterLocationData.KodeWilayahKotaKab.Contains(kotaKabButton.Tag.ToString()))
                    FilterLocationData.KodeWilayahKotaKab.Remove(kotaKabButton.Tag.ToString());
            }
            System.Diagnostics.Debug.WriteLine("Kode Kota/Kab" + kotaKabButton.Tag.ToString().Replace(".", ""));
        }
    }
    public LocationFilterData GetFilterData()
    {
        return FilterLocationData;
    }

}
