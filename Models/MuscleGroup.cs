public class MuscleGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Contoh: "Chest", "Shoulder"
    public string HexColor { get; set; } = string.Empty; // Contoh: "#FF0000" (Merah)

    // Relasi: Satu otot punya banyak gerakan
    public List<Exercise> Exercises { get; set; } = new();
}