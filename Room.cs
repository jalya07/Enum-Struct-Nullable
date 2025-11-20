using System;
namespace EnumStructNullable1
{
	public class Room
	{
        private int _idCounter=1;

        public Room(string? name, double price, int capacity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Room name is required.");
            if (price <= 0)
                throw new Exception("Price must be greater than zero.");
            if (capacity <= 0)
                throw new Exception("Capacity must be greater than zero.");
            Id = _idCounter++;
            Name = name;
            Price = price;
            PersonCapacity =capacity;
            
        }

        public int Id { get;}
		public string? Name { get; set; }
		public double Price { get; set; }
		public int PersonCapacity { get; set; }
		public bool IsAvailable { get; set; }
        public string ShowInfo()
        {
            return $"ID: {Id}, Name: {Name}, Price: {Price}, " +
               $"Capacity: {PersonCapacity}, Available: {IsAvailable}";
        }
        public override string ToString()
        {
            return ShowInfo();
        }


    }
}

