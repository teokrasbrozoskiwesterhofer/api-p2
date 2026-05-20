using Microsoft.EntityFrameworkCore;

public class AppDbContent : DbContext
{
    public AppDbContent(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Produto> Consultas => Set<Consulta>();

}