using System;
using System.Linq;
using CodeFirstConsoleApp.Data;
using CodeFirstConsoleApp.Models;

namespace CodeFirstConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new SchoolContext())
            {
                db.Database.EnsureCreated();

                if (!db.Students.Any())
                {
                    db.Students.Add(new Student { Name = "John Doe", Age = 20 });
                    db.SaveChanges();
                    Console.WriteLine("Student added.");
                }

                foreach (var s in db.Students.ToList())
                {
                    Console.WriteLine($"Id={s.Id} Name={s.Name} Age={s.Age}");
                }
            }

            Console.WriteLine("Done.");
            Console.ReadKey();
        }
    }
}