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
using static Numberfour_kapcha.Authorization;

namespace Numberfour_kapcha
{
    /// <summary>
    /// Логика взаимодействия для Admin_Window.xaml
    /// </summary>
    public partial class Admin_Window : Window
    {
        public Admin_Window()
        {
            InitializeComponent();
            LoadUsers(); // Загружаем список при открытии
        }

        // Метод для обновления списка на экране
        private void LoadUsers()
        {
            // Очищаем список и заново заполняем из нашей "БД"
            lstUsers.Items.Clear();
            foreach (var u in Database.Users)
            {
                string status = u.IsBlocked ? "[ЗАБЛОКИРОВАН]" : "";
                lstUsers.Items.Add($"{u.Login} | {u.Role} {status}");
            }
        }

        // Добавление нового пользователя
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string newLogin = txtNewLogin.Text.Trim();
            string newPass = txtNewPass.Text.Trim();

            // Проверка на пустоту
            if (string.IsNullOrWhiteSpace(newLogin) || string.IsNullOrWhiteSpace(newPass))
            {
                MessageBox.Show("Заполните логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка: есть ли уже такой логин?
            bool exists = false;
            foreach (var u in Database.Users)
            {
                if (u.Login == newLogin) { exists = true; break; }
            }

            if (exists)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Добавляем
            Database.Users.Add(new AppUser { Login = newLogin, Password = newPass, Role = "user", IsBlocked = false });
            MessageBox.Show("Пользователь добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadUsers(); // Обновляем список
        }

        // Снятие блокировки
        private void btnUnblock_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, выбран ли кто-то в списке
            if (lstUsers.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите пользователя из списка!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Снимаем блокировку с выбранного (упрощенно по индексу)
            Database.Users[lstUsers.SelectedIndex].IsBlocked = false;
            MessageBox.Show("Блокировка снята!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadUsers();
        }
    }
}