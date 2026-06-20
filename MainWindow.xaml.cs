using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab1App1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Принудительно подписываем кнопки на обработчик в коде
            foreach (var child in App1.Children)
            {
                if (child is Button button)
                {
                    button.Click -= Button_Click;
                    button.Click += Button_Click;
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // получаем знак операции из текста на нажатой кнопке
            Button button = (Button)sender;
            string op = button.Content.ToString();

            // преобразуем текст из полей ввода в числа с проверкой на корректность
            if (!double.TryParse(num1.Text, out double a))
            {
                result.Text = "Ошибка в А";
                return;
            }

            if (!double.TryParse(num2.Text, out double b))
            {
                result.Text = "Ошибка в B";
                return;
            }

            double res = 0;

            // вычисляем результат с проверкой деления на ноль
            switch (op)
            {
                case "+":
                    res = a + b;
                    break;
                case "-":
                    res = a - b;
                    break;
                case "*":
                    res = a * b;
                    break;
                case "/":
                    // Добавлена проверка на деление на ноль
                    if (b == 0)
                    {
                        result.Text = "На 0 делить нельзя!";
                        return;
                    }
                    res = a / b;
                    break;
            }

            // выводим итоговое значение
            result.Text = res.ToString();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
        }
    }
}
