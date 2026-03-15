using HotelData.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelData.Cammon
{
    public class ClientSeeder : IEntityTypeConfiguration<Client>
    {
        private readonly ICollection<Client> Clients=new List<Client>
        {
            new Client
                {
                    Id=1,
                    Name = "Ivan Petrov",
                    IDCard = "BG123456",
                    Address = "Sofia",
                    Phone = "0888123456",
                    Nationality = "Bulgarian"
                },

                new Client
                {   Id=2,
                    Name = "Maria Ivanova",
                    IDCard = "BG987654",
                    Address = "Plovdiv",
                    Phone = "0888555555",
                    Nationality = "Bulgarian"
                },

                new Client
                {   Id=3,
                    Name = "John Smith",
                    IDCard = "UK445566",
                    Address = "London",
                    Phone = "+44700000000",
                    Nationality = "British"
                }
        };
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.HasData(Clients);
        }
    }
}
