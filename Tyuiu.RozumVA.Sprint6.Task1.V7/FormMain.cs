using System;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Tyuiu.RozumVA.Sprint6.Task1.V7.Lib;

namespace Tyuiu.RozumVA.Sprint6.Task1.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int startValue = -5;
                int stopValue = 5;

                double[] valueArray = ds.GetMassFunction(startValue, stopValue);

                CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("+-------+----------+");
                sb.AppendLine("|   X   |   f(x)   |");
                sb.AppendLine("+-------+----------+");

                for (int i = 0; i < valueArray.Length; i++)
                {
                    int x = startValue + i;
                    string val = valueArray[i].ToString("F2", ru);
                    sb.AppendLine($"| {x,5} | {val,8} |");
                }

                sb.AppendLine("+-------+----------+");
                textBoxResult.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}