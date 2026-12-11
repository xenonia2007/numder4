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
    /// Логика взаимодействия для Capcha_Window.xaml
    /// </summary>
    public partial class Capcha_Window : Window
    {

        private int[] _order = new int[4];
        // Массив, в каком порядке сейчас лежат картинки (0..3 = номера правильных частей)

        private int[] _correct = { 0, 1, 2, 3 };
        // Правильный порядок (части 1,2,3,4 — соответствуют индексам 0,1,2,3)

        public Capcha_Window()
        {
            InitializeComponent();

            Shuffle();
            // Перемешиваем картинки при открытии

            RenderImages();
            // Показываем картинки в кнопках
        }
        private void Shuffle()
        // Метод перемешивания (алгоритм «тасование Фишера-Йетса», но проще — с Random)

        {
            _order = new int[] { 0, 1, 2, 3 };
            // Изначально правильный порядок

            Random rnd = new Random();
            // Генератор случайных чисел

            for (int i = _order.Length - 1; i > 0; i--)
            // Идём с конца массива к началу

            {
                int j = rnd.Next(i + 1);
                // Случайный индекс от 0 до i

                int tmp = _order[i];
                _order[i] = _order[j];
                _order[j] = tmp;
                // Меняем местами элементы i и j
            }

            bool ok = true;
            // Флаг «порядок случайно получился правильным»

            for (int i = 0; i < 4; i++)
                if (_order[i] != _correct[i]) ok = false;
            // Сверяем с правильным

            if (ok) Shuffle();
            // Если случайно выпал правильный — перемешиваем ещё раз (чтобы капча не была «уже собрана»)
        }

        private void RenderImages()
        // Метод отрисовки картинок в кнопках по текущему порядку

        {
            pic1.Source = LoadPart(_order[0]);
            pic2.Source = LoadPart(_order[1]);
            pic3.Source = LoadPart(_order[2]);
            pic4.Source = LoadPart(_order[3]);
            // В каждую картинку кладём нужную часть по массиву _order
        }

        private BitmapImage LoadPart(int index)
        // Загружает картинку по номеру части (0..3)

        {
            string path = $"pack://application:,,,/capcha/{index + 1}.png";
            // Путь к картинке; part1.png..part4.png в папке img

            return new BitmapImage(new Uri(path));
            // Создаём BitmapImage и возвращаем
        }

        private void Image_Click(object sender, RoutedEventArgs e)
        // Клик по картинке — сдвигаем её в конец

        {
            Button btn = sender as Button;
            // Приводим отправителя к Button

            int tag = int.Parse(btn.Tag.ToString());
            // Читаем Tag кнопки (0..3) — это позиция на экране

            int picked = _order[tag];
            // Какую часть сейчас показываем на этой позиции

            for (int i = tag; i < 3; i++)
                _order[i] = _order[i + 1];
            // Сдвигаем всё после неё влево

            _order[3] = picked;
            // Кликнутую ставим в конец

            RenderImages();
            // Перерисовываем кнопки с новым порядком
        }

        private void btnCheck_Click(object sender, RoutedEventArgs e)
        // Кнопка «Проверить»

        {
            bool ok = true;
            // Флаг «всё верно»

            for (int i = 0; i < 4; i++)
                if (_order[i] != _correct[i]) ok = false;
            // Сверяем текущий порядок с правильным

            if (ok)
            // Если порядок правильный

            {
                DialogResult = true;
                // Закрываем капчу с успехом
            }
            else
            // Если неправильно

            {
                MessageBox.Show("Пазл собран неверно. Попробуйте ещё раз");
                // Сообщение

                Shuffle();
                // Перемешиваем заново

                RenderImages();
                // Перерисовываем
            }
        }
    }
}

