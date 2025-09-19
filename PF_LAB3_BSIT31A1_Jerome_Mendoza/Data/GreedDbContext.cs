using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A1_Jerome_Mendoza.Models;

namespace PF_LAB3_BSIT31A1_JeromeMendoza.Data

{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }
    }
}
