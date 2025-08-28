using Microsoft.EntityFrameworkCore;
namespace WebApiTraineeApplication.Model
{
    public class TraineeContext : DbContext
    {
        public TraineeContext(DbContextOptions<TraineeContext> options) : base(options)
        {
        }
        public DbSet<Trainee> Trainees { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder dbContextOptionsBuilder)
        {
            base.OnConfiguring(dbContextOptionsBuilder);

        }
    } 
}
