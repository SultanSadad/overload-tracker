using System;
using System.Collections.Generic;

namespace RepLog.Models
{
    public class DailySummaryViewModel
    {
        public DateTime Date { get; set; }
        public string FormattedDate { get; set; } = string.Empty;
        public int TotalCalories { get; set; }
        public double TotalProtein { get; set; }
        public bool IsGymDay { get; set; }
        public List<string> FoodSummary { get; set; } = new();
        public List<WorkoutLog> WorkoutLogs { get; set; } = new();
        public List<FoodLog> FoodLogs { get; set; } = new();
    }
}