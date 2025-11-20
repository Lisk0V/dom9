using System;
using System.Collections.Generic;
using latypova.Interfaces;

namespace latypova.Classes
{
    internal class Team
    {
        public string Country { get; }
        public int Peoples { get; }

        public Team(string country)
        {
            Country = country;
            Peoples = 15;
        }

        public void PlayGame(IPlay game)
        {
            Console.WriteLine("Команда "  + Country + "Участников : " + Peoples);
            game.Play();
            Console.WriteLine();
        }
    }
}
