using System;

namespace dom9.HomeworkExercise
{
    internal interface IFigure
    {
        void MoveOrdinata(double value);
        void MoveAbscissa(double value);
        void ChangeColor(string newColor);
        bool IsVisible();
        void PrintInfo();
    }
}
