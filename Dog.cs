namespace VetClinicConsole
{
    public class Dog : Animal
    {
        public Dog(string name, string breed, string history, string color, double weight)
            : base(name, breed, history, color, weight) { }

        public override string GetTypeLabel() => "Dog";
    }
}