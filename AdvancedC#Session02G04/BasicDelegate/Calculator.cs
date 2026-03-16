using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04.BasicDelegate
{
    //Step 01:
    public delegate int MathOperation(int X, int Y);
    internal class Calculator
    {
        //Step 02:
        public static int Add(int A, int B) => A + B;
        public static int Subtract(int A, int B) => A - B;
       
    }
}
