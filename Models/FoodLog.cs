using System;
using System.ComponentModel.DataAnnotations;

namespace RepLog.Models
{
    public class FoodLog
    {
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public DateTime Date { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [StringLength(100)]
        public string FoodName { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public int Calories { get; set; } // Total Kcal

        public double Protein { get; set; } // Dalam gram

        [StringLength(50)]
        public string MealTime { get; set; } = "Breakfast"; // Breakfast, Lunch, Dinner, Snack
    }
}