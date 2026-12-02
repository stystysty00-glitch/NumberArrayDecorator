using System;
using System.Linq;
using System.Windows.Forms;
using NumberArrayDecoratorLib;

namespace NumberArrayDecoratorApp
{
    public partial class Form1 : Form
    {
        private NumberArray baseNumberArray;

        public Form1()
        {
            InitializeComponent();

            txtManualInput.Text = "18, -7, 42, 5, 31, -14, 25";
            baseNumberArray = NumberArray.ParseFromText(txtManualInput.Text);

            ExecuteDecoratedDisplay();
        }

        private void RenderVisualData(string formattedText, double[] numbers)
        {
            txtVisualResult.Text = formattedText;

            lstVisualItems.Items.Clear();
            for (int i = 0; i < numbers.Length; i++)
            {
                lstVisualItems.Items.Add($"Елемент [{i}] = {numbers[i]:0.##}");
            }
        }

        private void ExecuteDecoratedDisplay()
        {
            if (baseNumberArray == null)
                return;

            INumberArray component = baseNumberArray;
            string chainFormula = "NumberArray";

            if (chkSorted.Checked)
            {
                component = new SortedArrayDecorator(component);
                chainFormula = $"SortedArrayDecorator({chainFormula})";
            }

            if (chkIndexed.Checked)
            {
                component = new IndexedViewDecorator(component);
                chainFormula = $"IndexedViewDecorator({chainFormula})";
            }

            if (chkStatistics.Checked)
            {
                component = new StatisticsDecorator(component);
                chainFormula = $"StatisticsDecorator({chainFormula})";
            }

            if (chkConsoleDisplay.Checked)
            {
                component = new ConsoleDisplayDecorator(component);
                chainFormula = $"ConsoleDisplayDecorator({chainFormula})";
            }

            if (chkVisualDisplay.Checked)
            {
                component = new VisualDisplayDecorator(component, RenderVisualData);
                chainFormula = $"VisualDisplayDecorator({chainFormula})";
            }
            else
            {
                lstVisualItems.Items.Clear();
                txtVisualResult.Text = "Декоратор VisualDisplayDecorator вимкнено (перевірте вивід у вікні консолі, якщо увімкнено ConsoleDisplayDecorator).";
            }

            txtChainFormula.Text = chainFormula;

            // Єдиний поліморфний виклик Display() запускає весь ланцюжок обгорток
            component.Display();
        }

        private void btnApplyManual_Click(object sender, EventArgs e)
        {
            try
            {
                baseNumberArray = NumberArray.ParseFromText(txtManualInput.Text);
                ExecuteDecoratedDisplay();
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Введіть коректні числа через кому або пробіл (наприклад: 10, -4, 25.5, 8).",
                    "Помилка вводу",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnGenerateRandom_Click(object sender, EventArgs e)
        {
            int count = (int)numRandomCount.Value;
            baseNumberArray = NumberArray.CreateRandom(count, -40, 99);
            txtManualInput.Text = string.Join(", ", baseNumberArray.GetNumbers().Select(x => x.ToString("0.##")));
            ExecuteDecoratedDisplay();
        }

        private void btnRunDisplay_Click(object sender, EventArgs e)
        {
            ExecuteDecoratedDisplay();
        }

        private void chkDecorator_CheckedChanged(object sender, EventArgs e)
        {
            if (baseNumberArray == null) return;
            ExecuteDecoratedDisplay();
        }
    }
}
