using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StudentResultsApp
{
    public partial class Form1 : Form
    {
        private readonly (string Name, int Score)[] results =
        {
            ("Іваненко", 85),
            ("Петренко", 42),
            ("Сидоренко", 76),
            ("Коваленко", 91)
        };

        public Form1()
        {
            InitializeComponent();
            DisplayResults(results);
        }

        private void btnSuccessful_Click(object? sender, EventArgs e)
        {
            var successful = results.Where(r => r.Score >= 60).ToArray();
            DisplayResults(successful);
        }

        private void DisplayResults(IEnumerable<(string Name, int Score)> items)
        {
            lstResults.Items.Clear();

            var list = items.ToList();

            if (list.Count == 0)
            {
                lblAverage.Text = "Середній бал: —";
                MessageBox.Show(
                    "Немає студентів, які відповідають умові фільтрації.",
                    "Порожній результат",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            foreach (var item in list)
            {
                lstResults.Items.Add($"{item.Name} — {item.Score}");
            }

            double average = list.Average(r => r.Score);
            lblAverage.Text = $"Середній бал: {average:F2}";
        }
    }
}