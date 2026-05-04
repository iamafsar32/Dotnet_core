// Hello World in C# / .NET
using System;

namespace MyFirstApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How Many Members are Joind today: ");
            int num = int.Parse(Console.ReadLine());
            List<string> names = new List<string>();
            Console.WriteLine("Enter the names of the members:");
            for(int i=1; i <= num; i++)
            {
                names.Add(Console.ReadLine());
            }
            Console.WriteLine("Members who joined today:");
            foreach(string name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}