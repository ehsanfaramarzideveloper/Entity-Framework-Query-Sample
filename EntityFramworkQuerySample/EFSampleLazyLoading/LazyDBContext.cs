

using Microsoft.EntityFrameworkCore;

namespace EFSampleLazyLoading
{
    public class LazyDBContext:DbContext
    {
        public DbSet<Person>People { get; set; }
        public LazyDBContext(DbContextOptions<LazyDBContext> options) : base(options)
        {

        }
    }
}
