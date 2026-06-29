using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RepLog.Models
{
    public class WorkoutLog
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string? GeneralNotes { get; set; }

        public int ExerciseId { get; set; }
        public Exercise? Exercise { get; set; }

        public List<WorkoutSet> Sets { get; set; } = new();

        [StringLength(50)]
        public string WorkoutType { get; set; } = "Push Day";
    }
}