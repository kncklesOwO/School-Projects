using System.IO;
using System.Numerics;
namespace TurnierManager;

internal class TournamentManager
{
  public List<Player> Players { get; set; }
  public List<Competition> Competitions { get; set; }
  public List<Result> Results { get; set; }
  public Dictionary<int, Player> PlayersByStartNumber { get; set; } = [];

  public TournamentManager(List<Player> players, List<Competition> competitions, List<Result> results)
  {
    // i = 1 -> Kopfzeile überspringen (falls die CSV keine hat: wieder bei 0 starten)
    string[] lines = File.ReadAllLines(@"csv\players.csv");
    for (int i = 1; i < lines.Length; i++)
    {
      var player = Player.Parse(lines[i]);
      players.Add(player);
      PlayersByStartNumber.Add(player.StartNumber, player);
    }

    string[] lines2 = File.ReadAllLines(@"csv\competitions.csv");
    for (int i = 1; i < lines2.Length; i++)
    {
      string[] parts = lines2[i].Split(';');
      Competition competition = new()
      {
        Id = int.Parse(parts[0]),
        Name = parts[1],
      };
      competitions.Add(competition);
    }

    // CSV: PlayerStartNumber;CompetitionId;Points
    string[] lines3 = File.ReadAllLines(@"csv\results.csv");
    for (int i = 1; i < lines3.Length; i++)
    {
      string[] parts = lines3[i].Split(';');
      Result result = new()
      {
        PlayerStartNumber = int.Parse(parts[0]),
        CompetitionId = int.Parse(parts[1]),
        Points = int.Parse(parts[2]),
      };
      results.Add(result);
    }

    Players = players;
    Competitions = competitions;
    Results = results;
  }
}
