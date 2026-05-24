using System;
using System.Windows.Forms;
using System.Drawing;


namespace Lab5_Arrays
{
    public partial class Form1 : Form
    {
        private int[] M;
        private int N;
        private int minVal, maxVal;
        private TextBox txtN;
        private Button btnGenerate;
        private Button btnCalculate;
        private ListBox listBox1;
        private TextBox txtMin;
        private TextBox txtMax;
        private Label lblMin;
        private Label lblMax;
        private Label lblN;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Выполнил студент группы ИС24 Гаврилов А.В. ЛР 5 З1";

            this.StartPosition = FormStartPosition.CenterScreen;

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.Size = new Size(450, 500);
        }

        private void initializeComponent()
        {
            this.listBox1 = new ListBox();
            this.txtN = new TextBox();
            this.txtMin = new TextBox();
            this.txtMax = new TextBox();
            this.btnGenerate = new Button();
            this.btnCalculate = new Button();
            this.lblN = new Label();
            this.lblMin = new Label();
            this.lblMax = new Label();
            this.SuspendLayout();
            this.lblN.Text = "Размер массива N:";
            this.lblN.Location = new Point(20, 20);
            this.lblN.AutoSize = true;
            this.txtN.Location = new Point(20, 40);
            this.txtN.Width = 100;
            this.btnGenerate.Text = "Сгенерировать";
            this.btnGenerate.Location = new Point(130, 38);
            this.btnGenerate.Width = 120;
            this.btnGenerate.Click += BtnGenerate_Click;
            this.listBox1.Location = new Point(20, 80);
            this.listBox1.Size = new Size(400, 250);
            this.listBox1.Font = new Font("Microsoft Sans Serif", 9F);
            this.btnCalculate.Text = "Вычислить Мин/Макс";
            this.btnCalculate.Location = new Point(20, 350);
            this.btnCalculate.Width = 150;
            this.btnCalculate.Click += btnCalculate_Click;
            this.lblMin.Text = "Минимум:";
            this.lblMin.Location = new Point(180, 355);
            this.lblMin.AutoSize = true;
            this.txtMin.Location = new Point(180, 375);
            this.txtMin.Width = 100;
            this.txtMin.ReadOnly = true;
            this.lblMax.Text = "Максимум:";
            this.lblMax.Location = new Point(300, 355);
            this.lblMax.AutoSize = true;
            this.txtMax.Location = new Point(300, 375);
            this.txtMax.Width = 100;
            this.txtMax.ReadOnly = true;
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.txtN);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtMin);
            this.Controls.Add(this.txtMax);
            this.Controls.Add(this.lblN);
            this.Controls.Add(this.lblMin);
            this.Controls.Add(this.lblMax);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text, out N) || N <= 0)
            {
                MessageBox.Show("Введите корректный размер массива (целое положительное число)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBox1.Items.Clear();
            txtMin.Text = "";
            txtMax.Text = "";
            M = new int[N];
            Random r = new Random();
            for (int i = 0; i < N; i++)
            {
                M[i] = r.Next(-50, 50); 
                listBox1.Items.Add($"M[{i}] = {M[i]}");
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (M == null || M.Length == 0)
            {
                MessageBox.Show("Сначала сгенерируйте массив!");
                return;
            }

            minVal = M[0];
            maxVal = M[0];

            for (int i = 0; i < N; i++)
            {
                if (M[i] > maxVal)
                    maxVal = M[i];
                if (M[i] < minVal)
                    minVal = M[i];
            }
            txtMin.Text = minVal.ToString();
            txtMax.Text = maxVal.ToString();
        }
    }
}