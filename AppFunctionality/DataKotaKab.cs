using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace maganghub.AppFunctionality
{
    class DataKotaKab
    {
        public class TemplateKotaKab
        {
            public string NAMOBJ { get; set; }
            public string KDPKAB { get; set; }
        }
        public class KotaKabupaten
        {
            public List<TemplateKotaKab> DaftarKotaKab { get; set; }
        }
        public static async Task<List<TemplateKotaKab>> getKotaKab(List<string> KDPPUM) {
            var jsonObjectForDateInfo = await APIGet.HTTP(
                $"https://geoservices.big.go.id/rbi/rest/services/BATASWILAYAH/Administrasi_AR_KabKota_50K/MapServer/0/query?where=KDPPUM%20IN%20({string.Join(", ", KDPPUM)})&outFields=NAMOBJ,KDPKAB&f=geojson&returnGeometry=false"
            );
            var jsonString = await jsonObjectForDateInfo.Content.ReadAsStringAsync();
            var jsonData = Newtonsoft.Json.Linq.JObject.Parse(jsonString);
            var kotaKabupaten = new KotaKabupaten
            {
                DaftarKotaKab = new List<TemplateKotaKab>()
            };
            foreach (var feature in jsonData["features"])
            {
                var properties = feature["properties"];
                kotaKabupaten.DaftarKotaKab.Add(new TemplateKotaKab
                {
                    NAMOBJ = properties["NAMOBJ"].ToString(),
                    KDPKAB = properties["KDPKAB"].ToString()
                });
            }
            return kotaKabupaten.DaftarKotaKab;
        }
    }
}
