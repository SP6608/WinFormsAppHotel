using HotelData.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelData.Cammon
{
    public class RoomSeeder : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.HasData(
                new Room
                {
                    Id = 1,
                    Number = "101",
                    Beds = 1,
                    TypeId = 1,
                    Price = 50
                },
                new Room
                {
                    Id = 2,
                    Number = "102",
                    Beds = 2,
                    TypeId = 1,
                    Price = 70
                },
                new Room
                {
                    Id = 3,
                    Number = "201",
                    Beds = 2,
                    TypeId = 2,
                    Price = 120
                },
                new Room
                {
                    Id = 4,
                    Number = "202",
                    Beds = 3,
                    TypeId = 2,
                    Price = 150
                },
                new Room
                {
                    Id = 5,
                    Number = "301",
                    Beds = 3,
                    TypeId = 3,
                    Price = 200
                },
                new Room
                {
                    Id = 6,
                    Number = "401",
                    Beds = 4,
                    TypeId = 4,
                    Price = 350
                }
            );
        }
    }
}