using maganghub.AppFunctionality;
using maganghub.DaftarContentDialog;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using Windows.System;
using maganghub.DaftarClasses;

namespace maganghub.FirstPage
{
    public sealed partial class Beranda : Page
    {
        

        public LocationFilterData LocationFilterContent { get; set; } = new LocationFilterData
        {
            KodeWilayahProvinsi = new List<string>(),
            KodeWilayahKotaKab = new List<string>()
        };

        public CompanyFilterData CompanyFilterContent { get; set; } = new CompanyFilterData
        {
            JenisPerusahaan = new List<string>(),
            IDPerusahaan = new List<string>(),
            KuotaPerusahaan = new List<TemplateKuota>(),
            KotaTerdaftar = new List<TemplateKuota>(),
            showReachedKuota = false
        };

        public FilterDataDiri FilterDataDiriContent { get; set; } = new FilterDataDiri
        {
            idStudi = new List<string>(),
            jenjang = new List<string>()
        };


        public Beranda()
        {
            InitializeComponent();
            ProsesAPI();
        }

        private async void ProsesAPI()
        {
            await AppFunctionality.DataAPIMagang.GetMagangData("&limit=100", 0);
            BasicGridView3.ItemsSource = DataMagang.DaftarMagang;
        }

        public async void NavigateMagangHub(object sender, RoutedEventArgs e)
        {
            var tombol = sender as Button;
            if (tombol != null)
            {
                var uri = new Uri($"https://maganghub.kemnaker.go.id/lowongan/view/{tombol.Tag.ToString()}");
                await Launcher.LaunchUriAsync(uri);
            }
        }

        public void TestingFavorite(object sender, RoutedEventArgs e) { 
            var tombol = sender as Button;
            if (tombol != null)
            {
                if (tombol.Content.ToString() == "\uE734")
                {
                    tombol.Content = "\uE735";
                }
                else
                {
                    tombol.Content = "\uE734";
                }
            }
        }
        private async void AutoSuggestBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                var filter = sender.Text.ToLower();
                if (filter.Length >= 3)
                {
                    List<TemplateMagang> DataMagang = await AppFunctionality.DataAPIMagang.GetMagangData($"&limit=-1&keyword={filter}", 1);
                    if (DataMagang == null || DataMagang.Count == 0)
                    {
                        return;
                    }
                    var suggestions = DataMagang
                        .Where(magang => magang.perusahaan.nama_perusahaan.ToLower().Contains(filter))
                        .Select(magang => magang.perusahaan.nama_perusahaan)
                        .Distinct()
                        .ToList();
                    if (suggestions.Count == 0)
                    {
                        suggestions = DataMagang
                            .Where(magang => magang.posisi.ToLower().Contains(filter))
                            .Select(magang => magang.posisi)
                            .Distinct()
                            .ToList();
                    }
                    System.Diagnostics.Debug.WriteLine("Suggestions Count: " + suggestions.Count);
                    sender.ItemsSource = suggestions;
                }
                else if (filter.Length == 0)
                {
                    BasicGridView3.ItemsSource = DataMagang.DaftarMagang;

                }
            }
        }
        private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args) 
        {
            sender.Text = args.SelectedItem.ToString();
        }

        private async void Control2_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
        {
            var filter = sender.Text.ToLower();
            System.Diagnostics.Debug.WriteLine("Filter: " + filter.Length);
            if (filter.Length >= 3)
            {
                // cek apakah LocationFilterContent, CompanyFilterContent dan FilterDataDiriContent di dalamnya ada isinya, jika ada maka pakai data sebelumnya yang ada di itemsource
                if ((LocationFilterContent.KodeWilayahProvinsi.Count > 0 || LocationFilterContent.KodeWilayahKotaKab.Count > 0) ||
                    (CompanyFilterContent.JenisPerusahaan.Count > 0 || CompanyFilterContent.IDPerusahaan.Count > 0 || CompanyFilterContent.KuotaPerusahaan.Count > 0 || CompanyFilterContent.KotaTerdaftar.Count > 0 || CompanyFilterContent.showReachedKuota) ||
                    (FilterDataDiriContent.idStudi.Count > 0 || FilterDataDiriContent.jenjang.Count > 0))
                {
                    if (BasicGridView3.ItemsSource != null && BasicGridView3.ItemsSource is List<TemplateMagang> existingData && existingData.Count > 0)
                    {
                        var filteredData = existingData
                            .Where(magang => magang.perusahaan.nama_perusahaan.ToLower().Contains(filter) || magang.posisi.ToLower().Contains(filter))
                            .ToList();
                        BasicGridView3.ItemsSource = filteredData;
                        System.Diagnostics.Debug.WriteLine("Filtered data from existing data: " + filteredData.Count);
                    }
                }
                else
                {
                    List<TemplateMagang> DataMagang = await AppFunctionality.DataAPIMagang.GetMagangData($"&limit=-1&keyword={filter}", 1);
                    if (DataMagang == null || DataMagang.Count == 0)
                    {
                        return;
                    }
                    BasicGridView3.ItemsSource = DataMagang;
                }

            }
            else if (filter.Length == 0)
            {
                if (BasicGridView3.ItemsSource != null && BasicGridView3.ItemsSource is List<TemplateMagang> existingData && existingData.Count > 0)
                {
                    BasicGridView3.ItemsSource = DataMagang.DaftarMagang;
                }
            }
        }
        public async void OpenContentDialogFilter(object sender, RoutedEventArgs e)
        {
            var tombol = sender as Button;
            if (tombol != null)
            {
                ContentDialog dialog = new ContentDialog();
                dialog.XamlRoot = this.XamlRoot;
                dialog.Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style;
                dialog.Title = "Filter Magang";
                dialog.PrimaryButtonText = "Terapkan";
                dialog.CloseButtonText = "Batalkan";
                dialog.DefaultButton = ContentDialogButton.Primary;
                object locationFilterControl = null;
                switch (tombol.Tag)
                {
                    case "Location":
                        locationFilterControl = new ContentDialogFilterLocation(LocationFilterContent);
                        dialog.Content = locationFilterControl;
                        break;
                    case "Company":
                        locationFilterControl = new ContentDialogFilterCompanyData();
                        dialog.Content = locationFilterControl;
                        break;
                    default:
                        dialog.Content = new TextBlock() { Text = "Konten tidak tersedia." };
                        break;
                }
                var result = await dialog.ShowAsync();

                if (locationFilterControl is ContentDialogFilterCompanyData companyFilterControl)
                {
                    //CompanyFilterData data = companyFilterControl.GetFilterData();

                }
                else if (locationFilterControl is ContentDialogFilterLocation locationFilter)
                {
                    LocationFilterData data = locationFilter.GetFilterData();
                    if (result == ContentDialogResult.Primary) {
                        if (data != null)
                        {
                            if (!data.KodeWilayahProvinsi.SequenceEqual(LocationFilterContent.KodeWilayahProvinsi))
                            { 

                            }
                            if (!data.KodeWilayahKotaKab.SequenceEqual(LocationFilterContent.KodeWilayahKotaKab)){ 
          

                            }
                        }
                        LocationFilterContent = data;
                    }
                    locationFilterControl = null;
                }
            }
                
        }
    }
}
