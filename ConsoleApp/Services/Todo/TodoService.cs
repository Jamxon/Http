using ConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp.Services.Todo
{
    internal class TodoService : ITodoService
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/") };

        public async Task GetTodos()
        {
            HttpResponseMessage response = await _http.GetAsync("todos");

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                List<ConsoleApp.Models.Todo> todos = JsonSerializer.Deserialize<List<ConsoleApp.Models.Todo>>(content);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("--- Vazifalar ro'yxati (dastlabki 3 tasi) ---");
                for (int i = 0; i < 3; i++)
                {
                    string status = todos[i].completed ? "Bajarilgan" : "Bajarilmagan";
                    Console.WriteLine($"ID: {todos[i].id} | Status: {status} | Title: {todos[i].title}");
                }
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task AddTodo(ConsoleApp.Models.Todo todo)
        {
            string jsonTodo = JsonSerializer.Serialize(todo);
            StringContent contentToSend = new StringContent(jsonTodo);

            HttpResponseMessage postResponse = await _http.PostAsync("todos", contentToSend);

            if (postResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("[POST] Yangi vazifa muvaffaqiyatli qo'shildi!");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task EditTodo(ConsoleApp.Models.Todo todo)
        {
            string jsonTodo = JsonSerializer.Serialize(todo);
            StringContent contentToSend = new StringContent(jsonTodo);

            HttpResponseMessage putResponse = await _http.PutAsync($"todos/{todo.id}", contentToSend);

            if (putResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[PUT] Vazifa (ID: {todo.id}) muvaffaqiyatli yangilandi.");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task DeleteTodo(int id)
        {
            HttpResponseMessage deleteResponse = await _http.DeleteAsync($"todos/{id}");

            if (deleteResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[DELETE] ID: {id} bo'lgan vazifa o'chirildi.");
                Console.WriteLine("--------------------------------------------------");
            }
        }
    }
}