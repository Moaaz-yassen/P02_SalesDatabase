using System;
using P02_SalesDatabase.Data;

namespace P02_SalesDatabase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new SalesContext();
            Console.WriteLine("Sales Database ready!");
        }
    }
}