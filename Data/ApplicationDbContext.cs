using Microsoft.EntityFrameworkCore;
using RepLog.Models;

namespace RepLog.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MuscleGroup> MuscleGroups { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<WorkoutLog> WorkoutLogs { get; set; }
        public DbSet<FoodLog> FoodLogs { get; set; }
        public DbSet<WorkoutSet> WorkoutSets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cascade delete: Kalau log dihapus, set di dalamnya ikut terhapus
            modelBuilder.Entity<WorkoutSet>()
                .HasOne(s => s.WorkoutLog)
                .WithMany(l => l.Sets)
                .HasForeignKey(s => s.WorkoutLogId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- DATA SEEDING KATEGORI OTOT ---
            modelBuilder.Entity<MuscleGroup>().HasData(
                new MuscleGroup { Id = 1, Name = "Shoulder", HexColor = "#FFD700" }, // Kuning
                new MuscleGroup { Id = 2, Name = "Chest", HexColor = "#FF4500" },    // Merah
                new MuscleGroup { Id = 3, Name = "Back", HexColor = "#1E90FF" },     // Biru
                new MuscleGroup { Id = 4, Name = "Bicep", HexColor = "#32CD32" },    // Hijau
                new MuscleGroup { Id = 5, Name = "Tricep", HexColor = "#BA55D3" }    // Ungu
            );

            // --- DATA SEEDING VARIASI GERAKAN ---
            modelBuilder.Entity<Exercise>().HasData(
                // Shoulder
                new Exercise { Id = 1, Name = "Shoulder Press Machine", MuscleGroupId = 1 },
                new Exercise { Id = 2, Name = "Rear Delt Fly", MuscleGroupId = 1 },
                new Exercise { Id = 3, Name = "Lateral Raise", MuscleGroupId = 1 },
                new Exercise { Id = 4, Name = "Shoulder Press Dumbbell", MuscleGroupId = 1 },

                // Chest
                new Exercise { Id = 5, Name = "Incline Chest Machine", MuscleGroupId = 2 },
                new Exercise { Id = 6, Name = "Chest Press Machine", MuscleGroupId = 2 },
                new Exercise { Id = 7, Name = "Bench Press Dumbbell", MuscleGroupId = 2 },
                new Exercise { Id = 8, Name = "Incline Bench Press Dumbbell", MuscleGroupId = 2 },
                new Exercise { Id = 9, Name = "Chest Fly Machine", MuscleGroupId = 2 },

                // Back
                new Exercise { Id = 10, Name = "Lat Pulldown", MuscleGroupId = 3 },
                new Exercise { Id = 11, Name = "Cable Row", MuscleGroupId = 3 },

                // Bicep
                new Exercise { Id = 12, Name = "Dumbbell Curl", MuscleGroupId = 4 },

                // Tricep
                new Exercise { Id = 13, Name = "Tricep Pushdown", MuscleGroupId = 5 }
            );
        }
    }
}