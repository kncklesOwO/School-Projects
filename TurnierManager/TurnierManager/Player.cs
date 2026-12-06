namespace TurnierManager;
//StartNumber;FirstName;LastName;SchoolClass
//1;Anna;Gruber;3A
public class Player
{
  public required int StartNumber { get; set; }
  public required string FirstName { get; set; }
  public required string LastName { get; set; }
  public required string SchoolClass { get; set; }

  public override string ToString() => $"{StartNumber}. {LastName} {FirstName}";
  public string FullName => $"{LastName} {FirstName}";
  public static Player Parse(string line)
  {
    string[] parts = line.Split(";");
    Player player = new()
    {
     StartNumber = int.Parse(parts[0]),
      FirstName = parts[1],
      LastName = parts[2],
      SchoolClass = parts[3],
    };
    return player;
  }
}
