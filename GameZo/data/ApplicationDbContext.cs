
using GameView.Models;

namespace GameView.data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GameDevice>().
                HasKey(gd => new { gd.deviceId, gd.gameId });
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Game> Games { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Devices> Devices { get; set; }
        public DbSet<GameDevice> GameDevices { get; set; }
    }
}
