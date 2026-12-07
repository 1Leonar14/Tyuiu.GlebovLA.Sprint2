using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.GlebovLA.Sprint2.Task7.V4.Lib
{
    public class DataService : ISprint2Task7V4
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            // предел от -1 до 1, выше оси X, проверяет не вышла ли точка за пределы полукруга
            bool inSemiCircle = (x >= -1) && (x <= 1) && (y >= 0) && (y <= Math.Sqrt(1 - Math.Pow(x, 2)));
            // проверка что точка не находится в белой четверти круга:
            // x <= 0 проверяет левую часть полукруга
            // x^2 + y^2 >= 0.3^2 проверяет что точка находится за пределами маленького круга или на его границе
            bool outsideSmallCircle = (x <= 0) || (Math.Pow(x, 2) + Math.Pow(y, 2) >= Math.Pow(0.3, 2));
            // если оба условия истинны true
            return inSemiCircle && outsideSmallCircle;
        }
    }
}