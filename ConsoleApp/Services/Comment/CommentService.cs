using ConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CommentModel = ConsoleApp.Models.Comment;


namespace ConsoleApp.Services.Comment
{
    internal class CommentService : ICommentService
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/") };

        public async Task AddComment(CommentModel comment)
        {
            string jsonComment = JsonSerializer.Serialize(comment);
            StringContent contentToSend = new StringContent(jsonComment);

            HttpResponseMessage postResponse = await this._http.PostAsync("comments", contentToSend);

            if (postResponse.IsSuccessStatusCode)
            {
                string responseContent = await postResponse.Content.ReadAsStringAsync();
                CommentModel createdComment = JsonSerializer.Deserialize<CommentModel>(responseContent);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("[POST] Yangi comment muvaffaqiyatli qo'shildi:");
                Console.WriteLine($"ID: {createdComment.id} | Name: {createdComment.name}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task EditComment(CommentModel comment)
        {
            string jsonComment = JsonSerializer.Serialize(comment);
            StringContent contentToSend = new StringContent(jsonComment);

            HttpResponseMessage putResponse = await this._http.PutAsync($"comments/{comment.id}", contentToSend);

            if (putResponse.IsSuccessStatusCode)
            {
                string responseContent = await putResponse.Content.ReadAsStringAsync();
                CommentModel updatedComment = JsonSerializer.Deserialize<CommentModel>(responseContent);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[PUT] Comment (ID: {comment.id}) muvaffaqiyatli yangilandi:");
                Console.WriteLine($"Yangi Name: {updatedComment.name}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task DeleteComment(int id)
        {
            HttpResponseMessage deleteResponse = await this._http.DeleteAsync($"comments/{id}");

            if (deleteResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"[DELETE] ID: {id} bo'lgan comment o'chirildi.");
                Console.WriteLine($"Status: {deleteResponse.StatusCode}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public async Task GetComments()
        {
            HttpResponseMessage response = await this._http.GetAsync("comments");

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                List<CommentModel> comments = JsonSerializer.Deserialize<List<CommentModel>>(content);

                Console.WriteLine("--- Commentlar ro'yxati (dastlabki 3 tasi) ---");
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"ID: {comments[i].id} | Email: {comments[i].email}");
                }
            }
        }
    }
}