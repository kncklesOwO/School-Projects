namespace TurnierManager;
//PlayerStartNumber;CompetitionId;Points
//12;1;97
internal class Result
{
  public int PlayerStartNumber { get; set; }
  public int CompetitionId { get; set; }
  public int Points { get; set; }

  public override string ToString()
  {
    return $"{PlayerStartNumber};{CompetitionId};{Points}";
  }
}
