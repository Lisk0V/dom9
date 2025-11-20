using latypova.Interfaces;
using System;

namespace latypova.Classes
{

    public class BeachGame : IPlay
    {
        public string GetName()
        {
            return "Пляж";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в  'Пляж'");
        }
    }

    public class MouseCatchGame : IPlay
    {
        public string GetName()
        {
            return "Мышеловка";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в 'Мышеловка'");
        }
    }

    public class SeaGame : IPlay
    {
        public string GetName()
        {
            return "Море";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в 'Море'");
        }
    }

    public class FishingGame : IPlay
    {
        public string GetName()
        {
            return "Рыбалка";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в 'Рыбалка'");
        }
    }

    public class PostmenGame : IPlay
    {
        public string GetName()
        {
            return "Почтальоны";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в 'Почтальоны'");
        }
    }

    public class HillGame : IPlay
    {
        public string GetName()
        {
            return "Горка";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в 'Горка'");
        }
    }

    // Новая игра 
    public class Chess : IPlay
    {
        public string GetName()
        {
            return "Шахматы";
        }
        public void Play()
        {
            Console.WriteLine("Команда играет в 'Шахматы'");
        }
    }

}

