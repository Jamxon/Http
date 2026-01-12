using ConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp.Services.User
{
    internal class UserService : IUserService
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/") };

        public async Task GetUsers()
        {
            HttpResponseMessage response = await _http.GetAsync("users");

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                List<ConsoleApp.Models.User> users = JsonSerializer.Deserialize<List<ConsoleApp.Models.User>>(content);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("--- Foydalanuvchilar (dastlabki 3 tasi) ---");
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"ID: {users[i].id} | Ism: {users[i].name} | Shahar: {users[i].address.city}");
                }
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task AddUser(ConsoleApp.Models.User user)
        {
            string jsonUser = JsonSerializer.Serialize(user);
            StringContent content = new StringContent(jsonUser);

            var resp = await _http.PostAsync("users", content);
            if (resp.IsSuccessStatusCode)
            {
                string responseContent = await resp.Content.ReadAsStringAsync();
                ConsoleApp.Models.User createdPost = JsonSerializer.Deserialize<ConsoleApp.Models.User>(responseContent);
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("[POST] Yangi foydalanuvchi tizimga qo'shildi.");
                Console.WriteLine($"ID: {createdPost.id} | Name: {createdPost.name}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task EditUser(ConsoleApp.Models.User user)
        {
            string jsonUser = JsonSerializer.Serialize(user);
            StringContent content = new StringContent(jsonUser);

            var resp = await _http.PutAsync($"users/{user.id}", content);
            if (resp.IsSuccessStatusCode)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[PUT] Foydalanuvchi (ID: {user.id}) ma'lumotlari yangilandi.");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task DeleteUser(int id)
        {
            var resp = await _http.DeleteAsync($"users/{id}");
            if (resp.IsSuccessStatusCode)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[DELETE] ID: {id} bo'lgan foydalanuvchi o'chirildi.");
                Console.WriteLine("--------------------------------------------------");
            }
        }
    }
}