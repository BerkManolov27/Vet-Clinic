using System;

namespace VetClinicConsole
{
    class Program
    {
        static ClinicManager clinic = new ClinicManager();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("Veterinary Clinic Management System");
                Console.WriteLine("1. Show Animals (Table View)");
                Console.WriteLine("2. Add New Patient");
                Console.WriteLine("3. Filter Animals");
                Console.WriteLine("4. Manage Patient (Edit/Heal/Adopt/Remove)");
                Console.WriteLine("5. Exit");

                int choice = ConsoleUI.GetInt("Select Option", 1, 5);

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        clinic.PrintTable();
                        Pause();
                        break;
                    case 2: AddNew(); break;
                    case 3: FilterMenu(); break;
                    case 4: ManageMenu(); break;
                    case 5: return;
                }
            }
        }

        static void AddNew()
        {
            ConsoleUI.PrintHeader("Register New Patient");
            int type = ConsoleUI.GetInt("1. Dog / 2. Cat", 1, 2);

            string name = ConsoleUI.GetString("Name");
            string breed = ConsoleUI.GetString("Breed");
            string color = ConsoleUI.GetString("Color");
            string history = ConsoleUI.GetString("Medical History");
            double weight = ConsoleUI.GetDouble("Weight (kg)");

            if (type == 1)
                clinic.AddAnimal(new Dog(name, breed, history, color, weight));
            else
            {
                string toy = ConsoleUI.GetString("Favorite Toy");
                clinic.AddAnimal(new Cat(name, breed, history, color, weight, toy));
            }
            ConsoleUI.PrintSuccess("Patient registered locally!");
            Pause();
        }

        static void FilterMenu()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("Filter Results");
            Console.WriteLine("1. Show Dogs Only");
            Console.WriteLine("2. Show Cats Only");
            Console.WriteLine("3. Show Adopted Only");
            Console.WriteLine("4. Show All");

            int choice = ConsoleUI.GetInt("Select filter", 1, 4);
            var filtered = choice switch
            {
                1 => clinic.FilterAnimals("Dog"),
                2 => clinic.FilterAnimals("Cat"),
                3 => clinic.FilterAnimals("Adopted"),
                _ => clinic.FilterAnimals("All")
            };

            clinic.PrintTable(filtered);
            Pause();
        }

        static void ManageMenu()
        {
            Console.Clear();
            clinic.PrintTable();
            ConsoleUI.PrintHeader("Manage Patient");

            Console.Write("Enter ID # to manage (or 0 to cancel): ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0)
            {
                var animal = clinic.GetAnimal(index - 1);
                if (animal == null)
                {
                    ConsoleUI.PrintError("ID not found.");
                    Pause();
                    return;
                }

                Console.Clear();
                ConsoleUI.PrintHeader($"Managing: {animal.Name}");
                Console.WriteLine($"History: {animal.MedicalHistory}");

                Console.WriteLine("\nACTIONS:");
                Console.WriteLine("1. Mark as Adopted");
                Console.WriteLine("2. Add Medical Note (Treatment)");
                Console.WriteLine("3. Update Weight");
                Console.WriteLine("4. DELETE Record");

                int action = ConsoleUI.GetInt("Action", 1, 4);

                switch (action)
                {
                    case 1:
                        animal.IsAdopted = true;
                        ConsoleUI.PrintSuccess("Status updated to Adopted.");
                        break;
                    case 2:
                        string note = ConsoleUI.GetString("Enter treatment details");
                        animal.AddMedicalNote(note);
                        ConsoleUI.PrintSuccess("Medical record updated.");
                        break;
                    case 3:
                        double w = ConsoleUI.GetDouble("New Weight");
                        animal.Weight = w;
                        ConsoleUI.PrintSuccess("Weight updated.");
                        break;
                    case 4:
                        string confirm = ConsoleUI.GetString("Type 'DELETE' to confirm");
                        if (confirm == "DELETE")
                        {
                            clinic.RemoveAnimal(index - 1);
                            ConsoleUI.PrintSuccess("Record deleted.");
                            Pause();
                            return;
                        }
                        else ConsoleUI.PrintError("Deletion cancelled.");
                        break;
                }
            }
            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}