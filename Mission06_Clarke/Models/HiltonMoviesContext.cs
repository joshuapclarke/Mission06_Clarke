using Microsoft.EntityFrameworkCore;

namespace Mission06_Clarke.Models;

public class HiltonMoviesContext : DbContext
{
    public HiltonMoviesContext(DbContextOptions<HiltonMoviesContext> options) : base(options)
    {
    }
    
    public DbSet<Movie> HiltonMovies { get; set; }
    public DbSet<Category> Categories { get; set; }
}