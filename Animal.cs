using System;

namespace VetClinicConsole
{
    public abstract class Animal
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Breed { get; set; }
        public string MedicalHistory { get; set; }
        public string Color { get; set; }
        public double Weight { get; set; }
        public bool IsAdopted { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public Animal(string name, string breed, string history, string color, double weight)
        {
            Name = name;
            Breed = breed;
            MedicalHistory = history;
            Color = color;
            Weight = weight;
            IsAdopted = false;
        }

        public virtual void AddMedicalNote(string note)
        {
            MedicalHistory += $" | [{DateTime.Now.ToShortDateString()}] {note}";
        }

        public abstract string GetTypeLabel();
    }
}