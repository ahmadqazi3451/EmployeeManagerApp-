using System.Data.Common;
using Microsoft.EntityFrameworkCore;
namespace Self_Try2.Models
{
    public class EmployeeDBContex : DbContext

    {


        public EmployeeDBContex(DbContextOptions options):base(options)
        {
            
        }
        public DbSet<Employee> Employees { get; set; }
    }
}
