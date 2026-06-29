using System;

namespace RepLog.Models
{
    public class WorkoutSet
    {
        public int Id { get; set; }
        public int SetNumber { get; set; }
        public double Weight { get; set; }
        public int Reps { get; set; }
        public bool IsDropSet { get; set; }

        // Relasi ke tabel induk WorkoutLog
        public int WorkoutLogId { get; set; }
        public WorkoutLog? WorkoutLog { get; set; } // <-- Baris ini tidak akan error lagi!
    }
}