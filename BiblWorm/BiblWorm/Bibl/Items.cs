using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiblWorm.Bibl
{
    abstract class Items : IComparable
    {
        // Защищенные поля, доступные в наследниках
        protected long invNumber; // инвентарный номер
        protected bool taken;    // взято/наличие

        public Items(long invNumber, bool taken)
        {
            this.invNumber = invNumber;
            this.taken = taken;
        }

        public Items()
        {
            this.taken = true;
        }

        public bool IsAvailable()
        {
            if (taken == true)
                return true;
            else
                return false;
        }

        public long GetInvNumber()
        {
            return invNumber;
        }

        protected void Take()
        {
            taken = false;
        }

        public void Return()
        {
            taken = true;
        }

        // Реализация метода CompareTo интерфейса IComparable для сортировки по инв. номеру
        public int CompareTo(object obj)
        {
            if (obj == null) return 1; // null всегда идет в конец
            
            Items it = obj as Items;
            if (it == null)
                throw new ArgumentException("Объект не является типом Items");
            
            // Сравнение по инвентарному номеру
            return this.invNumber.CompareTo(it.invNumber);
        }

        // Абстрактные методы - их реализация ОБЯЗАТЕЛЬНА в наследниках
        public abstract void ReturnSrok(); // Вернуть в срок
        public abstract override string ToString(); // Преобразовать в строку
    }
}