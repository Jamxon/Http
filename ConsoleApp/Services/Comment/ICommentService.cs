using ConsoleApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommentModel = ConsoleApp.Models.Comment;

namespace ConsoleApp.Services.Comment
{
    internal interface ICommentService
    {
        Task AddComment(CommentModel comment);

        Task DeleteComment(int id);

        Task EditComment(CommentModel comment);

        Task GetComments();
    }
}