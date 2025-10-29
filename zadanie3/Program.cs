using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class UlamkiApp
    {
        public static object fizzBuzz(object input)
        {
            if (!(input is int))
                return double.NaN;

            int number = (int)input;

            if (number % 3 == 0 && number % 5 == 0)
                return "FizzBuzz";

            if (number % 3 == 0)
                return "Fizz";

            if (number % 5 == 0)
                return "Buzz";

            return number;
        }

        static void Main(string[] args)
        {
            Console.WriteLine($"{fizzBuzz(false)}");
        }
    }
}
