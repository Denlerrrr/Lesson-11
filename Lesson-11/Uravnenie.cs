using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_11
{
    struct Uravnenie
    {
        double b;
        double k;

        public Uravnenie(double b, double k)
        {
            this.b = b;
            this.k = k;
        }
        public string Root()
        {
                double x = -b / k;
            if (k == 0)
                return "Деление на ноль";
            else 
                return $"Ответ - {x}";
        }
    }
}
