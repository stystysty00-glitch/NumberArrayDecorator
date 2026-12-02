using System;
using System.Globalization;
using System.Linq;

namespace NumberArrayDecoratorLib
{
    /// <summary>
    /// Конкретний компонент (ConcreteComponent): базовий клас «Масив чисел».
    /// </summary>
    public class NumberArray : INumberArray
    {
        private readonly double[] numbers;

        public NumberArray(double[] sourceNumbers)
        {
            numbers = sourceNumbers != null
                ? (double[])sourceNumbers.Clone()
                : Array.Empty<double>();
        }

        public static NumberArray CreateRandom(int length, int minValue = -50, int maxValue = 100)
        {
            var rnd = new Random();
            double[] generated = new double[Math.Max(1, length)];
            for (int i = 0; i < generated.Length; i++)
            {
                generated[i] = rnd.Next(minValue, maxValue + 1);
            }
            return new NumberArray(generated);
        }

        public static NumberArray ParseFromText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return new NumberArray(Array.Empty<double>());

            string[] tokens = input.Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            double[] parsed = tokens
                .Select(t => double.Parse(t.Replace(',', '.'), CultureInfo.InvariantCulture))
                .ToArray();

            return new NumberArray(parsed);
        }

        public double[] GetNumbers()
        {
            return (double[])numbers.Clone();
        }

        public string FormatContent()
        {
            if (numbers.Length == 0)
                return "Масив порожній: [ ]";

            string joined = string.Join(", ", numbers.Select(n => n.ToString("0.##")));
            return $"Масив чисел ({numbers.Length} елем.): [ {joined} ]";
        }

        public string Display()
        {
            return FormatContent();
        }
    }
}
