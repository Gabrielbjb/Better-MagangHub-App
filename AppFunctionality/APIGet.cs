using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace maganghub.AppFunctionality
{
    internal class APIGet
    {
        public static async Task<HttpResponseMessage> HTTP(string urlWebsite)
        {

            var client = new HttpClient();
            // Membuat HttpRequestMessage
            var request = new HttpRequestMessage(HttpMethod.Get, urlWebsite);

            // Menambahkan header yang biasa dikirim oleh browser
            request.Headers.Add("User-Agent", "BetterMagangHub/1.0 (https://www.gabrielbjb.my.id/)");
            request.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            request.Headers.Add("Accept-Language", "en-US,en;q=0.9");
            request.Headers.Add("Connection", "keep-alive");
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("Connection", "keep-alive");
            return await client.SendAsync(request);
        }
    }
}
