using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateLinear_Click(object sender, EventArgs e)
        {

            // Проверка и чтение ввода
            if (!double.TryParse(txtX_L.Text, out double x) ||
                !double.TryParse(txtY_L.Text, out double y) ||
                !double.TryParse(txtZ_L.Text, out double z))
            {
                MessageBox.Show("Ошибка: Введите числовые значения X, Y, Z.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка ограничения (Y > 0)
            if (y <= 0)
            {
                MessageBox.Show("Ошибка: Значение Y должно быть строго больше 0, так как оно находится под логарифмом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Формула: α = ln(y^(-sqrt(|x|))) * (x - y/2) + sin²(arctg(z))
                double innerPower = Math.Pow(y, -Math.Sqrt(Math.Abs(x)));
                double term1_2 = Math.Log(innerPower) * (x - (y / 2.0));
                double sinArg = Math.Sin(Math.Atan(z));
                double term3 = Math.Pow(sinArg, 2);

                double alpha = term1_2 + term3;

                txtResult_L.Text = alpha.ToString("F8");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при вычислении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalculateBranching_Click(object sender, EventArgs e)
        {
            txtResult_B.Text = "";

            // 1. Чтение и проверка ввода
            if (!double.TryParse(txtX_B.Text, out double x) ||
                !double.TryParse(txtY_B.Text, out double y))
            {
                MessageBox.Show("Ошибка: Введите числовые значения X и Y.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Определение выбранной функции f(x)
            Func<double, double> f_x = null;

            if (rbCos.Checked)
                f_x = val => Math.Cos(val);
            else if (rbSqr.Checked)
                f_x = val => Math.Pow(val, 2); // x^2
            else if (rbExp.Checked)
                f_x = val => Math.Exp(val); // e^x
            else
            {
                MessageBox.Show("Ошибка: Выберите функцию f(x).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Вычисление произведения P = XY и k
            double P = x * y;
            string resultText;

            try
            {
                double f_val = f_x(x);

                // Условие 1: 1 <= xy < 4
                if (P >= 1 && P < 4)
                {
                    // k = (f(x) + y)^2
                    double k = Math.Pow(f_val + y, 2);
                    resultText = k.ToString("F6");
                }
                // Условие 2: 8 < xy < 10
                else if (P > 8 && P < 10)
                {
                    // Проверка, что y не близко к PI/2 + PI*n для tg(y)
                    if (Math.Abs(Math.Cos(y)) < 1e-10)
                    {
                        MessageBox.Show($"Ошибка: Значение Y={y} недопустимо для tg(y).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // k = f(x) * tg(y)
                    double k = f_val * Math.Tan(y);
                    resultText = k.ToString("F6");
                }
                // Условие 3: Иначе
                else
                {
                    // k = f(x) + y
                    double k = f_val + y;
                    resultText = k.ToString("F6");
                }

                // Вывод результата
                txtResult_B.Text = resultText;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}