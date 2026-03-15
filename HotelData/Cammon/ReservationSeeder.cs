using HotelData.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelData.Cammon
{
    public class ReservationSeeder : IEntityTypeConfiguration<Reservation>
    {
        private readonly ICollection<Reservation> Reservations=
            new List<Reservation>()
            {
                new Reservation
                {
                    Id=1,
                    ClientId = 1,
                    RoomId = 1,
                    Date = new DateTime(2026,3,10),
                    StayDuration = 3
                },

                new Reservation
                {   Id=2,
                    ClientId = 2,
                    RoomId = 2,
                    Date = new DateTime(2026,3,12),
                    StayDuration = 5
                },

                new Reservation
                {   Id = 3,
                    ClientId = 3,
                    RoomId = 3,
                    Date = new DateTime(2026,3,15),
                    StayDuration = 2
                }
            };
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.HasData(Reservations);
        }
    }
}
