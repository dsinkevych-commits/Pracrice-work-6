using System;
using System.Collections;
using System.Text;

namespace VyribInterfaces
{
    // 1. Клас Виріб з IComparable (порівняння за вагою)
    class Vyrib : IComparable
    {
        public string Name { get; set; }      // назва виробу
        public double Weight { get; set; }    // вага в кг
        public decimal Price { get; set; }    // ціна в грн
        public int Quality { get; set; }      // якість за шкалою 1..5

        public Vyrib(string name, double weight, decimal price, int quality)
        {
            Name = name;
            Weight = weight;
            Price = price;
            Quality = quality;
        }

        // IComparable – порівняння за вагою
        public int CompareTo(object obj)
        {
            const string msg = "Порівнюваний об'єкт не є Виріб";
            Vyrib v = obj as Vyrib;
            if (v == null)
                throw new ArgumentException(msg);

            // сортування за вагою (зростання)
            return Weight.CompareTo(v.Weight);
        }

        public void Print()
        {
            Console.WriteLine(
                $"Назва: {Name,-12}  Вага: {Weight,6:F2} кг  Ціна: {Price,8:F2} грн  Якість: {Quality}");
        }

        // 2. IComparer – порівняння за ціною
        public class SortByPrice : IComparer
        {
            int IComparer.Compare(object x, object y)
            {
                Vyrib v1 = (Vyrib)x;
                Vyrib v2 = (Vyrib)y;

                // сортування за ціною (зростання)
                return v1.Price.CompareTo(v2.Price);
            }
        }

        // 2. IComparer – порівняння за якістю
        // Шкала: 1 – погано, 2 – задовільно, 3 – добре, 4 – дуже добре, 5 – відмінно
        public class SortByQuality : IComparer
        {
            int IComparer.Compare(object x, object y)
            {
                Vyrib v1 = (Vyrib)x;
                Vyrib v2 = (Vyrib)y;

                // більш якісні – першими (спадання якості)
                return v2.Quality.CompareTo(v1.Quality);
            }
        }
    }

    // 3. Колекція Вироби, що реалізує IEnumerable
    class Vyroby : IEnumerable
    {
        private Vyrib[] items;
        private int count;

        public Vyroby(int capacity)
        {
            items = new Vyrib[capacity];
            count = 0;
        }

        public void Add(Vyrib v)
        {
            if (count >= items.Length)
            {
                Console.WriteLine("Неможливо додати більше виробів – масив заповнений.");
                return;
            }
            items[count++] = v;
        }

        // Ітератор для foreach
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < count; i++)
            {
                yield return items[i];
            }
        }

        // Сортування за замовчуванням – за вагою (IComparable)
        public void Sort()
        {
            Array.Sort(items, 0, count);
        }

        // Сортування з вказаним IComparer (за ціною, за якістю тощо)
        public void Sort(IComparer comparer)
        {
            Array.Sort(items, 0, count, comparer);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;

            // 1. Створюємо "масив" виробів через колекцію Vyroby
            Vyroby vyroby = new Vyroby(5);
            vyroby.Add(new Vyrib("Болт", 0.10, 5.50m, 3));
            vyroby.Add(new Vyrib("Гайка", 0.05, 3.20m, 4));
            vyroby.Add(new Vyrib("Шайба", 0.02, 1.00m, 2));
            vyroby.Add(new Vyrib("Шестерня", 1.50, 80.00m, 5));
            vyroby.Add(new Vyrib("Вісь", 0.80, 40.00m, 4));

            Console.WriteLine("Список виробів (як введено):");
            foreach (Vyrib v in vyroby)
                v.Print();

            // Сортування за вагою – IComparable
            Console.WriteLine("\nСортування за вагою (IComparable):");
            vyroby.Sort();
            foreach (Vyrib v in vyroby)
                v.Print();

            // 3. Список виробів, впорядкований за ціною
            Console.WriteLine("\nСортування за ціною (IComparer – SortByPrice):");
            vyroby.Sort(new Vyrib.SortByPrice());
            foreach (Vyrib v in vyroby)
                v.Print();

            // Додатково: сортування за якістю
            Console.WriteLine("\nСортування за якістю (IComparer – SortByQuality):");
            vyroby.Sort(new Vyrib.SortByQuality());
            foreach (Vyrib v in vyroby)
                v.Print();

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}


