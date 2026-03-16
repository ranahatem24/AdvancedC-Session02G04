using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04
{
    internal class Helper
    {
        public static void PrintList<T>(string ListName, List<T> list)
        {
            Console.WriteLine($"{ListName}:[{string.Join(",", list)}]");
        }
    }
}
