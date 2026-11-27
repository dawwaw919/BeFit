using BeFit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ExerciseType> ExerciseTypes { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }
        public DbSet<PerformedExercise> PerformedExercises { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Nazwy typów ćwiczeń są unikalne
            builder.Entity<ExerciseType>()
                .HasIndex(e => e.Name)
                .IsUnique();

            builder.Entity<TrainingSession>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PerformedExercise>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Usunięcie sesji usuwa też jej ćwiczenia
            builder.Entity<PerformedExercise>()
                .HasOne(p => p.TrainingSession)
                .WithMany(s => s.PerformedExercises)
                .HasForeignKey(p => p.TrainingSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Używanego typu ćwiczenia nie można usunąć
            builder.Entity<PerformedExercise>()
                .HasOne(p => p.ExerciseType)
                .WithMany()
                .HasForeignKey(p => p.ExerciseTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
