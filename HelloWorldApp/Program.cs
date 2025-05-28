using System;

namespace HelloWorldApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Manager manager = new Manager();
            manager.Run();
            Console.WriteLine("All work completed. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
