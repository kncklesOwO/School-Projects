namespace WorkshopsRegistration;

public class Workshop
{
  //Id;Title;Category;DurationMinutes;Price;Capacity
  public required int Id { get; set; }
  public required string Title { get; set; }
  public required string Category { get; set; }
  public required int DurationMinutes { get; set; }
  public required int Price { get; set; }
  public required int Capacity { get; set; }
  public required int RemainingCapacity { get; set; }
  public static Workshop Parse(string line)
  {
    string[] parts = line.Split(';');
    return new Workshop
    {
      Id = int.Parse(parts[0]),
      Title = parts[1],
      Category = parts[2],
      DurationMinutes = int.Parse(parts[3]),
      Price = int.Parse(parts[4]),
      Capacity = int.Parse(parts[5]),
      RemainingCapacity = int.Parse(parts[5]),
    };
  }

  public override string ToString() => Title;
}
