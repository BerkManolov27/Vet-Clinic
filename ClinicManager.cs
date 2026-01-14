using System;
using System.Collections.Generic;
using System.Linq;

namespace VetClinicConsole
{
    public class ClinicManager
    {
        private List<Animal> animals;

        public ClinicManager()
        {
            animals = new List<Animal>();
            SeedData();  // Load sample data on startup
        }

        // adding fake data so there is something to see right away
        private void SeedData()
        {
            animals.Add(new Dog("Max", "Husky", "Healthy", "Grey/White", 22.5));
            animals.Add(new Cat("Luna", "Persian", "Vaccinated", "White", 4.1, "Mouse Toy"));
            animals.Add(new Dog("Bella", "Labrador", "Leg Injury", "Black", 30.0));
        }

        public void AddAnimal(Animal animal)
        {
            animals.Add(animal);
        }

        public bool RemoveAnimal(int index)
        {
            if (IsValidIndex(index))
            {
                animals.RemoveAt(index);
                return true;
            }
            return false;
        }

        public Animal GetAnimal(int index) => IsValidIndex(index) ? animals[index] : null;

        private bool IsValidIndex(int index) => index >= 0 && index < animals.Count;

        // Printing the table
        public void PrintTable(List<Animal> sourceList = null)
        {
            var list = sourceList ?? animals;

            if (list.Count == 0)
            {
                ConsoleUI.PrintError("No records found.");
                return;
            }

            Console.WriteLine(new string('-', 95));
            Console.WriteLine($"| {"#",-3} | {"Type",-6} | {"Name",-15} | {"Breed",-15} | {"Weight",-8} | {"Status",-10} |");
            Console.WriteLine(new string('-', 95));

            for (int i = 0; i < list.Count; i++)
            {
                var a = list[i];
                string status = a.IsAdopted ? "ADOPTED" : "Available";
                ConsoleColor statusColor = a.IsAdopted ? ConsoleColor.DarkGray : ConsoleColor.Green;

                Console.Write($"| {i + 1,-3} | {a.GetTypeLabel(),-6} | {a.Name,-15} | {a.Breed,-15} | {a.Weight + "kg",-8} | ");

                Console.ForegroundColor = statusColor;
                Console.Write($"{status,-10}");
                Console.ResetColor();
                Console.WriteLine(" |");
            }
            Console.WriteLine(new string('-', 95));
        }

        public List<Animal> FilterAnimals(string type)
        {
            if (type == "Dog") return animals.OfType<Dog>().Cast<Animal>().ToList();
            if (type == "Cat") return animals.OfType<Cat>().Cast<Animal>().ToList();
            if (type == "Adopted") return animals.Where(a => a.IsAdopted).ToList();
            return animals;
        }
    }
}