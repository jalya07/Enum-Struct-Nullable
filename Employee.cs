using System;
namespace EnumStructNullable1
{
	public class Employee
	{
        public Employee(string name, string surname, DateTime birthday, double salary)
        {
            Name = name;
            Surname = surname;
            Birthday = birthday;
            Salary = salary;
        }

        public string Name { get; set; }
		public string Surname { get; set; }
		public DateTime Birthday { get; set; }
		public double Salary { get; set; }
        

    }

}

