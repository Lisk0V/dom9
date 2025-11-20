using System;

namespace dom9.HomeworkExercise
{
    internal class Circle : Point
    {
        private double radius;

        public Circle(string color, bool visible, double x, int y, double radius) : base(color, visible, x, y)
        {
            this.radius = radius;
        }
        public override double CalculateArea()
        {
            return Math.PI * radius * radius;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"Окружность: Цвет = {color}, Видимость = {visible}, " + $"Позиция = ({x},{y}), Радиус = {radius}, Площадь = {CalculateArea()}");
        }
    }
}
