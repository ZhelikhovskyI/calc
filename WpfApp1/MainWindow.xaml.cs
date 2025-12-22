using System;
using System.Windows;

namespace LogisticCalculatorWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public static double BasicLogistic(double x, double L, double k, double x0)
        {
            return L / (1 + Math.Exp(-k * (x - x0)));
        }

        public static double ShiftedLogistic(double x, double L, double k, double x0, double offset)
        {
            return offset + (L - offset) / (1 + Math.Exp(-k * (x - x0)));
        }

        public static double InverseLogistic(double y, double L, double k, double x0)
        {
            if (y <= 0 || y >= L) return double.NaN;
            return x0 - (1 / k) * Math.Log((L / y) - 1);
        }

        public static double LogisticDerivative(double x, double L, double k, double x0)
        {
            double exp = Math.Exp(-k * (x - x0));
            return (L * k * exp) / Math.Pow(1 + exp, 2);
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double L = double.Parse(TextBoxL.Text);
                double k = double.Parse(TextBoxK.Text);
                double x0 = double.Parse(TextBoxX0.Text);
                double x = double.Parse(TextBoxX.Text);

                int selectedIndex = FunctionComboBox.SelectedIndex;
                double result = 0;

                switch (selectedIndex)
                {
                    case 0: // Базовая
                        result = BasicLogistic(x, L, k, x0);
                        break;
                    case 1: // Со смещением
                        double offset = double.Parse(TextBoxOffset.Text);
                        result = ShiftedLogistic(x, L, k, x0, offset);
                        break;
                    case 2: // Обратная
                        result = InverseLogistic(x, L, k, x0);
                        break;
                    case 3: // Производная
                        result = LogisticDerivative(x, L, k, x0);
                        break;
                }

                ResultText.Text = $"f({x}) = {result:F4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка расчета",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            TextBoxL.Text = "1,0";
            TextBoxK.Text = "1,0";
            TextBoxX0.Text = "0,0";
            TextBoxX.Text = "0,0";
            TextBoxOffset.Text = "0,0";
            ResultText.Text = "";
        }
    }
}