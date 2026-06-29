using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepLog.Data;
using RepLog.Models;

namespace RepLog.Controllers
{
    public class WorkoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== 1. DASHBOARD PRINCIPAL ====================
        // ==================== 1. DASHBOARD PRINCIPAL ====================
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;

            var allWorkouts = await _context.WorkoutLogs
                .Include(l => l.Exercise).ThenInclude(e => e!.MuscleGroup)
                .Include(l => l.Sets).ToListAsync();

            var allFoods = await _context.FoodLogs.ToListAsync();

            var allDates = allWorkouts.Select(w => w.Date.Date)
                .Union(allFoods.Select(f => f.Date.Date))
                .OrderByDescending(d => d)
                .ToList();

            var dailySummaries = new List<DailySummaryViewModel>();

            foreach (var date in allDates)
            {
                var workoutsOnDay = allWorkouts.Where(w => w.Date.Date == date).ToList();
                var foodsOnDay = allFoods.Where(f => f.Date.Date == date).ToList();

                dailySummaries.Add(new DailySummaryViewModel
                {
                    Date = date,
                    FormattedDate = date.ToString("yyyy-MM-dd"),
                    TotalCalories = foodsOnDay.Sum(f => f.Calories),
                    TotalProtein = foodsOnDay.Sum(f => f.Protein),
                    IsGymDay = workoutsOnDay.Any(),
                    FoodSummary = foodsOnDay.Select(f => f.FoodName).Take(3).ToList(),
                    WorkoutLogs = workoutsOnDay,
                    FoodLogs = foodsOnDay
                });
            }

            // --- HITUNG STATISTIK BEBAN ---
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            var startOfWeek = today.AddDays(-1 * diff).Date;
            ViewBag.WeeklySets = allWorkouts.Where(l => l.Date >= startOfWeek && l.Date < today.AddDays(1)).SelectMany(l => l.Sets).Count();
            ViewBag.MonthlySets = allWorkouts.Where(l => l.Date >= new DateTime(today.Year, today.Month, 1)).SelectMany(l => l.Sets).Count();

            // 🔥 FIX UTAMA: HITUNG AKUMULASI NUTRISI KHUSUS HARI INI 🔥
            var foodsToday = allFoods.Where(f => f.Date.Date == today).ToList();
            ViewBag.CaloriesEaten = foodsToday.Sum(f => f.Calories);
            ViewBag.ProteinEaten = foodsToday.Sum(f => f.Protein);

            // Rekomendasi Pintar Sederhana
            ViewBag.SmartRecommendation = "Push Day";
            ViewBag.RecommendationReason = "Target dada, bahu, dan tricep untuk hasil optimal harian.";
            ViewBag.Exercises = await _context.Exercises.OrderBy(e => e.Name).ToListAsync();

