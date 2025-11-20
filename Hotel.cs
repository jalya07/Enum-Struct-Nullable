using System;
using static EnumStructNullable1.Program;

namespace EnumStructNullable1
{
	public class Hotel
	{
		public string Name { get; set; }
		private Room[] Rooms = new Room[0];

        public Hotel(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Hotel name is required.");
            Name = name;
        }
        public void AddRoom(Room room)
        {
            Array.Resize(ref Rooms, Rooms.Length + 1);
            Rooms[Rooms.Length - 1] = room;
        }
        public Room this[int index]
        {
            get => Rooms[index];
            set => Rooms[index] = value;
        }
        public void Reserve(int? roomId)
        {
            if (roomId == null)
                throw new Exception("Room ID is null.");
            Room room = Rooms.FirstOrDefault(r => r.Id == roomId);
            if (room == null)
                throw new NotFoundException($"Room with ID {roomId} not found.");
            if (!room.IsAvailable)
                throw new NotAvailableException("This room is already reserved!");
            room.IsAvailable = false;
        }
    }
}

