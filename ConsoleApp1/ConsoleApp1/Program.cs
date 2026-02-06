using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите имя: ");
            string name;
            name = Console.ReadLine();
            Console.WriteLine($"Привет, {name}!");
        }
    }
}