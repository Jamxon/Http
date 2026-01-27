//using ConsoleApp.Models;
//using ConsoleApp.Services.Comment;
//using ConsoleApp.Services.Post;
//using ConsoleApp.Services.Todo;
//using ConsoleApp.Services.User;
using ConsoleApp.Services.Tarteeb;

//ICommentService commentService = new CommentService();
//IPostService postService = new PostService();
//ITodoService todoService = new TodoService();
//IUserService userService = new UserService();

var tarteebService = new TarteebApiService();

Task.Run(async () =>
{
    int count = 0;
    while (count < 100)
    {
        await tarteebService.GetApiAsync();
        await tarteebService.ReadFileAsync();
        await Task.Delay(5000);
        count++;
    }
});

Console.ReadKey();


//Console.WriteLine("\n\n[1. COMMENTS TESTI]");
//await commentService.GetComments();

//await commentService.AddComment(new Comment
//{
//    postId = 1,
//    name = "Jamkhan",
//    email = "test@mail.com",
//    body = "Yangi comment"
//});

//await commentService.EditComment(new Comment
//{
//    id = 1,
//    postId = 1,
//    name = "Yangilangan",
//    body = "Tahrirlangan matn"
//});

//await commentService.DeleteComment(5);


//Console.WriteLine("\n\n[2. POSTS TESTI]");
//await postService.GetPosts();

//await postService.AddPost(new Post
//{
//    userId = 1,
//    title = "C# HttpClient",
//    body = "HttpClient darslari"
//});

//await postService.EditPost(new Post
//{
//    id = 1,
//    userId = 1,
//    title = "O'zgartirilgan Post",
//    body = "Yangi tana qismi"
//});

//await postService.DeletePost(10);


//Console.WriteLine("\n\n[3. TODOS TESTI]");
//await todoService.GetTodos();

//await todoService.AddTodo(new Todo
//{
//    userId = 1,
//    title = "Uy vazifasini qilish",
//    completed = false
//});

//await todoService.EditTodo(new Todo
//{
//    id = 1,
//    userId = 1,
//    title = "Vazifa bajarildi",
//    completed = true
//});

//await todoService.DeleteTodo(15);


//Console.WriteLine("\n\n[4. USERS TESTI]");
//await userService.GetUsers();

//var newUserData = new User
//{
//    name = "John Doe",
//    username = "johnd",
//    email = "john@example.com",
//    address = new Address { city = "Tashkent" }
//};
//await userService.AddUser(newUserData);

//await userService.EditUser(new User
//{
//    id = 1,
//    name = "John Updated",
//    username = "john_upd"
//});

//await userService.DeleteUser(2);


//Console.WriteLine("\n===========================================");
//Console.WriteLine("TABRIKLAYMAN! Barcha 4 ta servis muvaffaqiyatli test qilindi.");
//Console.WriteLine("Chiqish uchun xohlagan tugmani bosing...");
//Console.ReadKey();