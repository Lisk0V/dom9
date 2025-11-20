using latypova.Classes;
using latypova.Interfaces;
using System;

namespace latypova
{
    class Program
    {
        static void Main(string[] args)
        {
            BigRace games = new BigRace();
            games.AddTeam(new Team("Россия"));
            games.AddTeam(new Team("Франция"));
            games.AddTeam(new Team("Казахстан"));
            games.AddTeam(new Team("Китай"));

            games.AddGame(new BeachGame());
            games.AddGame(new MouseCatchGame());
            games.AddGame(new SeaGame());
            games.AddGame(new FishingGame());
            games.AddGame(new PostmenGame());
            games.AddGame(new HillGame());

            games.AddGame(new Chess());

            games.RunGames();

        }
    }

}


