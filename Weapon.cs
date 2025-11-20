using System;
namespace EnumStructNullable1
{
	public class Weapon
	{
        public Weapon(int capacity, int count, double emptyTime, bool isAuto)
        {
            if (capacity <= 0 || count < 0 || emptyTime <= 0)
                throw new Exception("Все значения должны быть положительными!");
            if (count > capacity)
                throw new Exception("Гиль больше, чем вместимость магазина!");
            BulletCapacity = capacity;
            BulletCount = count;
            EmptyTime = emptyTime;
            IsAuto = isAuto;
        }

        public int BulletCapacity { get;private set; }
		public int BulletCount { get;private set; }
		public double EmptyTime { get; private set; }
		public bool IsAuto { get; private set; }

        public void Shoot()
        {
            if(BulletCount == 0)
            {
                Console.WriteLine("Puli zakoncilis");
                return;
            }
            BulletCount--;
            Console.WriteLine("Vistrel!Ostalos pul:" + BulletCount);
        }
        public void Fire()
        {
            if (BulletCount == 0)
            {
                Console.WriteLine("V magazine zakomcilis puli");
                return;
            }
            Console.WriteLine( IsAuto?
                 "Автоматический огонь!" :
                 "Одиночные выстрелы!");
            double OneBulletTime = EmptyTime / BulletCount;
            double totalTime = BulletCount * OneBulletTime;
            Console.WriteLine($"Стреляю все пули... Магазин опустел за {totalTime:F2} сек.");
            BulletCount = 0;
        }
        public int GetRemainBulletCount()
        {
            return BulletCapacity - BulletCount;
        }
        public void Reload()
        {
            int need = GetRemainBulletCount();
            BulletCount = BulletCapacity;
            Console.WriteLine("Reload!");
        }
        public void ChangeFireMode()
        {
            IsAuto = !IsAuto;
            Console.WriteLine("Новый режим: "+ (IsAuto ?" Автоматический":" Одиночный"));
        }
        public void Info()
        {
            Console.WriteLine("\n===== Weapon Info =====");
            Console.WriteLine($"Вместимость: {BulletCapacity}");
            Console.WriteLine($"Пуль сейчас: {BulletCount}");
            Console.WriteLine($"Время полного расстрела: {EmptyTime} сек.");
            Console.WriteLine($"Режим огня: {(IsAuto ? "Авто" : "Одиночный")}");
            Console.WriteLine("=======================\n");
        }
        public void Edit(char C)
        {
            switch (char.ToUpper(C))
            {
                case 'T':
                    Console.WriteLine("Введите новую вместимость:");
                    BulletCapacity = int.Parse(Console.ReadLine());
                    if (BulletCount > BulletCapacity)
                        BulletCount = BulletCapacity;
                    break;
                case 'S':
                    Console.WriteLine("Введите количество пуль:");
                    int count = int.Parse(Console.ReadLine());
                    if (count > BulletCapacity)
                        count = BulletCapacity;
                    break;
                case 'D':
                    Console.WriteLine("Введите новую скорость разрядки:");
                    EmptyTime = double.Parse(Console.ReadLine());
                    break;
                default:
                    Console.WriteLine("Неверная команда.");
                    break;
            }
        }
	}
}

