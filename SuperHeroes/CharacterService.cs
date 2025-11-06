using System;
using System.Collections.Generic;
using System.Text;

namespace SuperHeroes
{
    public class CharacterService
    {
        private readonly AppDbContext db;

        public CharacterService()
        {
            db = new AppDbContext();
        }

        public void AddHero(Hero h)
        {
            db.Heroes.Add(h);
            db.SaveChanges();
            Console.WriteLine($"Hero {h.Name} was saved");
        }

        public void AddVillain(Villain v)
        {
            db.Villains.Add(v);
            db.SaveChanges();
            Console.WriteLine($"Villain {v.Name} was saved");
        }

        public List<Hero> GetHeroes()
        {
            return db.Heroes.ToList();
        }

        public List<Villain> GetVillains()
        {
            return db.Villains.ToList();
        }
    }
}
