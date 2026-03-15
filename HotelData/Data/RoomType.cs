using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelData.Data
{
    public class RoomType
    {
        public RoomType()
        {
            this.Rooms = new HashSet<Room>();
        }

        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        public virtual ICollection<Room> Rooms { get; set; }= new HashSet<Room>();
    }
}
