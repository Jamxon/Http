using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Services.Tarteeb
{
    internal class TarteebApiService : ITarteebApiService
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://tarteeb-api-prod.azurewebsites.net/api/home/") };

        public async Task GetApiAsync()
        {
            HttpResponseMessage httpResponseMessage = await _http.GetAsync("no-auth");

            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string content = await httpResponseMessage.Content.ReadAsStringAsync();
                Console.WriteLine(content);
            }
            else
            {
                Console.WriteLine("Hatolik");
            }
        }
    }
}
