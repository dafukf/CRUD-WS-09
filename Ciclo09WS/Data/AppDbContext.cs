using Ciclo09WS.Models;
using Microsoft.EntityFrameworkCore;

namespace Ciclo09WS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public DbSet<Agencia> Agencias { get; set; }
}