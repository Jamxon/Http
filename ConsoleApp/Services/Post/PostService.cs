using ConsoleApp.Models;
using ConsoleApp.Services.Post;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PostModel = ConsoleApp.Models.Post;

namespace ConsoleApp.Services.Post
{
    internal class PostService : IPostService
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/") };

        public async Task GetPosts()
        {
            HttpResponseMessage response = await _http.GetAsync("posts");

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                List<PostModel> posts = JsonSerializer.Deserialize<List<PostModel>>(content);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("--- Postlar ro'yxati (dastlabki 3 tasi) ---");
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"ID: {posts[i].id} | Title: {posts[i].title}");
                }
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task AddPost(PostModel post)
        {
            string jsonPost = JsonSerializer.Serialize(post);
            StringContent contentToSend = new StringContent(jsonPost);

            HttpResponseMessage postResponse = await _http.PostAsync("posts", contentToSend);

            if (postResponse.IsSuccessStatusCode)
            {
                string responseContent = await postResponse.Content.ReadAsStringAsync();
                PostModel createdPost = JsonSerializer.Deserialize<PostModel>(responseContent);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("[POST] Yangi post muvaffaqiyatli qo'shildi:");
                Console.WriteLine($"ID: {createdPost.id} | Title: {createdPost.title}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task EditPost(PostModel post)
        {
            string jsonPost = JsonSerializer.Serialize(post);
            StringContent contentToSend = new StringContent(jsonPost);

            HttpResponseMessage putResponse = await _http.PutAsync($"posts/{post.id}", contentToSend);

            if (putResponse.IsSuccessStatusCode)
            {
                string responseContent = await putResponse.Content.ReadAsStringAsync();
                PostModel updatedPost = JsonSerializer.Deserialize<PostModel>(responseContent);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[PUT] Post (ID: {post.id}) muvaffaqiyatli yangilandi:");
                Console.WriteLine($"Yangi Title: {updatedPost.title}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task DeletePost(int id)
        {
            HttpResponseMessage deleteResponse = await _http.DeleteAsync($"posts/{id}");

            if (deleteResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[DELETE] ID: {id} bo'lgan post o'chirildi.");
                Console.WriteLine($"Status: {deleteResponse.StatusCode}");
                Console.WriteLine("--------------------------------------------------");
            }
        }
    }
}