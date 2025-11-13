using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MagicNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Give magic number (1/600000): ");
            int magicNumber = int.Parse(Console.ReadLine());

            if (magicNumber >= 1 && magicNumber <= 600000)
            {
                Console.WriteLine($"magic number {magicNumber}");
            }
            else
            {
                Console.WriteLine("GIve magic number again");
                magicNumber = int.Parse(Console.ReadLine());
            }


            for (int i = 100000; i <= 999999; i++)
            {
                int currentNumber = i;
                int product = 1;
                while (currentNumber > 0)
                {
                    int digit = currentNumber % 10;
                    product = product * digit;
                    currentNumber /= 10;
                }
                if (product == magicNumber)
                {
                    Console.Write(i + " ");
                }
            }
        }
    }
}
