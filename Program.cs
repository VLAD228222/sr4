using System;
using MyLibrary;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Дейко Влад");
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Робота з класами CCircle та Cylinder ===");

            Cylinder c1 = new Cylinder();
            Cylinder c2 = new Cylinder(3, 0, 0, 5);
            Cylinder c3 = new Cylinder(2.5, 1, 1, 10);

            Console.WriteLine("\nЦиліндр 1:");
            c1.Show();

            Console.WriteLine("\nЦиліндр 2:");
            c2.Show();

            Console.WriteLine("\nЦиліндр 3:");
            c3.Show();

            Console.ReadKey();
        }
    }
}