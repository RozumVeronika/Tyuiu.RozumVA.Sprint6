using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.RozumVA.Sprint6.Task6.V19.Lib;

namespace Tyuiu.RozumVA.Sprint6.Task6.V19
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private string selectedFilePath = string.Empty;

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_TD_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedFilePath))
            {
                MessageBox.Show("Сначала выберите файл.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            textBoxResult.Text = ds.CollectTextFromFile(selectedFilePath);
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
        }

        private void openFileDialog_TD_Click(object sender, EventArgs e)
        {
            if (openFileDialog_TD.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog_TD.FileName;
                textBoxLoadFromFile.Text = File.ReadAllText(selectedFilePath);
                buttonDone_TD.Enabled = true;
            }
        }

        private void buttonHelp_TD_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
        }
    }
}