            return View(dailySummaries);
        }

        // ==================== 2. INTERACTIVE GRID CALENDAR ====================
        public async Task<IActionResult> Calendar(int? month, int? year)
        {
            var today = DateTime.Today;
            int targetMonth = month ?? today.Month;
            int targetYear = year ?? today.Year;

            var firstDayOfMonth = new DateTime(targetYear, targetMonth, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            var workouts = await _context.WorkoutLogs
                .Where(l => l.Date >= firstDayOfMonth && l.Date <= lastDayOfMonth)
                .Include(l => l.Exercise).ThenInclude(e => e!.MuscleGroup)
                .Include(l => l.Sets)
                .ToListAsync();

            var foods = await _context.FoodLogs
                .Where(f => f.Date >= firstDayOfMonth && f.Date <= lastDayOfMonth)
                .ToListAsync();

            var dailySummaries = new List<DailySummaryViewModel>();
            int daysInMonth = DateTime.DaysInMonth(targetYear, targetMonth); // <-- FIX: Deklarasi variabel penentu jumlah hari

            for (int day = 1; day <= daysInMonth; day++)
            {
                var loopDate = new DateTime(targetYear, targetMonth, day);
                var workoutsOnDay = workouts.Where(w => w.Date.Date == loopDate.Date).ToList();
                var foodsOnDay = foods.Where(f => f.Date.Date == loopDate.Date).ToList();

                var workoutTypeToday = workoutsOnDay.Select(w => w.WorkoutType).FirstOrDefault();

                dailySummaries.Add(new DailySummaryViewModel
                {
                    Date = loopDate,
                    FormattedDate = loopDate.ToString("yyyy-MM-dd"),
                    TotalCalories = foodsOnDay.Sum(f => f.Calories),
                    TotalProtein = foodsOnDay.Sum(f => f.Protein),
                    IsGymDay = workoutsOnDay.Any(),
                    FoodSummary = !string.IsNullOrEmpty(workoutTypeToday) ? new List<string> { workoutTypeToday } : new List<string>()
                });
            }

            ViewBag.SelectedMonth = targetMonth;
            ViewBag.SelectedYear = targetYear;

            return View(dailySummaries);
        }

        // ==================== 3. SINGLE PAGE DETAIL (FOOD + WORKOUT INTEGRATED) ====================
        public async Task<IActionResult> DailyDetail(DateTime date)
        {
            var targetDate = date.Date;

            var workouts = await _context.WorkoutLogs
                .Where(w => w.Date.Date == targetDate)
                .Include(w => w.Exercise).ThenInclude(e => e!.MuscleGroup)
                .Include(w => w.Sets)
                .ToListAsync();

            var foods = await _context.FoodLogs
                .Where(f => f.Date.Date == targetDate)
                .ToListAsync();

            var detail = new DailySummaryViewModel
            {
                Date = targetDate,
                FormattedDate = targetDate.ToString("yyyy-MM-dd"),
                TotalCalories = foods.Sum(f => f.Calories),
                TotalProtein = foods.Sum(f => f.Protein),
                IsGymDay = workouts.Any(),
                WorkoutLogs = workouts,
                FoodLogs = foods
            };

            // Ambil daftar gerakan untuk dropdown pilihan di dalam satu halaman detail
            ViewBag.Exercises = await _context.Exercises.OrderBy(e => e.Name).ToListAsync();

            return View(detail);
        }

        // POST: Simpan Makanan Langsung dari Detail Harian
        [HttpPost]
        public async Task<IActionResult> AddFoodFromDetail(string date, string foodName, int calories, double protein, string mealTime)
        {
            if (DateTime.TryParse(date, out DateTime parsedDate) && !string.IsNullOrEmpty(foodName) && calories > 0)
            {
                var foodLog = new FoodLog
                {
                    Date = parsedDate,
                    FoodName = foodName,
                    Calories = calories,
                    Protein = protein,
                    MealTime = mealTime
                };
                _context.FoodLogs.Add(foodLog);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("DailyDetail", new { date = date });
        }

        // 1. POST: Hapus Makanan
        [HttpPost]
        public async Task<IActionResult> DeleteFoodFromDetail(int id, string returnDate)
        {
            var food = await _context.FoodLogs.FindAsync(id);
            if (food != null)
            {
                _context.FoodLogs.Remove(food);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("DailyDetail", new { date = returnDate });
        }

        // 2. POST: Hapus Log Gerakan Latihan
        [HttpPost]
        public async Task<IActionResult> DeleteWorkoutFromDetail(int id, string returnDate)
        {
            var log = await _context.WorkoutLogs.FindAsync(id);
            if (log != null)
            {
                _context.WorkoutLogs.Remove(log);
                await _context.SaveChangesAsync(); // Cascade delete otomatis menghapus set di dalamnya
            }
            return RedirectToAction("DailyDetail", new { date = returnDate });
        }

        // POST: Simpan Gerakan Workout + Category Split Langsung dari Detail Harian
        [HttpPost]
        public async Task<IActionResult> AddWorkoutFromDetail(DateTime date, int exerciseId, string workoutType, List<double> weight, List<int> reps, List<bool> isDropSet)
        {
            if (exerciseId > 0 && weight != null && weight.Count > 0)
            {
                var workoutLog = new WorkoutLog
                {
                    Date = date,
                    ExerciseId = exerciseId,
                    WorkoutType = workoutType, // Menyimpan "Push Day", "Pull Day", atau "Leg Day"
                    GeneralNotes = ""
                };
                _context.WorkoutLogs.Add(workoutLog);
                await _context.SaveChangesAsync();

                // Simpan baris data set bebannya secara dinamis
                for (int i = 0; i < weight.Count; i++)
                {
                    if (reps[i] > 0)
                    {
                        var set = new WorkoutSet
                        {
                            WorkoutLogId = workoutLog.Id,
                            SetNumber = i + 1,
                            Weight = weight[i],
                            Reps = reps[i],
                            IsDropSet = isDropSet != null && isDropSet.Count > i && isDropSet[i]
                        };
                        _context.WorkoutSets.Add(set);
                    }
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("DailyDetail", new { date = date.ToString("yyyy-MM-dd") });
        }

        // ==================== 4. LEGACY ACTIONS (RETAINED) ====================
        public async Task<IActionResult> Create()
        {
            ViewBag.Exercises = await _context.Exercises
                .Include(e => e.MuscleGroup)
                .OrderBy(e => e.MuscleGroup!.Name)
                .ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DateTime date, int exerciseId, string? notes, List<double> weights, List<int> reps, List<bool> isDropSets)
        {
            if (exerciseId > 0 && weights.Count > 0)
            {
                var log = new WorkoutLog { Date = date, ExerciseId = exerciseId, GeneralNotes = notes, WorkoutType = "Push Day" };
                _context.WorkoutLogs.Add(log);
                await _context.SaveChangesAsync();

                for (int i = 0; i < weights.Count; i++)
                {
                    var set = new WorkoutSet { WorkoutLogId = log.Id, SetNumber = i + 1, Weight = weights[i], Reps = reps[i], IsDropSet = isDropSets != null && isDropSets.Count > i ? isDropSets[i] : false };
                    _context.WorkoutSets.Add(set);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Create));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var log = await _context.WorkoutLogs.Include(l => l.Sets).FirstOrDefaultAsync(l => l.Id == id);
            if (log == null) return NotFound();

            ViewBag.Exercises = await _context.Exercises.Include(e => e.MuscleGroup).OrderBy(e => e.MuscleGroup!.Name).ToListAsync();
            return View(log);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, DateTime date, int exerciseId, string? notes, List<double> weights, List<int> reps, List<bool> isDropSets)
        {
            var log = await _context.WorkoutLogs.Include(l => l.Sets).FirstOrDefaultAsync(l => l.Id == id);
            if (log == null) return NotFound();

            log.Date = date;
            log.ExerciseId = exerciseId;
            log.GeneralNotes = notes;

            _context.WorkoutSets.RemoveRange(log.Sets);
            if (weights != null)
            {
                for (int i = 0; i < weights.Count; i++)
                {
                    var set = new WorkoutSet { WorkoutLogId = log.Id, SetNumber = i + 1, Weight = weights[i], Reps = reps[i], IsDropSet = isDropSets != null && isDropSets.Count > i ? isDropSets[i] : false };
                    _context.WorkoutSets.Add(set);
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var log = await _context.WorkoutLogs.FindAsync(id);
            if (log != null)
            {
                _context.WorkoutLogs.Remove(log);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Analytics()
        {
            ViewBag.Exercises = await _context.Exercises.Include(e => e.MuscleGroup).OrderBy(e => e.MuscleGroup!.Name).ToListAsync();
            return View();
        }
        [HttpGet]
        public async Task<JsonResult> GetChartData(int exerciseId)
        {
            // Ambil semua log untuk gerakan tertentu, urutkan berdasarkan tanggal
            var logs = await _context.WorkoutLogs
                .Where(l => l.ExerciseId == exerciseId)
                .Include(l => l.Sets)
                .OrderBy(l => l.Date)
                .ToListAsync();

            // Olah data: Kita ambil Tanggal sebagai Label, dan Kalkulasi Volume/Max Weight sebagai Data
            var chartData = logs.GroupBy(l => l.Date.Date)
                .Select(group => new
                {
                    Date = group.Key.ToString("dd MMM"), // Contoh: 30 Mei
                                                         // Kalkulasi Total Volume: Sum(Beban * Reps) untuk semua set di hari itu
                    Volume = group.SelectMany(l => l.Sets).Sum(s => s.Weight * s.Reps),
                    // Kalkulasi Beban Tertinggi (PR) di hari itu
                    MaxWeight = group.SelectMany(l => l.Sets).Any() ? group.SelectMany(l => l.Sets).Max(s => s.Weight) : 0
                }).ToList();

            return Json(chartData);
        }
    }
}