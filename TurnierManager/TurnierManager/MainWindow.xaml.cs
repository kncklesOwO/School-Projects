using System.Windows;
using System.IO;
namespace TurnierManager;

public partial class MainWindow : Window
{
  private TournamentManager _tournamentManager = new([], [], []);
  private List<ResultRow> _rows = [];
  public MainWindow() => InitializeComponent();

  private void Window_Loaded(object sender, RoutedEventArgs e)
  {
    cbCompetitions.ItemsSource = _tournamentManager.Competitions;
    cbCompetitions.DisplayMemberPath = "Name";
    lblPlayers.ItemsSource = _tournamentManager.Players;
    dgrResults.ItemsSource = _rows;
  }

  private void CbCompetitions_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
  {
    if (cbCompetitions.SelectedItem == null)
    {
      return;
    }
    var competition = (Competition)cbCompetitions.SelectedItem;

    _rows.Clear();
    foreach (var result in _tournamentManager.Results)
    {
      if (result.CompetitionId == competition.Id)
      {
        var player = _tournamentManager.PlayersByStartNumber[result.PlayerStartNumber];
        _rows.Add(new ResultRow
        {
          PlayerName = player.FullName,
          CompetitionName = competition.Name,
          Points = result.Points
        });
      }
    }
    dgrResults.Items.Refresh();
  }

  private void BtnAdd_Click(object sender, RoutedEventArgs e)
  {
    if (lblPlayers.SelectedItem == null || cbCompetitions.SelectedItem == null)
    {
      MessageBox.Show("Bitte Spieler und Bewerb auswählen!");
      return;
    }
    if (!int.TryParse(txtAdd.Text, out int points))
    {
      MessageBox.Show("Bitte gültigen Wert eingeben!");
      return;
    }
    var selectedPlayer = (Player)lblPlayers.SelectedItem;
    var competition = (Competition)cbCompetitions.SelectedItem;

    bool found = false;
    foreach (var result in _tournamentManager.Results)
    {
      if (result.PlayerStartNumber == selectedPlayer.StartNumber && result.CompetitionId == competition.Id)
      {
        result.Points += points;
        found = true;
      }
    }
    if (!found)
    {
      MessageBox.Show("Spieler hat in diesem Bewerb noch kein Result!");
      return;
    }

    foreach (var row in _rows)
    {
      if (row.PlayerName == selectedPlayer.FullName)
      {
        row.Points += points;
      }
    }
    dgrResults.Items.Refresh();
  }

  private void Button_Click(object sender, RoutedEventArgs e)
  {
    List<string> lines = ["PlayerStartNumber;CompetitionId;Points"];
    foreach (var result in _tournamentManager.Results)
    {
      lines.Add(result.ToString());
    }
    File.WriteAllLines(@"csv\results.csv", lines);
  }
}
