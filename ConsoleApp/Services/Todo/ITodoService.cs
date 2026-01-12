using System;
using System.Collections.Generic;
using System.Text;
using TodoModel = ConsoleApp.Models.Todo;
namespace ConsoleApp.Services.Todo
{
    internal interface ITodoService
    {
        Task GetTodos();
        Task AddTodo(TodoModel todo);
        Task EditTodo(TodoModel todo);
        Task DeleteTodo(int id);
    }
}
