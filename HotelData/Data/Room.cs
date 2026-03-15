namespace HotelData.Data
{
    public class Room
    {
        public int Id { get; set; }
        public string Number { get; set; } = null!;
        public int Beds { get; set; }

        public int TypeId { get; set; }
        public virtual RoomType RoomType { get; set; } = null!;

        public double Price { get; set; }

        public virtual ICollection<Reservation> Reservations { get; set; }
            =new List<Reservation>(); 
    }
}
