using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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
using System.Linq;


namespace Numberfour_kapcha
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Window
    {
        int failCount = 0; // Счетчик неверных попыток (на уровне класса)
        public Authorization()
        {
            InitializeComponent();
        }

        public static class Database
        {
            // Это наша "база данных"
            public static List<AppUser> Users = new List<AppUser>()
    {
        new AppUser { Login = "admin", Password = "1234", Role = "admin", IsBlocked = false },
        new AppUser { Login = "missks", Password = "1379", Role = "user", IsBlocked = false }
    };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string user = login.Text.Trim();  // Берём текст из поля логина, .Trim() убирает пробелы по краям

            string pass = password.Text.Trim(); // Берём пароль

            // Ищем пользователя в нашей базе
            var currentUser = Database.Users.FirstOrDefault(u => u.Login == login.Text.Trim());

            // Если пользователь найден и он заблокирован — не пускаем
            if (currentUser != null && currentUser.IsBlocked)
            {
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Error);
                return; // Выходим из метода
            }

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))// если логин введенный пользователем пустой : IsNullorEmpty ( является нулевым или не существующим) 
                                                                                   // и если пароль пароль содержит пустые значение или является нулевым : IsNullorWhiteSpace то
            {
                MessageBox.Show("Заполните логин и пароль"); // коробка_сообщений.демонстрирует следущий текст: Заполните логин и пароль

                return; // прерываем выполнение дальнейших действий, начинаем проверку сначала 
            }

            if (user == "admin" && pass == "1234") // Проверка: логин admin, пароль 1234 (для админа)

            {
                OpenCaptcha(currentUser);
                // Логин верный — открываем капчу (передаём роль — это логин)
                return;
                // Дальше не идём
            }
            if (user == "missks" && pass == "1379") // теперь тест пользователь проверяем его логин и пароль
            {
                OpenCaptcha(currentUser); //  если верный открываем и пока дальше не идем 

                return; // возвращаться в буквальном смысле потому пока сидим не рыпаемся
            }

            failCount++; // Увеличиваем счетчик
            if (failCount >= 3 && currentUser != null)
            {
                currentUser.IsBlocked = true; // Блокируем в базе
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return; // Прерываем вход // будет выводится только в том случае, если ни 1 из вариантов логина или пароля не является подходящим
        }
        private void OpenCaptcha(AppUser currentUser)
        {
            Capcha_Window capcha = new Capcha_Window(); // инициализируем окно капчи и даем ей имя как переменной = capcha
            bool? result = capcha.ShowDialog(); // открываем капчу модально, то есть блокируем окно Authorization ( ничего там поменять нельзя будет пока не уберешь окно капчи)

            if (result == true) // если булевое значение выдает правду то есть наша переменная результат принимат значение факт, тогда начинается цикл
            {
                if (currentUser.Role == "admin") // если роль пользователя, является админом то
                {
                    Admin_Window adminka = new Admin_Window(); // инциализируем новую переменную админка которая открывает окно админа
                    adminka.Show(); // демострация того окна
                }
                else // либо пользователь 
                {
                    Window_Users win_users = new Window_Users(); // инициализация переменной для открытия окна пользователя 
                    win_users.Show(); // демонстрация
                }
                MessageBox.Show("Вы успешно авторизовались", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                failCount = 0; // Сбрасываем счетчик при успехе
                this.Close(); // закрывается окно авторизации
            }
            else // Если капча НЕ пройдена
            {
                failCount++; // Увеличиваем счетчик за проваленную капчу
                MessageBox.Show("Капча не пройдена! Попытка " + failCount + " из 3", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                // Проверка на блокировку после 3-х провалов капчи
                if (failCount >= 3 && currentUser != null)
                {
                    currentUser.IsBlocked = true;
                    MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}