using System;
using System.Text;
using System.Windows.Forms;

namespace NumberArrayDecoratorApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Консольний вивід — Патерн Декоратор (Масив чисел)";
            Console.WriteLine("Вікно консолі активне. Усі виклики ConsoleDisplayDecorator відображатимуться тут.");
            Console.WriteLine();

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
