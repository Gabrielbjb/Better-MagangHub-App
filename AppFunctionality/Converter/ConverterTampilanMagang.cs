using maganghub.DaftarClasses;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace maganghub.AppFunctionality.Converter
{
    public class ConterterMagang : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {

            string? param = parameter as string;
            if (param == null || value == null)
            {
                return null;
            }
            switch (param)
            {
                case "getImageAPI":
                    return getImageAPI(value);
                case "getNamaPerusahaanAPI":
                    return getNamaPerusahaanAPI(value);
                case "getAlamatPerusahaanAPI":
                    return getAlamatPerusahaanAPI(value);
                case "getStretchImageAPI":
                    return getStretchImageAPI(value);
                case "getGovernmentAPI":
                    return getGovernmentAPI(value);
                case "getJenjangAPI":
                    return getJenjangAPI(value);
                case "getProgramStudiAPI":
                    return getProgramStudiAPI(value);
                default:
                    return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();

        private string getProgramStudiAPI(object programStudiData) { 
            var programStudi = programStudiData as List<TemplateProgramStudi>;
            if (programStudi != null)
            {
                var daftarProgramStudi = programStudi.Select(ps => ps.program_studi).ToList();
                return string.Join(", ", daftarProgramStudi);
            }
            return "?";
        }
        private string getJenjangAPI(object jenjangData)
        {
            var jenjang = jenjangData as List<string>;
            if (jenjang != null)
            {
                return string.Join(", ", jenjang);
            }
            return "?";
        }
        private string getGovernmentAPI(object isGovnermentData)
        {
            var isGovnerment = (bool)isGovnermentData;
            if (isGovnerment)
            {
                return "Visible";
            }
            else
            {
                return "Collapsed";
            }
        }
        private string getStretchImageAPI(object Isiperusahaan) {
            var perusahaan = Isiperusahaan as TemplateMagangPerusahaan;
            if (perusahaan != null)
            {
                if (!string.IsNullOrEmpty(perusahaan.banner))
                {
                    return "Fill";
                }
                else if (!string.IsNullOrEmpty(perusahaan.logo))
                {
                    return "Uniform";
                }
                else
                {
                    //System.Diagnostics.Debug.WriteLine("Gagal load image perusahaan, menggunakan placeholder");
                }

            }
            return "Uniform";
        }
        private string getAlamatPerusahaanAPI(object Isiperusahaan)
        {
            var perusahaan = Isiperusahaan as TemplateMagangPerusahaan;
            if (perusahaan != null)
            {
                if (!string.IsNullOrEmpty(perusahaan.alamat))
                {
                    return perusahaan.alamat;
                }
                else
                {
                    return "Alamat Tidak Diketahui";
                }
            }
            return "?";
        }

        private string getNamaPerusahaanAPI(object Isiperusahaan) { 
            var perusahaan = Isiperusahaan as TemplateMagangPerusahaan;
            if (perusahaan != null)
            {
                if (!string.IsNullOrEmpty(perusahaan.nama_perusahaan))
                {
                    return perusahaan.nama_perusahaan;
                }
                else
                {
                    return "Perusahaan Tidak Diketahui";
                }
            }
            return "?";
        }
        private string getImageAPI(object Isiperusahaan)
        {
            var perusahaan = Isiperusahaan as TemplateMagangPerusahaan;
            if (perusahaan != null)
            {
                if (!string.IsNullOrEmpty(perusahaan.banner))
                {
                    return perusahaan.banner;
                }
                else if (!string.IsNullOrEmpty(perusahaan.logo))
                {
                    return perusahaan.logo;
                }
                else
                {
                    //System.Diagnostics.Debug.WriteLine("Gagal load image perusahaan, menggunakan placeholder");
                }

            }
            return "https://avatars.githubusercontent.com/u/111344809?s=400&u=5140d1cba16c52c02855116f1ff8848128ab8c44&v=4";
        }

    }
}
