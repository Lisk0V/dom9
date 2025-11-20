using System;

namespace dom9.HomeworkExercise
{
    internal class Point : Figure
    {
        public Point(string color, bool visible, double x, double y) : base(color, visible, x, y)
        {
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Точка: Цвет={color}, Видимость={visible}, Позиция=({x},{y})");
        }
    }
}
