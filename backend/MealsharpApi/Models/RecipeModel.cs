namespace MealsharpApi.Models;

public class TodoItem
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public long Time { get; set; }
    public string? Instructions { get; set; }
}
