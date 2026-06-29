public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Foreign Key ke MuscleGroup
    public int MuscleGroupId { get; set; }
    public MuscleGroup? MuscleGroup { get; set; }
}