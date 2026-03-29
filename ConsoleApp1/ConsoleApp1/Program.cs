using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1
{
    internal class Program
    {
        static async Task Main()
        {
            // Ensure database exists and schema created
            using (var db = new ShelterContext())
            {
                db.Database.EnsureCreated();
            }

            while (true)
            {
                Console.WriteLine("\nDog Shelter Management");
                Console.WriteLine("1. Add dog");
                Console.WriteLine("2. View all dogs (EF Core)");
                Console.WriteLine("3. View available dogs (not adopted) (Dapper)");
                Console.WriteLine("4. View adopted dogs (EF Core)");
                Console.WriteLine("5. Search by name");
                Console.WriteLine("6. Search by id");
                Console.WriteLine("7. Search by breed");
                Console.WriteLine("8. Update dog by id");
                Console.WriteLine("9. Exit");
                Console.Write("Select: ");

                var input = Console.ReadLine();
                if (input == "9") break;

                switch (input)
                {
                    case "1":
                        AddDog();
                        break;
                    case "2":
                        ViewAllEf();
                        break;
                    case "3":
                        await ViewAvailableDapper();
                        break;
                    case "4":
                        ViewAdoptedEf();
                        break;
                    case "5":
                        SearchByName();
                        break;
                    case "6":
                        SearchById();
                        break;
                    case "7":
                        SearchByBreed();
                        break;
                    case "8":
                        UpdateById();
                        break;
                    default:
                        Console.WriteLine("Unknown option");
                        break;
                }
            }
        }

        static void AddDog()
        {
            var dog = new Dog();
            Console.Write("Name: ");
            dog.Name = Console.ReadLine() ?? string.Empty;
            Console.Write("Age: ");
            dog.Age = int.TryParse(Console.ReadLine(), out var a) ? a : 0;
            Console.Write("Breed: ");
            dog.Breed = Console.ReadLine() ?? string.Empty;
            dog.IsAdopted = false;

            using var db = new ShelterContext();
            db.Dogs.Add(dog);
            db.SaveChanges();
            Console.WriteLine($"Added dog with Id={dog.Id}");
        }

        static void ViewAllEf()
        {
            using var db = new ShelterContext();
            var dogs = db.Dogs.AsNoTracking().ToList();
            PrintDogs(dogs);
        }

        static async Task ViewAvailableDapper()
        {
            var connString = "Data Source=shelter.db";
            using var conn = new SqliteConnection(connString);
            await conn.OpenAsync();
            var dogs = await conn.QueryAsync<Dog>("SELECT Id, Name, Age, Breed, IsAdopted FROM Dogs WHERE IsAdopted = 0");
            PrintDogs(dogs.ToList());
        }

        static void ViewAdoptedEf()
        {
            using var db = new ShelterContext();
            var dogs = db.Dogs.AsNoTracking().Where(d => d.IsAdopted).ToList();
            PrintDogs(dogs);
        }

        static void SearchByName()
        {
            Console.Write("Name (partial): ");
            var name = Console.ReadLine() ?? string.Empty;
            using var db = new ShelterContext();
            var dogs = db.Dogs.AsNoTracking().Where(d => d.Name.Contains(name)).ToList();
            PrintDogs(dogs);
        }

        static void SearchById()
        {
            Console.Write("Id: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using var db = new ShelterContext();
            var dog = db.Dogs.Find(id);
            if (dog == null) Console.WriteLine("Not found"); else PrintDogs(new List<Dog> { dog });
        }

        static void SearchByBreed()
        {
            Console.Write("Breed (partial): ");
            var breed = Console.ReadLine() ?? string.Empty;
            using var db = new ShelterContext();
            var dogs = db.Dogs.AsNoTracking().Where(d => d.Breed.Contains(breed)).ToList();
            PrintDogs(dogs);
        }

        static void UpdateById()
        {
            Console.Write("Id: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using var db = new ShelterContext();
            var dog = db.Dogs.Find(id);
            if (dog == null) { Console.WriteLine("Not found"); return; }

            Console.Write($"Name ({dog.Name}): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) dog.Name = name;
            Console.Write($"Age ({dog.Age}): ");
            var ageStr = Console.ReadLine();
            if (int.TryParse(ageStr, out var age)) dog.Age = age;
            Console.Write($"Breed ({dog.Breed}): ");
            var br = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(br)) dog.Breed = br;
            Console.Write($"IsAdopted ({dog.IsAdopted}) [y/n]: ");
            var adopted = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(adopted)) dog.IsAdopted = adopted.ToLower().StartsWith("y");

            db.SaveChanges();
            Console.WriteLine("Updated");
        }

        static void PrintDogs(IEnumerable<Dog> dogs)
        {
            foreach (var d in dogs)
            {
                Console.WriteLine($"Id={d.Id}, Name={d.Name}, Age={d.Age}, Breed={d.Breed}, IsAdopted={d.IsAdopted}");
            }
        }
    }
}
