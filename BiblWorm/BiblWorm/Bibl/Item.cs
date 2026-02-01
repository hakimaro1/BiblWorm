using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiblWorm.Bibl
{
    class Item : Items
    {
        protected string title;     // Название
        protected string author;    // Автор
        protected string publishHouse; // Издательство
        protected int page;         // Кол-во страниц
        protected int year;         // Год издания
        protected bool returnSrok;  // Возвращено в срок?

        // Конструктор без параметров
        public Item() : base()
        {
        }

        // Конструктор с параметрами для базового класса (для использования в Magazine)
        public Item(long invNumber, bool taken) : base(invNumber, taken)
        {
            this.returnSrok = true; // По умолчанию вернули в срок
        }

        // Конструктор с параметрами
        public Item(string author, string title, string publishHouse, int page, int year, long invNumber, bool taken)
      : base(invNumber, taken)
        {
            this.author = author;
            this.title = title;
            this.publishHouse = publishHouse;
            this.page = page;
            this.year = year;
            this.returnSrok = true; // По умолчанию вернули в срок
        }

        // Переопределение абстрактного метода ReturnSrok
        public override void ReturnSrok()
        {
            this.returnSrok = true;
        }

        // Метод для отметки о несвоевременном возврате
        public void TakeItem()
        {
            if (this.returnSrok)
                base.Take();
            else
                this.returnSrok = false;
        }

        // Переопределение абстрактного метода ToString()
        public override string ToString()
        {
            string isAvailable = (this.taken) ? "Доступна" : "На руках";
            string returnedOnTime = (this.returnSrok) ? "Да" : "Нет";
            return $"Книга: {this.title} \nАвтор: {this.author} \nИздательство: {this.publishHouse}, {this.year} \nСтр.: {this.page} \nИнв. номер: {this.invNumber} \nНаличие: {isAvailable} \nВозврат в срок: {returnedOnTime}\n";
        }
    }
}