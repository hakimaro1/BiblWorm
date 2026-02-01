using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BiblWorm.Bibl;

namespace BiblWorm
{
    public partial class Form1 : Form
    {
        public string Author // автор
        {

            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }
        public string Title // Название
        {
            get { return textBox2.Text; }
            set { textBox2.Text = value; }
        }

        public string PublishHouse // Издательство
        {
            get { return textBoxPublishHouse.Text; }
            set { textBoxPublishHouse.Text = value; }
        }

        public int Page // Количество страниц
        {
            get 
            { 
                if (numericUpDown1 != null)
                    return (int)numericUpDown1.Value;
                return 0;
            }
            set 
            { 
                if (numericUpDown1 != null)
                {
                    if (value < (int)numericUpDown1.Minimum)
                        numericUpDown1.Value = numericUpDown1.Minimum;
                    else if (value > (int)numericUpDown1.Maximum)
                        numericUpDown1.Value = numericUpDown1.Maximum;
                    else
                        numericUpDown1.Value = value;
                }
            }
        }
        public int Year // Год издания
        {
            get 
            { 
                if (numericUpDown2 != null)
                    return (int)numericUpDown2.Value;
                return DateTime.Now.Year;
            }
            set 
            { 
                if (numericUpDown2 != null)
                {
                    if (value < (int)numericUpDown2.Minimum)
                        numericUpDown2.Value = numericUpDown2.Minimum;
                    else if (value > (int)numericUpDown2.Maximum)
                        numericUpDown2.Value = numericUpDown2.Maximum;
                    else
                        numericUpDown2.Value = value;
                }
            }
        }
        public int InvNumber // Инвентарный номер
        {
            get 
            { 
                if (numericUpDown3 != null)
                    return (int)numericUpDown3.Value;
                return 0;
            }
            set 
            { 
                if (numericUpDown3 != null)
                {
                    if (value < (int)numericUpDown3.Minimum)
                        numericUpDown3.Value = numericUpDown3.Minimum;
                    else if (value > (int)numericUpDown3.Maximum)
                        numericUpDown3.Value = numericUpDown3.Maximum;
                    else
                        numericUpDown3.Value = value;
                }
            }
        }
        public bool Existence // Наличие
        {
            get { return checkBox1.Checked; }
            set { checkBox1.Checked = value; }
        }
        public bool SortInvNumber // Сортировка по инвентарному номеру
        {
            get { return checkBox2.Checked; }
            set { checkBox2.Checked = value; }
        }
        public bool ReturnTime // Возвращение в срок
        {
            get { return checkBox3.Checked; }
            set { checkBox3.Checked = value; }
        }
        public int PeriodUse // Период использования
        {
            get 
            { 
                if (numericUpDown4 != null)
                    return (int)numericUpDown4.Value;
                return 14;
            }
            set 
            { 
                if (numericUpDown4 != null)
                {
                    if (value < (int)numericUpDown4.Minimum)
                        numericUpDown4.Value = numericUpDown4.Minimum;
                    else if (value > (int)numericUpDown4.Maximum)
                        numericUpDown4.Value = numericUpDown4.Maximum;
                    else
                        numericUpDown4.Value = value;
                }
            }
        }

        // Свойства для журналов
        public string MagazineTitle // Название журнала
        {
            get { return textBoxMagTitle.Text; }
            set { textBoxMagTitle.Text = value; }
        }

        public int MagazineVolume // Том
        {
            get 
            { 
                if (numericUpDownMagVolume != null)
                    return (int)numericUpDownMagVolume.Value;
                return 1;
            }
            set 
            { 
                if (numericUpDownMagVolume != null)
                {
                    if (value < (int)numericUpDownMagVolume.Minimum)
                        numericUpDownMagVolume.Value = numericUpDownMagVolume.Minimum;
                    else
                        numericUpDownMagVolume.Value = value;
                }
            }
        }

        public int MagazineNumber // Номер
        {
            get 
            { 
                if (numericUpDownMagNumber != null)
                    return (int)numericUpDownMagNumber.Value;
                return 1;
            }
            set 
            { 
                if (numericUpDownMagNumber != null)
                {
                    if (value < (int)numericUpDownMagNumber.Minimum)
                        numericUpDownMagNumber.Value = numericUpDownMagNumber.Minimum;
                    else
                        numericUpDownMagNumber.Value = value;
                }
            }
        }

        public int MagazineYear // Год выпуска журнала
        {
            get 
            { 
                if (numericUpDownMagYear != null)
                    return (int)numericUpDownMagYear.Value;
                return DateTime.Now.Year;
            }
            set 
            { 
                if (numericUpDownMagYear != null)
                {
                    if (value < (int)numericUpDownMagYear.Minimum)
                        numericUpDownMagYear.Value = numericUpDownMagYear.Minimum;
                    else if (value > (int)numericUpDownMagYear.Maximum)
                        numericUpDownMagYear.Value = numericUpDownMagYear.Maximum;
                    else
                        numericUpDownMagYear.Value = value;
                }
            }
        }

        public int MagazineInvNumber // Инвентарный номер журнала
        {
            get 
            { 
                if (numericUpDownMagInvNumber != null)
                    return (int)numericUpDownMagInvNumber.Value;
                return 0;
            }
            set 
            { 
                if (numericUpDownMagInvNumber != null)
                {
                    if (value < (int)numericUpDownMagInvNumber.Minimum)
                        numericUpDownMagInvNumber.Value = numericUpDownMagInvNumber.Minimum;
                    else if (value > (int)numericUpDownMagInvNumber.Maximum)
                        numericUpDownMagInvNumber.Value = numericUpDownMagInvNumber.Maximum;
                    else
                        numericUpDownMagInvNumber.Value = value;
                }
            }
        }

