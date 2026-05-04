// Hello World in C# / .NET
using System;

namespace MyFirstApp
{
    class Program
    {

        static string names(string name)
        {
            Console.WriteLine("Hello " + name);
            return name;
        }

        static void Main(string[] args)
        {
            List<string> namelist = new List<string>();
            Console.Write("Enter the number of names you want to Greet: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the names:");
            for (int i=0; i < num; i++)
            {
                namelist.Add(Console.ReadLine());
            }
            foreach(string name in namelist)
            {
                names(name);
            }
        }
    }
}