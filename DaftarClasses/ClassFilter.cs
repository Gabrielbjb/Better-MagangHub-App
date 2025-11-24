using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace maganghub.DaftarClasses
{
    public class LocationFilterData
    {
        public List<string> KodeWilayahProvinsi { get; set; }
        public List<string> KodeWilayahKotaKab { get; set; }
    }
    public class CompanyFilterData
    {
        public List<string> JenisPerusahaan { get; set; }
        public List<string> IDPerusahaan { get; set; }
        public List<TemplateKuota> KuotaPerusahaan { get; set; }
        public List<TemplateKuota> KotaTerdaftar { get; set; }
        public bool showReachedKuota { get; set; } = false;
    }

    public class TemplateKuota
    {
        public int Min { get; set; }
        public int Max { get; set; }
    }

    public class FilterDataDiri
    {
        public List<string> idStudi { get; set; }
        public List<string> jenjang { get; set; }
    }
}
