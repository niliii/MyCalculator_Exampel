using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCalculator_Exampel
{
    internal interface ICalculate
    {
        int Plus(int number1, int number2);
        int Minus(int number1, int number2);
        int MultiPle    (int number1, int number2);
        int Divide(int number1, int number2);
    }
}
