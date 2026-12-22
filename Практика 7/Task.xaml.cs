using System;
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
using System.Windows.Shapes;

namespace Практика_7
{
    /// <summary>
    /// Логика взаимодействия для Task.xaml
    /// </summary>
    public partial class Task : Window
    {
        public Task()
        {
            InitializeComponent();
        }
        private void Check_Click(object sender, RoutedEventArgs e)
        {
            int number;
            if (!int.TryParse(NumberBox.Text, out number) || number < 10 || number > 99)
            {
                ResultText.Text = "Введите двузначное число";
                return;
            }

            int tens = number / 10;
            int ones = number % 10;

            if (tens == 2 || tens == 7 || ones == 2 || ones == 7)
            {
                ResultText.Text = "В записи числа есть цифра 2 или 7";
            }

            else
            {
                ResultText.Text = "В записи числа нет цифр 2 и 7";
            }
        }
    }
}
