using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace WindowsFormsApp1
{

    public partial class Form1 : Form
    {

        // Конструктор форми
        public Form1()
        {
            InitializeComponent(); // Виклик методу, який створює та розміщує контрол-и на формі
        }

        // Обробник натискання кнопки — тут вся логіка, аналогічна твоєму прикладу з книгами
        private void button1_Click(object sender, EventArgs e)
        {
            // По черзі створюємо екземпляри класів DogCollection1, DogCollection2, DogCollection3,
            // частково заповнюємо їх і виводимо у текст мітки (аналогічно до оригіналу).
            string ss = "\n Вивід для класу DogCollection1 \n\n";  // Змінна для накопичення тексту виводу

            // Створюємо першу колекцію на 100 елементів
            DogCollection1 dcs1 = new DogCollection1(100);

            // Ручне заповнення масиву собаками. Створюються об'єкти Dog і кладуться в масив.
            dcs1.DogsArray[0] = new Dog(1, "Німецька вівчарка", "Німеччина", 12, "службова", 30.0);
            dcs1.DogsArray[1] = new Dog(2, "Лабрадор ретрівер", "Великобританія", 13, "сімейна", 32.0);
            dcs1.DogsArray[2] = new Dog(3, "Сибірський хаскі", "Росія (Сибір)", 14, "мисливська", 25.0);

            // Перебираємо масив DogCollection1 через foreach і додаємо до рядка лише непорожні елементи
            foreach (Dog d in dcs1.DogsArray)
            {
                // Перевірка на null, адже масив розрахований на 100 елементів, а заповнили лише 3
                if (d != null) ss = ss + d.ToString() + "\n";
            }

            // Додаємо розділ для другої колекції
            ss += "\n Вивід для класу DogCollection2 \n\n";
            DogCollection2 dcs2 = new DogCollection2(100);

            // Заповнюємо другу колекцію (за прикладом оригіналу — кілька об'єктів вручну)
            dcs2.DogsArray[0] = new Dog(1, "Бігль", "Великобританія", 15, "мисливська", 10.0);
            dcs2.DogsArray[1] = new Dog(2, "Бульдог", "Англія", 10, "декоративна", 23.0);
            dcs2.DogsArray[2] = new Dog(3, "Далматинець", "Хорватія", 12, "мисливська/компаньйон", 27.0);

            // Перебір масиву DogCollection2 і дописування кожного непорожнього елемента до ss
            foreach (Dog d in dcs2.DogsArray)
            {
                if (d != null) ss += d.ToString() + "\n";
            }

            // Третій розділ — DogCollection3 з методом Add() та реалізацією IEnumerable/IEnumerator
            ss += "\n Вивід для класу DogCollection3 \n\n";
            DogCollection3 dcs3 = new DogCollection3(100); // Створюємо екземпляр третьої колекції
            int KodError = 0; // Змінна-прапорець для відстеження помилок переповнення

            // Додаємо собак через Add (аналогічно твоєму оригіналу для книг)
            dcs3.Add(1, "Мопс", "Китай", 12, "декоративна", 7.0, ref KodError);
            if (KodError > 0) MessageBox.Show(" Не вдалось додати собаку, оскільки масив переповнено");

            dcs3.Add(2, "Доберман", "Німеччина", 11, "службова/охоронна", 40.0, ref KodError);
            if (KodError > 0) MessageBox.Show(" Не вдалось додати собаку, оскільки масив переповнено");

            dcs3.Add(3, "Шетландська вівчарка", "Шотландія", 13, "мисливська/пасовищна", 8.0, ref KodError);
            if (KodError > 0) MessageBox.Show(" Не вдалось додати собаку, оскільки масив переповнено");

            dcs3.Add(4, "Бішон фрізе", "Франція/Бельгія", 14, "декоративна", 5.0, ref KodError);
            if (KodError > 0) MessageBox.Show(" Не вдалось додати собаку, оскільки масив переповнено");

            dcs3.Add(5, "Американський кокер-спанієль", "США", 13, "мисливська/сімейна", 13.0, ref KodError);
            if (KodError > 0) MessageBox.Show(" Не вдалось додати собаку, оскільки масив переповнено");

            // Перебір колекції DogCollection3 за допомогою foreach
            // Тут працює метод GetEnumerator (yield return) як у твоєму прикладі
            foreach (Dog d in dcs3)
            {
                if (d != null) ss += d.ToString() + "\n";
            }

            // Демонстрація ручного ітератора (IEnumerator)
            // При ініціалізації position = -1, тому перший MoveNext() стане на елемент з індексом 0
            dcs3.MoveNext(); // Перший MoveNext — курсор на 0-й елемент
            ss += "\n Вивід поточного елементу \n \n";
            ss += dcs3.Current.ToString() + "\n"; // Current повертає об'єкт, на якому зараз стоїть вказівник

            ss += " \n Ще раз MoveNext \n \n";
            dcs3.MoveNext(); // Другий MoveNext — курсор на 1-й елемент
            // Тепер ми стали на 1-й елемент
            ss += dcs3.Current.ToString();

            // Виводимо весь накопичений текст у Label на формі
            label1.Text = ss;
        }

        // Метод, який створює і розміщує контрол-и на формі (ініціалізація дизайнерських компонентів)
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(30, 20);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(180, 40);
            this.button1.TabIndex = 0;
            this.button1.Text = "Пуск";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.Location = new System.Drawing.Point(30, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(700, 420);
            this.label1.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ClientSize = new System.Drawing.Size(780, 520);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Bundz";
            this.ResumeLayout(false);

        }
    }

    // Клас Dog — заміна MyBook (дані про породу собаки)
    public class Dog
    {
        // Унікальний ідентифікатор (аналог bookNomer)
        public int DogId { get; set; }          // Ідентифікатор породи/запису

        // Назва породи
        public string Breed { get; set; }       // Назва породи (наприклад, "Лабрадор")

        // Країна походження
        public string Country { get; set; }     // Країна походження породи

        // Середня тривалість життя
        public int LifeSpan { get; set; }       // Середня тривалість життя (у роках)

        // Тип собаки (службова, декоративна, мисливська тощо)
        public string Type { get; set; }        // Тип породи

        // Середня вага (кг)
        public double Weight { get; set; }      // Середня вага породи в кілограмах

        // Конструктор класу Dog — встановлює поля при створенні нового об'єкта
        public Dog(int DogId, string Breed, string Country, int LifeSpan, string Type, double Weight)
        {
            this.DogId = DogId;       // Присвоюємо ідентифікатор
            this.Breed = Breed;       // Присвоюємо назву породи
            this.Country = Country;   // Присвоюємо країну походження
            this.LifeSpan = LifeSpan; // Присвоюємо середній вік
            this.Type = Type;         // Присвоюємо тип
            this.Weight = Weight;     // Присвоюємо середню вагу
        }

        // Перевизначення ToString() для красивого виводу інформації про породу
        public override string ToString()
        {
            // Формуємо текстовий опис породи
            return "ID: " + DogId.ToString() + " Порода: " + Breed + " Країна: " + Country + " Життя(роки): " +
                LifeSpan.ToString() + " Тип: " + Type + " Вага(кг): " + Weight.ToString("0.0");
        }
    }

    // Перший варіант колекції — нащадок ArrayList (аналог MyBooks1)
    public class DogCollection1 : ArrayList, IEnumerable
    {
        // Масив об'єктів Dog, властивість з геттером/сеттером
        public Dog[] DogsArray { get; set; }

        // Конструктор, який створює масив заданого розміру
        public DogCollection1(int count)
        {
            DogsArray = new Dog[count]; // Виділяємо пам'ять під масив собак
        }
    }

    // Другий варіант колекції — не нащадок ArrayList, реалізує IEnumerable прямо
    public class DogCollection2 : IEnumerable
    {
        // Масив об'єктів Dog
        public Dog[] DogsArray { get; set; }

        // Конструктор — створюємо масив заданої довжини
        public DogCollection2(int count)
        {
            DogsArray = new Dog[count];
        }

        // Реалізація GetEnumerator для IEnumerable
        // Використовуємо вбудований enumerator масиву
        public IEnumerator GetEnumerator()
        {
            return DogsArray.GetEnumerator();
        }
    }

    // Третій варіант колекції — самостійна реалізація IEnumerable та IEnumerator
    public class DogCollection3 : IEnumerable, IEnumerator
    {
        // Масив для зберігання елементів (тип - DogCollection3, як в оригіналі MyBooks3 зберігає MyBooks3)
        // Але з практичної точки зору це дивно; залишаю так само логіку, тільки елементи повертаємо як Dog.
        private DogCollection3[] myDogsArray; // Масив елементів (в оригіналі - MyBooks3[])
        private int maxCount = 0;             // Розмір масиву
        private int currentCount = 0;         // Скільки елементів додано
        private int position = -1;            // Позиція ітератора (-1 означає "ще не почали")

        // Властивості, що дублюють дані про "елемент" (в оригіналі у MyBooks3 було теж саме)
        public int DogId { get; set; }        // Ідентифікатор (для елементу)
        public string Breed { get; set; }     // Назва породи (для елементу)
        public string Country { get; set; }   // Країна походження (для елементу)
        public int LifeSpan { get; set; }     // Середній вік (для елементу)
        public string Type { get; set; }      // Тип (для елементу)
        public double Weight { get; set; }    // Вага (для елементу)

        // Конструктор для створення "елемента" (однієї записи) з 6 параметрами
        public DogCollection3(int maxCount, int DogId, string Breed, string Country, int LifeSpan, string Type)
        {
            if (maxCount <= 0) return;                   // Якщо розмір некоректний — виходимо
            myDogsArray = new DogCollection3[maxCount]; // Виділяємо масив для елементів
            this.maxCount = maxCount;                   // Записуємо розмір
            this.DogId = DogId;                         // Записуємо поля елемента
            this.Breed = Breed;
            this.Country = Country;
            this.LifeSpan = LifeSpan;
            this.Type = Type;
            this.Weight = 0.0;                          // За замовчуванням вага 0.0 (можна змінити)
        }

        // Конструктор для створення порожньої колекції заданого розміру
        public DogCollection3(int maxCount)
        {
            this.maxCount = maxCount;                               // Запис розміру
            this.myDogsArray = new DogCollection3[maxCount];  // Виділення пам'яті під масив
            this.DogId = 0;                                       // Ініціалізація полів елемента
            this.Breed = "";
            this.Country = "";
            this.LifeSpan = 0;
            this.Type = "";
            this.Weight = 0.0;
        }

        // Індексатор — дозволяє звертатися до елементів як до масиву: dcs3[i]
        public DogCollection3 this[int index]
        {
            get
            {
                // Якщо індекс в межах — повертаємо відповідний елемент, інакше null
                if (index <= maxCount && index >= 0) return myDogsArray[index];
                else return null;
            }
            set
            {
                // Запис елемента за індексом, якщо індекс у межах
                if (index < maxCount) myDogsArray[index] = value;
            }
        }

        // Реалізація IEnumerable: повертає елементи по одному (yield)
        public IEnumerator GetEnumerator()
        {
            // Перебираємо внутрішній масив myDogsArray і повертаємо кожен елемент
            foreach (DogCollection3 item in myDogsArray)
            {
                // Якщо item може бути null — yield return всеодно поверне null у foreach зовні
                yield return ConvertToDog(item); // Повертаємо реальний Dog-об'єкт (див. допоміжний метод)
            }
        }

        // Допоміжний метод: перетворює елемент типу DogCollection3 в Dog (щоб зовні foreach бачив Dog)
        private Dog ConvertToDog(DogCollection3 element)
        {
            // Якщо елемент null — повертаємо null
            if (element == null) return null;

            // Інакше створюємо екземпляр Dog на основі полів element
            return new Dog(element.DogId, element.Breed, element.Country, element.LifeSpan, element.Type, element.Weight);
        }

        // Властивість Current для IEnumerator — повертає поточний елемент у вигляді Dog
        public object Current
        {
            get
            {
                // Якщо позиція в межах — конвертуємо myDogsArray[position] у Dog і повертаємо
                if (position >= 0 && position < maxCount) return ConvertToDog(myDogsArray[position]);
                else return null;
            }
        }

        // MoveNext() — зсуває курсор вперед і повертає true, якщо ще є елемент
        public bool MoveNext()
        {
            position++;                                   // Зсуваємо позицію на наступну
            return (position < maxCount);        // Повертаємо true, якщо не вийшли за межі
        }

        // Reset() — повертає курсор у початкову позицію (-1)
        public void Reset()
        {
            position = -1;
        }

        // Перевизначення ToString() — формує текстовий опис "елемента"
        public override string ToString()
        {
            // Формуємо опис аналогічно до Dog.ToString()
            return "ID: " + DogId.ToString() + " Порода: " + Breed + " Країна: " + Country + " Життя(роки): " +
                LifeSpan.ToString() + " Тип: " + Type + " Вага(кг): " + Weight.ToString("0.0");
        }

        // Метод Add — додає собаку в колекцію у безпечний спосіб, з ref-параметром KodError
        public void Add(int DogId, string Breed, string Country, int LifeSpan, string Type, double Weight, ref int KodError)
        {
            // Перевірка: чи є місце в масиві
            if (currentCount < maxCount)
            {
                // Створюємо новий елемент (місце в масиві) як DogCollection3 з одиничним внутрішнім масивом

                this.myDogsArray[currentCount] = new DogCollection3(1);

                // Заповнюємо поля у створеному елементі
                this.myDogsArray[currentCount].DogId = DogId;
                this.myDogsArray[currentCount].Breed = Breed;
                this.myDogsArray[currentCount].Country = Country;
                this.myDogsArray[currentCount].LifeSpan = LifeSpan;
                this.myDogsArray[currentCount].Type = Type;
                this.myDogsArray[currentCount].Weight = Weight;

                // Збільшуємо лічильник доданих елементів
                currentCount++;

                // Позначаємо, що помилки немає
                KodError = 0;
            }
            else
            {
                // Якщо місця немає — повертаємо код помилки 1
                KodError = 1;
            }
        }
    }
}