
using Microsoft.EntityFrameworkCore;
using WebApplication3.Model;
namespace WebApplication3.DataBind

{
    public class binddata : DbContext
    {
        public binddata(DbContextOptions<binddata> options) : base(options)
        {

        }
        public DbSet<employeedata> employeedata { get; set; }

        public DbSet<bindempdatasp> bindempdatasp { get; set; }

    }


}