        public bool MagazineTaken // Наличие журнала
        {
            get { return checkBoxMagTaken.Checked; }
            set { checkBoxMagTaken.Checked = value; }
        }

        public bool MagazineSubs // Подписка на журнал
        {
            get { return checkBoxMagSubs.Checked; }
            set { checkBoxMagSubs.Checked = value; }
        }


        List<Item> its = new List<Item>();
        List<Magazine> magazines = new List<Magazine>();



        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Используем свойство PublishHouse вместо жестко заданного значения
            Item b = new Item(
                Author,                 // автор
                Title,                  // название
                string.IsNullOrWhiteSpace(PublishHouse) ? "Неизвестное издательство" : PublishHouse, // издательство
                Page,                   // страницы
                Year,                   // год
                InvNumber,              // инвентарный номер
                Existence               // наличие
            );

            // Если возвращено в срок, вызываем метод ReturnSrok
            if (ReturnTime)
                b.ReturnSrok();

            its.Add(b);

            // Очистка полей после добавления
            ClearFormFields();

            MessageBox.Show("Книга добавлена!");
        }

        private void ClearFormFields()
        {
            Author = "";
            Title = "";
            PublishHouse = "";

            Page = 100;
            Year = DateTime.Now.Year;
            InvNumber = 0;
            PeriodUse = 14;

            Existence = true;
            ReturnTime = false;
            SortInvNumber = false;
        }
        private void buttonView_Click(object sender, EventArgs e)
        {
            // Создаем копии списков для работы
            List<Item> itemsToDisplay = new List<Item>(its);
            List<Magazine> magazinesToDisplay = new List<Magazine>(magazines);

            // 1. Проверяем, нужно ли сортировать
            if (SortInvNumber)
            {
                try
                {
                    // Сортируем книги по инвентарному номеру
                    if (itemsToDisplay.Count > 0)
                    {
                        itemsToDisplay.Sort((x, y) => 
                        {
                            if (x == null && y == null) return 0;
                            if (x == null) return -1;
                            if (y == null) return 1;
                            return x.GetInvNumber().CompareTo(y.GetInvNumber());
                        });
                    }

                    // Сортируем журналы по инвентарному номеру
                    if (magazinesToDisplay.Count > 0)
                    {
                        magazinesToDisplay.Sort((x, y) => 
                        {
                            if (x == null && y == null) return 0;
                            if (x == null) return -1;
                            if (y == null) return 1;
                            return x.GetInvNumber().CompareTo(y.GetInvNumber());
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сортировке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // 2. Создаем строку для вывода
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("=== СПИСОК БИБЛИОТЕЧНЫХ ЕДИНИЦ ===");
            
            if (SortInvNumber && (itemsToDisplay.Count > 0 || magazinesToDisplay.Count > 0))
                sb.AppendLine("(Отсортировано по инвентарному номеру)");
            sb.AppendLine();

            // 3. Выводим книги
            if (itemsToDisplay.Count > 0)
            {
                sb.AppendLine("--- КНИГИ ---");
                foreach (Item item in itemsToDisplay)
                {
                    sb.AppendLine(item.ToString()); // Вызываем переопределенный ToString()
                    sb.AppendLine("------------------------------");
                }
                sb.AppendLine();
            }

            // 4. Выводим журналы
            if (magazinesToDisplay.Count > 0)
            {
                sb.AppendLine("--- ЖУРНАЛЫ ---");
                foreach (Magazine mag in magazinesToDisplay)
                {
                    sb.AppendLine(mag.ToString()); // Вызываем переопределенный ToString()
                    sb.AppendLine("------------------------------");
                }
                sb.AppendLine();
            }

            // 5. Выводим результат в RichTextBox
            richTextBox1.Text = sb.ToString();

            // Если оба списка пусты, выведем сообщение
            if (itemsToDisplay.Count == 0 && magazinesToDisplay.Count == 0)
            {
                richTextBox1.Text = "Список пуст. Добавьте книги или журналы.";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ClearFormFields(); // Инициализация полей при загрузке формы
            ClearMagazineFields(); // Инициализация полей журналов при загрузке формы
        }

        private void textBoxPublishHouse_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAddMagazine_Click(object sender, EventArgs e)
        {
            // Создаем новый журнал
            Magazine mag = new Magazine(
                MagazineTitle,              // название журнала
                MagazineVolume,             // том
                MagazineNumber,             // номер
                MagazineYear,               // год выпуска
                MagazineInvNumber,          // инвентарный номер
                MagazineTaken               // наличие
            );

            // Если подписка оформлена, вызываем метод Subs
            if (MagazineSubs)
                mag.Subs();

            magazines.Add(mag);

            // Очистка полей после добавления
            ClearMagazineFields();

            MessageBox.Show("Журнал добавлен!");
        }

        private void ClearMagazineFields()
        {
            MagazineTitle = "";
            MagazineVolume = 1;
            MagazineNumber = 1;
            MagazineYear = DateTime.Now.Year;
            MagazineInvNumber = 1;
            MagazineTaken = true;
            MagazineSubs = false;
        }
    }
}
