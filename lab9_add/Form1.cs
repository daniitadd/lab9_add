using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // Ініціалізація форми та її елементів
        }

        // Метод обробки натискання кнопки
        private void button1_Click(object sender, EventArgs e)
        {
            // Створюємо головний сад на 7 квіток
            FlowerGarden MyGarden = new FlowerGarden(7, "Різнокольоровий сад");

            // Створюємо окремі квітки
            Flower f1 = new Flower("Троянда", "Червона", 50);
            Flower f2 = new Flower("Лілія", "Біла", 70);
            Flower f3 = new Flower("Тюльпан", "Жовтий", 30);
            Flower f4 = new Flower("Соняшник", "Жовтий", 150);
            Flower f5 = new Flower("Орхідея", "Фіолетова", 40);
            Flower f6 = new Flower("Гвоздика", "Рожева", 35);
            Flower f7 = new Flower("Нарцис", "Жовтий", 25);

            // Массив для додавання через індексатор
            Flower[] addedFlowers = { f1, f2, f3, f4, f5, f6, f7 };

            string sMessage = ""; // Для накопичення повідомлень про додавання квітів

            // Додаємо квітки через індексатор
            for (int i = 0; i < addedFlowers.Length; i++)
            {
                MyGarden[i] = addedFlowers[i]; // Використання індексатора для запису

                // Перевірка коду помилки
                if (MyGarden.ErrorCode > 0)
                    sMessage += $"\n{i + 1} Квітку не додано: {addedFlowers[i].Name}, код помилки - {MyGarden.ErrorCode}";
                else
                    sMessage += $"\n{i + 1} Квітку додано: {addedFlowers[i].Name}";
            }

            // Вивід результатів додавання у Label
            label1.Text = sMessage;

            // Вивід детальної інформації про всі додані квітки
            sMessage = "";
            for (int i = 0; i < MyGarden.Length; i++)
            {
                if (MyGarden[i] != null)
                    sMessage += "\n" + MyGarden[i].ToString(); // Використання ToString()
            }
            label2.Text = sMessage;
        }

        // =========================
        // Клас "Flower" - представляє окрему квітку
        // =========================
        public class Flower
        {
            public string Name { get; set; }   // Назва квітки
            public string Color { get; set; }  // Колір квітки
            public double Height { get; set; } // Висота квітки в см

            // Конструктор для створення квітки
            public Flower(string name, string color, double height)
            {
                Name = name;
                Color = color;
                Height = height;
            }

            // Метод ToString для виводу інформації
            public override string ToString()
            {
                return $"{Name}, {Color}, {Height} см";
            }
        }

        // =========================
        // Клас "FlowerGarden" - колекція квітів
        // =========================
        public class FlowerGarden
        {
            public string GardenName { get; set; }  // Назва саду
            private Flower[] flowers;               // Масив для зберігання квітів
            public int Length { get; private set; } // Кількість місць для квітів
            public int ErrorCode { get; private set; } // Код помилки індексатора

            // Конструктор саду
            public FlowerGarden(int size, string name)
            {
                flowers = new Flower[size]; // Створення масиву квітів
                Length = size;              // Запам'ятовуємо розмір саду
                GardenName = name;          // Назва саду
            }

            // =========================
            // Індексатор для доступу до квітів
            // =========================
            public Flower this[int index]
            {
                get
                {
                    if (index >= 0 && index < Length)
                    {
                        ErrorCode = 0;       // Код 0: успішний доступ
                        return flowers[index];
                    }
                    else
                    {
                        ErrorCode = 1;       // Код 1: неправильний індекс
                        return null;
                    }
                }
                set
                {
                    if (index >= 0 && index < Length)
                    {
                        flowers[index] = value; // Запис квітки у масив
                        ErrorCode = 0;           // Успішний запис
                    }
                    else
                    {
                        ErrorCode = 1;           // Помилка індексу
                    }
                }
            }
        }
    }
}
