using System;

namespace dom9.HomeworkExercise
{
    internal abstract class Figure : IFigure
    {
        protected string color;
        protected bool visible;
        protected double x, y;
        public Figure(string color, bool visible, double x, double y)
        {
            this.color = color;
            this.visible = visible;
            this.x = x;
            this.y = y;
        }

        
        public virtual void MoveAbscissa(double value)
        {
            x += value;
            Console.WriteLine($"Фигура перемистилась по горизонтали на {value}. Новая позиция: ({x}, {y})");
        }
        public virtual void MoveOrdinata(double value)
        {
            y += value;
            Console.WriteLine($"Фигура переместилась по вертикали на {value}. Новая позиция: ({x}, {y})");
        }
        public virtual void ChangeColor(string newColor)
        {
            color = newColor;
            Console.WriteLine($"Цвет изменен на: {newColor}");
        }
        public bool IsVisible()
        {
            return visible;
        }

        public abstract void PrintInfo();

        public virtual double CalculateArea()
        {
            return 0;
        }
    }
}
