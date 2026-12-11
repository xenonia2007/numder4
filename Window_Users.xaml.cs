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

namespace Numberfour_kapcha
{
    /// <summary>
    /// Логика взаимодействия для Window_Users.xaml
    /// </summary>
    public partial class Window_Users : Window
    {
        public Window_Users()
        {
            InitializeComponent();
        }

        // Кнопка выхода (возврат к авторизации)
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Authorization auth = new Authorization(); // Создаем новое окно входа
            auth.Show();
            this.Close(); // Закрываем текущее
        }
    }
}
  
