using dom9.Classes;
using dom9.HomeworkExercise;
using System;

namespace dom9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Text = "Александр";
            // ACipher
            ICipher aCipher = new ACipher();
            string encodedA = aCipher.Encode(Text);
            string decodedA = aCipher.Decode(encodedA);               
            Console.WriteLine($"Зашифровано  {encodedA}");
            Console.WriteLine($"Расшифровано  {decodedA}\n");
            // BChipher
            ICipher bCipher = new BChiper();
            string encodedB = bCipher.Encode(Text);
            string decodedB = bCipher.Decode(encodedB);
            Console.WriteLine($"Зашифровано  {encodedB}");
            Console.WriteLine($"Расшифровано  {decodedB}\n");

            Point point = new Point("Пурпурный", false, 150, 2760);
            Rectangle rectangle = new Rectangle("Синенький", false, 35, 670, 10.4, 5.4);
            // точка
            point.MoveOrdinata(543);
            point.ChangeColor("Бежевый");
            point.PrintInfo();
            // прямоугольник           
            rectangle.MoveOrdinata(545410);
            rectangle.MoveAbscissa(508);
            Console.WriteLine($"Площадь прямоугольника: {rectangle.CalculateArea()}\n");

        }
    }
}
