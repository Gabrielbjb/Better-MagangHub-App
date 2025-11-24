using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace maganghub.DaftarContentDialog;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ContentDialogFilterCompanyData : Page
{
    public ContentDialogFilterCompanyData()
    {
        InitializeComponent();
    }

    public void CompanyTypeButton(object sender, RoutedEventArgs e)
    {
        // ToggleButton
        var companyTypeButton = sender as ToggleButton;
        if (companyTypeButton != null)
        {
            if (companyTypeButton.IsChecked == true)
            {
                System.Diagnostics.Debug.WriteLine("Tipe Perusahaan " + companyTypeButton.Content + " dipilih");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Tipe Perusahaan " + companyTypeButton.Content + " tidak dipilih");
            }
        }
    }
}
