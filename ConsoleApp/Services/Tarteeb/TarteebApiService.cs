using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ConsoleApp.Services.Tarteeb
{
    internal class TarteebApiService : ITarteebApiService
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://tarteeb-api-prod.azurewebsites.net/api/home/") };
        private readonly string _path;
        private readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
        public TarteebApiService()
        {
            string baseDir = AppContext.BaseDirectory;

            string projectRoot = Directory.GetParent(baseDir).Parent.Parent.Parent.FullName;

            _path = Path.Combine(projectRoot, "files");

            if (!Directory.Exists(_path))
            {
                Directory.CreateDirectory(_path);
            }
        }
        public async Task GetApiAsync()
        {
            HttpResponseMessage httpResponseMessage = await _http.GetAsync("no-auth");

            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string content = await httpResponseMessage.Content.ReadAsStringAsync();
                Console.WriteLine(content);

                string today = DateTime.Now.ToString("yyyy-MM-dd");
                string filePath = Path.Combine(_path, $"{today}.txt");
                await semaphore.WaitAsync();
                await File.AppendAllTextAsync(filePath, content + Environment.NewLine);
                semaphore.Release();
            }
            else
            {
                Console.WriteLine("Hatolik");
            }
        }

        public async Task ReadFileAsync()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string filePath = Path.Combine(_path, $"{today}.txt");
            if (File.Exists(filePath))
            {
                await semaphore.WaitAsync();
                string fileContent = await File.ReadAllTextAsync(filePath);
                semaphore.Release();
                Console.WriteLine(fileContent);
            }
            else
            {
                Console.WriteLine("Bugungi fayl topilmadi.");
            }
        }
    }
}
