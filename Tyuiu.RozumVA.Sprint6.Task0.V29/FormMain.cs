using System;
using System.Globalization;
using System.Windows.Forms;
using Tyuiu.RozumVA.Sprint6.Task0.V29.Lib;

namespace Tyuiu.RozumVA.Sprint6.Task0.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int x = 3;
                double res = ds.Calculate(x);
                textBoxResult.Text = res.ToString("0.###", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при расчёте: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}