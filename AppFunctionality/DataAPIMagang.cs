using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using maganghub.DaftarClasses;

namespace maganghub.AppFunctionality
{

    internal class DataAPIMagang
    {
        public static async Task<List<TemplateMagang>> RefreshData(string ParameterUrl, int UsageFor)
        {
            DataMagang.DaftarMagang.Clear();
            DataMagang.proses = 0;
            return await GetMagangData(ParameterUrl, UsageFor);
        }
        public static async Task<List<TemplateMagang>> GetMagangData(string ParameterUrl, int UsageFor)
        {
            try
            {
                HttpResponseMessage response = await APIGet.HTTP($"https://maganghub.kemnaker.go.id/be/v1/api/list/vacancies-aktif?order_by=jumlah_kuota&order_direction=DESC{ParameterUrl}");
                if (!response.IsSuccessStatusCode)
                {
                    DataMagang.status = "Gagal Mengambil Data Magang";
                    DataMagang.proses = 100;
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(content);
                int jumlahData = json["data"].Count();

                List<TemplateMagang> TemporaryData = new();
                foreach (var data in json["data"])
                {
                    bool isGovernment = false;
                    if (data["government_agency"]["government_agency_name"].Type != JTokenType.Null)
                    {
                        isGovernment = true;
                    }

                    List<TemplateProgramStudi> isiProgramStudy = new();
                    JArray programStudiArray = JArray.Parse(data["program_studi"].ToString());
                    foreach (var programStudi in programStudiArray)
                    {
                        isiProgramStudy.Add(new TemplateProgramStudi
                        {
                            id_program_studi = programStudi["id"].ToString(),
                            program_studi = programStudi["title"].ToString()
                        });
                    }

                    List<string> isiJenjang = new();
                    JArray jenjangArray = JArray.Parse(data["jenjang"].ToString());
                    foreach (var jenjang in jenjangArray)
                    {
                        isiJenjang.Add(jenjang.ToString());
                    }

                    TemporaryData.Add(new TemplateMagang
                    {
                        id_posisi = data["id_posisi"].ToString(),
                        posisi = data["posisi"].ToString(),
                        deskripsi_posisi = data["deskripsi_posisi"].ToString(),
                        syarat_khusus = data["syarat_khusus"].ToString(),
                        usia_minimal = data["usia_minimal"].ToString(),
                        usia_maksimal = data["usia_maksimal"].ToString(),
                        revisi = data["revisi"].ToString(),
                        id_kondisi_fisik = data["id_kondisi_fisik"].ToString(),
                        id_program = data["id_program"].ToString(),
                        created_at = data["created_at"].ToString(),
                        updated_at = data["updated_at"].ToString(),
                        kode_kbji = data["kode_kbji"].ToString(),
                        penempatan = data["penempatan"].ToString(),
                        id_jenis_kelamin = data["id_jenis_kelamin"].ToString(),
                        id_status_posisi = data["id_status_posisi"].ToString(),
                        jumlah_kuota = data["jumlah_kuota"].ToString(),
                        jumlah_terdaftar = data["jumlah_terdaftar"].ToString(),
                        program_studi = isiProgramStudy,
                        jenjang = isiJenjang,
                        ref_status_posisi = data["ref_status_posisi"].ToString(),
                        program = data["program"].ToObject<TemplateMagangProgram>(),
                        perusahaan = data["perusahaan"].ToObject<TemplateMagangPerusahaan>(),
                        isGovernment = isGovernment
                    });
                    DataMagang.proses += 100.0 / jumlahData;
                }
                System.Diagnostics.Debug.WriteLine("Jumlah data: "+TemporaryData.Count());
                switch (UsageFor)
                {
                    case 0:
                        DataMagang.DaftarMagang = TemporaryData;
                        return null;
                    case 1:
                        return TemporaryData;
                    default:
                        return null;
                }
            }
            catch (Exception ex)
            {
                DataMagang.status = "Terjadi Kesalahan: " + ex.Message;
                DataMagang.proses = 100;
                return null;
            }

            System.Diagnostics.Debug.WriteLine("Jumlah Data Magang: " + DataMagang.DaftarMagang.Count);
        }
    }
}
