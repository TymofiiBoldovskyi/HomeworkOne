using System.Threading.Channels;

namespace HomeworkOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.Write("Введіть число від 1 до 100: ");
            int n = int.Parse(Console.ReadLine());

            if (n < 1 || n > 100)
                Console.WriteLine("Помилка: число не в діапазоні від 1 до 100!");
            else if (n % 3 == 0 && n % 5 == 0)
                Console.WriteLine("Fizz Buzz");
            else if (n % 3 == 0)
                Console.WriteLine("Fizz");
            else if (n % 5 == 0)
                Console.WriteLine("Buzz");
            else
                Console.WriteLine(n);

            //2
            int a = 100;
            int b = 100;

            Console.Write("Введите первое число: ");
            string textA = Console.ReadLine();
            a = int.Parse(textA);

            Console.Write("Введите второе число: ");
            string textB = Console.ReadLine();
            b = int.Parse(textB);
            int c = a + b;

            Console.WriteLine(c = a % b);
        }

    }
}
