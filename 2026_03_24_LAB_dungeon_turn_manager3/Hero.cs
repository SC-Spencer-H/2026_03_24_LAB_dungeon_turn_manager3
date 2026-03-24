using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    public class Hero
    {
        public string Name { get; set; }
        public HeroClass Class { get; set; }
        public int Health { get; set; }

        public Hero(string name, HeroClass myClass)
        {
            Name = name;
            Class = myClass;
        }

        public int CalculateDamage()
        {
            return Class switch
            {
                HeroClass.Warrior => Random.Shared.Next(5, 11),
                HeroClass.Mage => Random.Shared.Next(7, 9),
                HeroClass.Rogue => Random.Shared.Next(3, 16),
            };
        }
    }

    public enum HeroClass
    {
        Warrior,
        Mage,
        Rogue,
    }
}
