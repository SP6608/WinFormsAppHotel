using HotelData.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelData.Cammon
{
    public class RoomTypeSeeder : IEntityTypeConfiguration<RoomType>
    {
        public void Configure(EntityTypeBuilder<RoomType> builder)
        {
            builder.HasData(
                new RoomType { Id = 1, Name = "Standard" },
                new RoomType { Id = 2, Name = "Deluxe" },
                new RoomType { Id = 3, Name = "Suite" },
                new RoomType { Id = 4, Name = "VIP" }
            );
        }
    }
}