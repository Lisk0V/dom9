using System;

namespace dom9.HomeworkExercise
{
    internal class Rectangle : Point
    {
        private double width, height;

        public Rectangle(string color, bool visible, double x, double y, double width, double height) : base(color, visible, x, y)
        {
            this.width = width;
            this.height = height;
        }
        public override double CalculateArea()
        {
            return width * height;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"Прямоугольник: Цвет = {color}, Видимость = {visible}, " + $"Позиция = ({x},{y}), Ширина = {width}, Высота = {height}, " + $"Площадь = {CalculateArea()}");
            
        }
    }
}
