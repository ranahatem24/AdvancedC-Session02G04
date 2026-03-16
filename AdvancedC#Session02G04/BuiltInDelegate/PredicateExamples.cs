using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04.BuiltInDelegate
{
    internal class PredicateExamples
    {
        public static bool IsPositive(int Number) => Number > 0;
        public static bool IsNegative(int Number) => Number < 0;
        public static bool IsLong(string S)
        {
            return S.Length > 5;
        }

    }
}
