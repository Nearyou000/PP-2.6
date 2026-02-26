using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PP_2._6
{
    public partial class Form1 : Form
    {
        TextBox[] inputTextBoxes = new TextBox[10];
        ListBox resultsListBox;

        public Form1()
        {
            InitializeComponent();
            CreateControls();
        }

        private void CreateControls()
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Введите 10 целых чисел:";
            titleLabel.Location = new Point(20, 20);
            titleLabel.Size = new Size(150, 20);
            this.Controls.Add(titleLabel);

            for (int i = 0; i < 10; i++)
            {
                Label label = new Label();
                label.Text = $"Число {i + 1}:";
                label.Location = new Point(20, 50 + i * 30);
                label.Size = new Size(50, 20);
                this.Controls.Add(label);

                inputTextBoxes[i] = new TextBox();
                inputTextBoxes[i].Location = new Point(80, 50 + i * 30);
                inputTextBoxes[i].Size = new Size(100, 20);
                this.Controls.Add(inputTextBoxes[i]);
            }

            Button countButton = new Button();
            countButton.Text = "Подсчитать";
            countButton.Location = new Point(20, 350);
            countButton.Size = new Size(100, 30);
            countButton.Click += CountButton_Click;
            this.Controls.Add(countButton);

            resultsListBox = new ListBox();
            resultsListBox.Location = new Point(150, 350);
            resultsListBox.Size = new Size(200, 80);
            this.Controls.Add(resultsListBox);
        }

        private void CountButton_Click(object sender, EventArgs e)
        {
            try
            {
                int[] numbers = new int[10];
                for (int i = 0; i < 10; i++)
                {
                    numbers[i] = int.Parse(inputTextBoxes[i].Text);
                }

                resultsListBox.Items.Clear();
                bool[] counted = new bool[10];

                for (int i = 0; i < 10; i++)
                {
                    if (counted[i])
                        continue;

                    int count = 1;
                    for (int j = i + 1; j < 10; j++)
                    {
                        if (numbers[i] == numbers[j])
                        {
                            count++;
                            counted[j] = true;
                        }
                    }

                    resultsListBox.Items.Add($"Число {numbers[i]} встречается {count} раз(а)");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка! Введите целые числа во все поля.", "Ошибка");
            }
        }
    }
}
