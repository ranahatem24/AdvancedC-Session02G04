using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04.MultiCastReturnValues
{
    internal delegate int ProcessDelegate(int Value);
    internal class Processor
    {
        public static int AddTen(int Value)
        {
            return Value + 10;
        }
        public static int MultiplyByTwo(int Value)
        {
            return Value * 2;
        }
    }
}
