using System;
using System.Collections.Generic;
using System.Text;
using PostModel = ConsoleApp.Models.Post;

namespace ConsoleApp.Services.Post
{
    internal interface IPostService
    {
        Task GetPosts();
        Task AddPost(PostModel post);
        Task EditPost(PostModel post);
        Task DeletePost(int id);
    }
}
