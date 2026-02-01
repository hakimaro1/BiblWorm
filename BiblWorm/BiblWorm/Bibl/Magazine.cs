using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiblWorm.Bibl
{
    class Magazine : Item, IPubs
    {
        private int volume;    // Том
        private int number;    // Номер
        private string titleMag; // Название журнала
        private int yearMag;   // Год выпуска журнала

        // Свойство из интерфейса IPubs
        public bool IfSubs { get; set; }

        // Конструктор
        public Magazine(string titleMag, int volume, int number, int yearMag, long invNumber, bool taken)
            : base(invNumber, taken)
        {
            this.titleMag = titleMag;
            this.volume = volume;
            this.number = number;
            this.yearMag = yearMag;
        }

        // Реализация метода из интерфейса IPubs
        public void Subs()
        {
            this.IfSubs = true;
        }

        // Свой собственный метод для расчета цены подписки
        public double PriceMag(int year)
        {
            double price;
            if (yearMag == year)
                price = 250;
            else
                price = 500;
            return price;
        }

        // Переопределение метода ToString()
        public override string ToString()
        {
            string isSubs = (this.IfSubs) ? "Подписка оформлена" : "Подписка отсутствует";
            return $"Журнал: {this.titleMag} \nТом: {this.volume}, Номер: {this.number}, Год: {this.yearMag} \nИнв. номер: {this.invNumber} \n{isSubs}\n";
        }

        // Наследуем ReturnSrok от Item, но для журнала он может не иметь смысла.
        // Мы просто вызовем базовую реализацию.
        public override void ReturnSrok()
        {
            base.ReturnSrok(); // Вызываем метод из класса Item
        }
    }
}