using System;
using System.Linq;
using System.Text;

namespace NumberArrayDecoratorLib
{
    /// <summary>
    /// Конкретний декоратор 1: відображає дані масиву чисел у системній КОНСОЛІ.
    /// </summary>
    public class ConsoleDisplayDecorator : NumberArrayDecorator
    {
        public ConsoleDisplayDecorator(INumberArray component) : base(component)
        {
        }

        public override string Display()
        {
            string content = wrappedComponent.Display();
            string header = $"=== ВИВІД У КОНСОЛЬ ({DateTime.Now:HH:mm:ss}) ===";
            string footer = new string('=', header.Length);

            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine(header);
            Console.WriteLine(content);
            Console.WriteLine(footer);
            Console.WriteLine();

            return content + Environment.NewLine + "[ConsoleDisplayDecorator]: дані успішно виведено у консоль.";
        }
    }

    /// <summary>
    /// Конкретний декоратор 2: передає дані масиву чисел у ВІЗУАЛЬНИЙ ЗАСТОСУНОК (елементи форми).
    /// </summary>
    public class VisualDisplayDecorator : NumberArrayDecorator
    {
        private readonly Action<string, double[]> visualRenderCallback;

        public VisualDisplayDecorator(INumberArray component, Action<string, double[]> renderCallback)
            : base(component)
        {
            visualRenderCallback = renderCallback;
        }

        public override string Display()
        {
            string content = wrappedComponent.Display();
            double[] currentNumbers = GetNumbers();

            string finalVisualText =
                content + Environment.NewLine +
                "[VisualDisplayDecorator]: дані передано в елементи візуального інтерфейсу.";

            visualRenderCallback?.Invoke(finalVisualText, currentNumbers);
            return finalVisualText;
        }
    }

    /// <summary>
    /// Конкретний декоратор 3: додає сортування елементів масиву за зростанням без зміни оригіналу.
    /// </summary>
    public class SortedArrayDecorator : NumberArrayDecorator
    {
        public SortedArrayDecorator(INumberArray component) : base(component)
        {
        }

        public override double[] GetNumbers()
        {
            double[] sorted = wrappedComponent.GetNumbers();
            Array.Sort(sorted);
            return sorted;
        }

        public override string FormatContent()
        {
            double[] sorted = GetNumbers();
            string joined = string.Join(", ", sorted.Select(n => n.ToString("0.##")));
            return wrappedComponent.FormatContent() + Environment.NewLine +
                   $"Відсортований вигляд: [ {joined} ]";
        }

        public override string Display()
        {
            return FormatContent();
        }
    }

    /// <summary>
    /// Конкретний декоратор 4: додає поіндексне подання елементів масиву та текстову діаграму величин.
    /// </summary>
    public class IndexedViewDecorator : NumberArrayDecorator
    {
        public IndexedViewDecorator(INumberArray component) : base(component)
        {
        }

        public override string FormatContent()
        {
            double[] nums = GetNumbers();
            var sb = new StringBuilder();
            sb.AppendLine(wrappedComponent.FormatContent());
            sb.AppendLine("--- Поіндексне відображення елементів ---");

            double maxAbs = nums.Length > 0 ? Math.Max(1.0, nums.Max(x => Math.Abs(x))) : 1.0;
            for (int i = 0; i < nums.Length; i++)
            {
                int barLen = (int)Math.Round(Math.Abs(nums[i]) / maxAbs * 15);
                char barChar = nums[i] >= 0 ? '#' : '-';
                string bar = new string(barChar, Math.Max(1, barLen));
                sb.AppendLine($"  [{i,2}] = {nums[i],8:0.##} | {bar}");
            }

            return sb.ToString().TrimEnd();
        }

        public override string Display()
        {
            return FormatContent();
        }
    }

    /// <summary>
    /// Конкретний декоратор 5: доповнює відображення масиву статистичними показниками (сума, середнє, мін, макс).
    /// </summary>
    public class StatisticsDecorator : NumberArrayDecorator
    {
        public StatisticsDecorator(INumberArray component) : base(component)
        {
        }

        public override string FormatContent()
        {
            double[] nums = GetNumbers();
            if (nums.Length == 0)
                return wrappedComponent.FormatContent() + Environment.NewLine + "Статистика: масив порожній.";

            double sum = nums.Sum();
            double avg = nums.Average();
            double min = nums.Min();
            double max = nums.Max();

            return wrappedComponent.FormatContent() + Environment.NewLine +
                   $"Статистика -> Кількість: {nums.Length} | Сума: {sum:0.##} | Середнє: {avg:0.##} | Мін: {min:0.##} | Макс: {max:0.##}";
        }

        public override string Display()
        {
            return FormatContent();
        }
    }
}
