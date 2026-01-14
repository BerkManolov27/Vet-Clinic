namespace VetClinicConsole
{
    public class Cat : Animal
    {
        public string FavoriteToy { get; set; }

        public Cat(string name, string breed, string history, string color, double weight, string toy)
            : base(name, breed, history, color, weight)
        {
            FavoriteToy = toy;
        }

        public override string GetTypeLabel() => "Cat";
    }
}