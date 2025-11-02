using lab1.communication;
using lab1.ui;

namespace lab1;

class Program
{
    static void Main(string[] args)
    {
        var router = Router.GetInstance();
        var menuHandler = new MenuHandler(router);
        menuHandler.Run();
    }
}
