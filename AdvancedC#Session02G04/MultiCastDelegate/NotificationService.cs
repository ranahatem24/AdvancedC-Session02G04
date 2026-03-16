using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session02G04.MultiCastDelegate
{
    public delegate void NotifyDelegate(string Message);
    internal class NotificationService
    {
        public static void SendEmail(string Message)
        {
            Console.WriteLine($"[Email]Sending:{Message}");
        }
        public static void SendSMS(string Message)
        {
            Console.WriteLine($"[SMS]Sending:{Message}");
        }
        public  static void SendPush(string Message)
        {
            Console.WriteLine($"[Push]Sneding:{Message}");
        }
         public static void LogToConsole(string Message)
        {
            Console.WriteLine($"[Logging]:{Message}");
        }
    }
}
