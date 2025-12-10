using System;
namespace ControlFlowDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Welcome to C#.NET");
            }

            Console.WriteLine("Some Other Statement");
            Console.ReadKey();
        }
    }
}