using Microsoft.EntityFrameworkCore;
using Relacionamentos.Models;
namespace Relacionamentos.Data
{
    public class MediaContext : DbContext
    {
        public MediaContext(DbContextOptions<MediaContext> options): base (options) { }

        public DbSet<Blog> Blogs => Set<Blog>();
        public DbSet<Post> Posts => Set<Post>();
    }
}
