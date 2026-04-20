namespace MaxNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number:");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter second number:");
            int num2 = int.Parse(Console.ReadLine());

            if (num1 > num2)
            {
                Console.WriteLine("Max number is " + num1);
            }
            else
            {
                Console.WriteLine("Max number is " + num2);
            }
        }
    }
}
