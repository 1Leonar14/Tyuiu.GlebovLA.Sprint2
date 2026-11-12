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
        {//                        предел от -1 до 1  | выше оси X |  проверяет не вылезла ли за пределы полукругаа
            bool inSemiCircle = (x >= -1) && (x <= 1) && (y >= 0) && (y <= Math.Sqrt(1 - Math.Pow(x, 2)));
        //        проверка что не в белом полукруге
            bool outsideTriangle = (y >= -x + 0.3);
            // если оба условия истинны true
            return inSemiCircle && outsideTriangle;
        }
    }
}