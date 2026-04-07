using ChatSharedData;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatServerApi
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Message> Messages { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                @"server=localhost;port = 3306;
                  user = root;
                  password =;
                  database = chatmeisterapi",
                ServerVersion.Parse("10.4.17-mariadb")
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Chat>().HasData(
                new Chat { Id = 1 },
                new Chat { Id = 2 }
            );

            modelBuilder.Entity<Message>().HasData(
                new Message { Id = 1, ChatId = 1, Author = "Alice", Text = "Hello" },
                new Message { Id = 2, ChatId = 1, Author = "Bob", Text = "Hi" },
                new Message { Id = 3, ChatId = 2, Author = "Alice", Text = "How are you?" },
                new Message { Id = 4, ChatId = 2, Author = "Charlie", Text = "Fine thanks" }
            );
        }
    }
}
