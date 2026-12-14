
using System.ComponentModel;

namespace SmartAIAgent.Tools
{
    public class CalculatorTools
    {
        [Description("Adds two numbers.")]
        public static double Add(double a, double b)
        {
            Console.WriteLine($"ADD TOOL EXECUTED: {a} + {b}");

            return a + b;
        }

        [Description("Multiplies two numbers.")]
        public static double Multiply(double a, double b)
        {
            Console.WriteLine($"MULTIPLY TOOL EXECUTED: {a} * {b}");

            return a * b;
        }

        [Description("Subtracts the second number from the first number.")]
        public static double Subtract(double a, double b)
        {
            Console.WriteLine($"SUBTRACT TOOL EXECUTED: {a} - {b}");

            return a - b;
        }

        [Description("Divides the first number by the second number. The second number must not be zero.")]
        public static double Divide(double a, double b)
        {
            Console.WriteLine($"DIVIDE TOOL EXECUTED: {a} / {b}");

            if (b == 0)
            {
                throw new ArgumentException(
                    "Division by zero is not allowed.");
            }

            return a / b;
        }
    }
}
