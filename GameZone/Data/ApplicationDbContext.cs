using GameZone.Models;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Data
{
    public class ApplicationDbContext : DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
        }


        //Add Domain method To migrate the data

        public DbSet<Game> Games { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<GameDevice> GameDevices { get; set; }






        // To Defenation that GameDevice model has a composte Key
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(new Category[]
            {
                 new Category { Id = 1, Name = "Sports" },
                 new Category { Id = 2, Name = "Actions" },
                 new Category { Id = 3, Name = "Adventure" },
                 new Category { Id = 4, Name = "Racing" },
                 new Category { Id = 5, Name = "Fighting" },
                 new Category { Id = 6, Name = "Film" },


            });


            modelBuilder.Entity<Device>().HasData(new Device[] { 
            
                new Device {Id = 1 , Name =" Playstations" ,Icon ="bi bi-controller" },
                new Device {Id = 2 , Name =" XBox" ,Icon ="bi bi-xbox " },
                new Device {Id = 3 , Name =" Nintendo Switch" ,Icon ="bi bi-nintendo-switch " },
                new Device {Id = 4 , Name =" PC" ,Icon ="bi bi-pc " },


            });   

            modelBuilder.Entity<GameDevice>().HasKey(e => new { e.DeviceId, e.GameId }); // حددت مين الي هيكون ال key
            base.OnModelCreating(modelBuilder);
        }



    }
}





   