using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Services.Tarteeb
{
    internal interface ITarteebApiService
    {
        Task GetApiAsync();
        Task ReadFileAsync();
    }
}
