namespace EnumStructNullable1;

class Program
{
    static void Main(string[] args)
    {
        
        Employee[] employees = {
        new Employee("Ali", "HUseyinov", new DateTime(1999, 5, 10), 2500),
        new Employee("Alixan","Adbullu",new DateTime(2001,3,4),1300),
        new Employee("Rufan","Hesenov",new DateTime(2007,4,7),3000),
        };
        DateTime d1 = new DateTime(1990, 1, 1);
        DateTime d2 = new DateTime(2010, 1, 1);

        int result = GetEmployeeCount(employees, d1, d2, 2000);

        Console.WriteLine("Netice: " + result);
        try
        {

            Hotel hotel = new Hotel("Hilton");
            Room r1 = new Room("Standart", 125, 2);
            Room r2 = new Room("Deluex", 200, 3);
            hotel.AddRoom(r1);
            hotel.AddRoom(r2);
            hotel.Reserve(r1.Id);
            Console.WriteLine("Room 1 reserved!");
            hotel.Reserve(r1.Id);
        }
        catch(Exception ex)
        {
            Console.WriteLine("Oshibka:"+ex.Message);
        }



        Weapon gun = new Weapon(30, 10, 3.0, false);
        bool running = true;
        while (running)
        {
            Console.WriteLine("0 - Информация");
            Console.WriteLine("1 - Shoot");
            Console.WriteLine("2 - Fire");
            Console.WriteLine("3 - GetRemainBulletCount");
            Console.WriteLine("4 - Reload");
            Console.WriteLine("5 - ChangeFireMode");
            Console.WriteLine("6 - Выход");
            Console.WriteLine("7 - Редактирование (T/S/D)");
            Console.Write("Выберите команду: ");
            string input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "0":
                    gun.Info();
                    break;
                case "1":
                    gun.Shoot();
                    break;
                case "2":
                    gun.Fire();
                    break;
                case "3":
                    Console.WriteLine("Нужно пуль до полного магазина:"+ gun.GetRemainBulletCount());
                    break;
                case "4":
                    gun.Reload();
                    break;
                case "5":
                    gun.ChangeFireMode();
                    break;
                case "6":
                    running = false;
                    break;
                case "7":
                    Console.WriteLine("Введите T (вместимость), S (пули), D (скорость):");
                    char C = Console.ReadKey().KeyChar;
                    Console.WriteLine();
                    gun.Edit(C);
                    break;
                default:
                    Console.WriteLine("Неверная команда!");
                    break;
            }
            Console.WriteLine();
        }
    }

    public static int GetEmployeeCount(Employee[] employees, DateTime date1, DateTime date2, double salaryLimit)
    {
        int count = 0;
        DateTime start = date1 < date2 ? date1 : date2;
        DateTime end = date1 > date2 ? date1 : date2;
        foreach (var emp in employees)
        {
            if (emp.Birthday >= start &&
                emp.Birthday <= end &&
                emp.Salary > 2000)
            {
                count++;
            }

        }
        return count;
    }
    public class NotAvailableException : Exception
    {
        public NotAvailableException(string message) : base(message) { }
    }
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}

