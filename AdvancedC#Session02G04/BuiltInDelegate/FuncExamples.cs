using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04.BuiltInDelegate
{
    internal class FuncExamples
    {
        public static int GetRandomNumber()
        {
            return new Random().Next(1, 100);
        }
        public static int Square(int Number)
        {
            return Number * Number;
        }
         public static int Add(int X, int Y)
        {
            return X + Y;
        }
        public static bool IsEven(int Number) => Number % 2 == 0;
    }
}
