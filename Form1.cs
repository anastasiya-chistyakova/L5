using System;
using L5;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace L5
{
    public partial class Form1 : Form
    {
        int[] arr = new int[5];

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                arr[0] = int.Parse(textBox1.Text);
                arr[1] = int.Parse(textBox2.Text);
                arr[2] = int.Parse(textBox3.Text);
                arr[3] = int.Parse(textBox4.Text);
                arr[4] = int.Parse(textBox5.Text);

                lblBefore.Text = "Исходный массив: " + string.Join(", ", arr);
                lblAfter.Text = "";
            }
            catch
            {
                MessageBox.Show("Введите правильные числа во все поля.");
            }
        }

        private void btnShift_Click(object sender, EventArgs e)
        {
            if (arr == null || arr.Length == 0)
            {
                MessageBox.Show("Сначала загрузите массив.");
                return;
            }

            int last = arr[arr.Length - 1];
            for (int i = arr.Length - 1; i > 0; i--)
            {
                arr[i] = arr[i - 1];
            }
            arr[0] = last;

            lblAfter.Text = "После сдвига: " + string.Join(", ", arr);
        }
    }
}
