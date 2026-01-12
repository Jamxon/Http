using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Services.User
{
    internal interface IUserService
    {
        Task GetUsers();
        Task AddUser(ConsoleApp.Models.User user);
        Task EditUser(ConsoleApp.Models.User user);
        Task DeleteUser(int id);
    }
}
