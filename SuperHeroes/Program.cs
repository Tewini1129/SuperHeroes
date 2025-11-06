namespace SuperHeroes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Service = new CharacterService();

            Hero hero = new Hero();
            hero.Name = "bruce Wayne";
            hero.SuperheroName = "Batman";
            hero.Age = 40;

            Service.AddHero(hero);

            Villain villain = new Villain();
            villain.Name = "Joker";
            villain.PunchLine = "hahaha hehehe hohoho";
            villain.Age = 12;

            Service.AddVillain(villain);


            var heroes = Service.GetHeroes();
            Console.WriteLine("\n\n--- All Heroes ---");

            foreach(var h in heroes)
            {
                Console.WriteLine($"{h.Name} {h.SuperheroName} {h.Age}");
            }


            var villains = Service.GetVillains();

            Console.WriteLine("\n\n--- All Villains ---");
            foreach(var v in villains)
            {
                Console.WriteLine($"{v.Name} {v.PunchLine} {v.Age}");
            }
        }
    }
}
