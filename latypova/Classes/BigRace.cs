using System;
using System.Collections.Generic;
using latypova.Interfaces;

namespace latypova.Classes
{
    internal class BigRace
    {
        private List<Team> teams;
        private List<IPlay> games;

        public BigRace()
        {
            teams = new List<Team>();
            games = new List<IPlay>();
        }
        public void AddTeam(Team team)
        {
            teams.Add(team);
        }
        public void AddGame(IPlay game)
        {
            games.Add(game);
        }
        public void RunGames()
        {
            Console.WriteLine("БОЛЬШИЕ ГОНКИ");
            foreach (var game in games)
            {
                Console.WriteLine("Игра: " + game.GetName() );
                foreach (var team in teams)
                {
                    team.PlayGame(game);
                }
            }
        }
    }
}
