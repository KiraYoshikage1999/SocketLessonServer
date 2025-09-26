using Microsoft.EntityFrameworkCore;
using SocketLessonServer.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocketLessonServer
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> clients {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EfDemoDb;", options => options.EnableRetryOnFailure());
        }
    }
}
