using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04.DelegateAsParameter
{
    public delegate bool FilterDelegate(int Number);
    public delegate int TransFormDelefate(int Number);
    internal class NumberProcessor
    {
        #region Example 01
        public static List<int>Filter(List<int>Numbers, FilterDelegate filter)
        {
            List<int> Result = new();
            foreach(int  n in Numbers)
            {
                if(filter(n))
                {
                    Result.Add(n);
                }
            }
            return Result;
        }
        public static bool IsEven(int n) => n % 2 == 0;
        public static bool IsPositive(int n) => n > 0;
        public static bool IsGreaterThanTen(int n) => n > 10;
        #endregion
        #region Example 02
         public static List<int>TransForm(List<int>Numbers,TransFormDelefate transForm)
        {
            List<int> Result = new();
            foreach (var item in Numbers)
            {
                Result.Add(transForm(item));
            }
            return Result;
        }
        public static int Double(int n) => n * 2;
        public static int Square(int n) => n * n;
        #endregion
    }
}
