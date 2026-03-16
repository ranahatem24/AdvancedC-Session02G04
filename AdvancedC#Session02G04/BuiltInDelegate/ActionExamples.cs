using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04.BuiltInDelegate
{
    public delegate void Greet01();
    public delegate void Greet02(string Name);
    public delegate void Greet03(string Name, int Age);

    internal class ActionExamples
    {
        public  static void Greet()
        {
            Console.WriteLine("Hello");
        }
        public static void GreetPerson(string Name)
        {
            Console.WriteLine($"Hello:{Name}");
        }
         public static void GreetWithAge(string Name, int Age)
        {
            Console.WriteLine($"Hello:{Name}:Your Age Is {Age}Years Old");
        
        }
    }
}
