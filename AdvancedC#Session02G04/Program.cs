using AdvancedC_Session02G04.BasicDelegate;
using AdvancedC_Session02G04.BuiltInDelegate;
using AdvancedC_Session02G04.DelegateAsParameter;
using AdvancedC_Session02G04.MultiCastDelegate;
using AdvancedC_Session02G04.MultiCastReturnValues;

namespace AdvancedC_Session02G04
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Delegate
            #region Basics Delegate [Calculator Example]

            //int A = 10, B = 5;
            //Step 03:
            //MathOperation add = Calculator.Add;
            //Step 04
            //Console.WriteLine($"add(A,B)={add(A,B)}");
            //MathOperation subtract = Calculator.Subtract;
            //Console.WriteLine($"subtract(A,B)={subtract(A,B)}");
            //Reassigning Delegate
            //MathOperation Operation = Calculator.Add;
            //Console.WriteLine($"Operation(A,B):{Operation(A,B)}");
            //Operation = Calculator.Subtract;
            //Console.WriteLine($"Operation(A,B):{Operation(A, B)}");


            #endregion

            #region Delegates as Method Parameters
            //List<int> Numbers = new() { 1, -2, 3, -4, 5, 7, 15, 12 };
            //Helper.PrintList("Numbers", Numbers);

            //List<int> Evens = NumberProcessor.Filter(Numbers, NumberProcessor.IsEven);
            //Helper.PrintList("Filter(IsEven)", Evens);

            //List<int> Positives = NumberProcessor.Filter(Numbers, NumberProcessor.IsPositive);
            //Helper.PrintList("Filter(IsPositive)", Positives);

            //List<int> GreaterThan10 = NumberProcessor.Filter(Numbers, NumberProcessor.IsGreaterThanTen);
            //Helper.PrintList("Filter(GreaterThan10)", GreaterThan10);

            //List<int> Doubled = NumberProcessor.TransForm(Numbers, NumberProcessor.Double);
            //Helper.PrintList("Transform(Double)", Doubled);
            //List<int> Square = NumberProcessor.TransForm(Numbers, NumberProcessor.Square);
            //Helper.PrintList("Transform(Square)", Square);
            #endregion

            #region Multicast Delegates
            //NotifyDelegate notify = NotificationService.SendEmail;
            //notify += NotificationService.SendSMS;
            //notify += NotificationService.SendPush;
            ////-------------------
            ////Invoking MultiCast Delegate
            //notify("Order Confirmed");
            //Console.WriteLine("====================");
            ////Removing SMS From Chain
            //notify -= NotificationService.SendSMS;
            //notify("Order Shipped");
            //Console.WriteLine("=======================");
            //// Adding More Handlers
            //notify += NotificationService.LogToConsole;
            //notify("Order Deliverd");


            #endregion

            #region Multicast Return Values

            //ProcessDelegate process = Processor.AddTen;
            //process += Processor.MultiplyByTwo;
            //int input = 5;
            ////int Result = process(input);
            ////Console.WriteLine($"Result:{Result}");

            ////To Get All Return Values, Iterate Manaully
            //Delegate[] delegates = process.GetInvocationList();
            //Console.WriteLine($"InvocationList Has {delegates.Length}");
            //foreach (ProcessDelegate del in delegates)
            //{
            //    int Result = del(input);
            //    Console.WriteLine($"Result:{ Result}");
            //}
            #endregion

            #region Built-in Delegates - Action
            //Action greet = ActionExamples.Greet;
            //greet();

            //Action<string> greetPerson = ActionExamples.GreetPerson;
            //greetPerson("Rana");

            //Action<string, int> greetPersonWithAge = ActionExamples.GreetWithAge;
            //greetPersonWithAge("Rana", 35);


            #endregion

            #region Built-in Delegates - Func
            ////Func<int> GetRandomNumber = FuncExamples.GetRandomNumber;
            ////Console.WriteLine($"GetRandomNumber():{GetRandomNumber()}");

            ////Func<int, int> Square = FuncExamples.Square;
            ////Console.WriteLine($"Square(7):{Square(7)}");

            ////Func<int, int, int> addFunc = FuncExamples.Add;
            ////Console.WriteLine($"add(10,20):{addFunc(10,20)}");
            //Func<int, bool> IsEven = FuncExamples.IsEven;
            //Console.WriteLine($"IsEven(4):{IsEven(4)} => IsEven(9):{IsEven(9)}");

            #endregion

            #region Built-in Delegates - Predicate
            //Predicate<int> IsPositive = PredicateExamples.IsPositive;
            //Predicate<string> IsLong = PredicateExamples.IsLong;

            ////Console.WriteLine(IsPositive(5));
            ////Console.WriteLine(IsPositive(-2));

            ////Console.WriteLine(IsLong("Hello"));
            ////Console.WriteLine(IsLong("Programming"));
            ////Using Predicate With List Methods
            //List<int> Numbers = new() { -5, 3, -2, 8, 9, 4 };
            //Predicate<int> IsNegative = PredicateExamples.IsNegative;
            //List<int> Negatives = Numbers.FindAll(IsNegative);
            //Helper.PrintList("Find All Negative Numbers:", Negatives);




            #endregion

            #region Anonymous Methods And Lambda Expressions

            //Syntax: delegate(Paramters){Body}
            #region Action
            //Action<string> greetPerson = ActionExamples.GreetPerson;
            //Action<string> greetPerson = delegate (string Name) { Console.WriteLine($"Hello,{Name}"); };
            //greetPerson=Name=> Console.WriteLine($"Hello,{Name}");
            //greetPerson("Rana");
            #endregion
            #region Func
            //Func<int, int, int> addFunc = FuncExamples.Add;
            //addFunc = delegate (int X, int Y) { return X + Y; };
            //addFunc = (X, Y) => X + Y;
            //Console.WriteLine($"addFunc(10,20):{addFunc(10, 20)}");
            #endregion
            #region Predicate
            //Predicate<int> IsPositive = PredicateExamples.IsPositive;
            //IsPositive = delegate (int n) { return n > 0; };
            //IsPositive = n => n > 0;
            //Console.WriteLine(IsPositive(-5));
            #endregion

            #endregion

            #region Lambda Closures


            #region Problem 
            //List<Func<bool>> Checks = new();
            //for (int i = 1; i <=3; i++)
            //{
            //    Checks.Add( () => i % 2 == 0);
            //}
            //foreach(var Check in Checks)
            //{
            //    Console.WriteLine(Check());
            //}
            #endregion

            #region Solution
            List<Func<bool>> Checks = new();
            for (int i = 1; i <= 3; i++)
            {

                
               int Copy = i;
               Checks.Add(() => i % 2 == 0);
                
            }
            foreach (var Check in Checks)
            {
                Console.WriteLine(Check());
            }
            #endregion

            #endregion
            #endregion
        }
    }
}
