using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelData.Data
{
    public class Reservation
    {
        public int Id { get; set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; set; }

        [ForeignKey(nameof(Room))]
        public int RoomId { get; set; }

        [Column(TypeName = "date")]
        public DateTime Date { get; set; }

        [Range(1, 365)]
        public int StayDuration { get; set; }

        public virtual Client? Client { get; set; }

        public virtual Room? Room { get; set; }
    }
}
