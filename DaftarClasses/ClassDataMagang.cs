using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace maganghub.DaftarClasses
{
    public static class DataMagang
    {
        public static List<TemplateMagang> DaftarMagang { get; set; }
        public static double proses { get; set; } = 0;
        public static string status { get; set; }
        public static long tanggalperbarui { get; set; }
    }
    public class TemplateMagang
    {
        public string id_posisi { get; set; }
        public string posisi { get; set; }
        public string deskripsi_posisi { get; set; }
        public string syarat_khusus { get; set; }
        public string usia_minimal { get; set; }
        public string usia_maksimal { get; set; }
        public string revisi { get; set; }
        public string id_kondisi_fisik { get; set; }
        public string id_program { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string kode_kbji { get; set; }
        public string penempatan { get; set; }
        public string id_jenis_kelamin { get; set; }
        public string id_status_posisi { get; set; }
        public string jumlah_kuota { get; set; }
        public string jumlah_terdaftar { get; set; }
        public List<TemplateProgramStudi> program_studi { get; set; }
        public List<string> jenjang { get; set; }
        public string ref_status_posisi { get; set; }
        public TemplateMagangProgram program { get; set; }
        public TemplateMagangPerusahaan perusahaan { get; set; }
        public bool isGovernment { get; set; }

    }

    public class TemplateProgramStudi
    {
        public string id_program_studi { get; set; }
        public string program_studi { get; set; }
    }

    public class TemplateMagangPerusahaan
    {
        public string id_perusahaan { get; set; }
        public string id_desa { get; set; }
        public string nama_perusahaan { get; set; }
        public string deskripsi_perusahaan { get; set; }
        public string alamat { get; set; }
        public string logo { get; set; }
        public string banner { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string kode_kabupaten { get; set; }
        public string nama_kabupaten { get; set; }
        public string kode_provinsi { get; set; }
        public string nama_provinsi { get; set; }
    }

    public class TemplateMagangProgram
    {
        public string id_program { get; set; }
        public string id_sumber_dana { get; set; }
        public string id_perusahaan { get; set; }
        public string id_jadwal { get; set; }
    }
}
