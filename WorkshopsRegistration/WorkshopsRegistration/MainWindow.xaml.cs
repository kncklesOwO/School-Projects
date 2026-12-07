using System.IO;
using System.Windows;
namespace WorkshopsRegistration;

public partial class MainWindow : Window
{
  private readonly List<Workshop> _workshops = [];
  private Workshop _selectedWorkshop;
  private List<Registration> _registrations = [];
  private string _timeSlot = "Morning";
  private string _participationType = "Standard";
  private bool _materialsOption = false;
  public MainWindow() => InitializeComponent();
  private void Window_Loaded(object sender, RoutedEventArgs e)
  {
    dgrWorkshops.CanUserAddRows = false;
    dgrRegistrations.CanUserAddRows = false;
    string[] lines = File.ReadAllLines(@"csv\156a_workshops.csv");
    for (int i = 1; i < lines.Length; i++)
    {
      _workshops.Add(Workshop.Parse(lines[i]));
    }
    dgrWorkshops.ItemsSource = _workshops;
    dgrRegistrations.ItemsSource = _registrations;

    cmbWorkshops.ItemsSource = _workshops;
    cmbWorkshops.DisplayMemberPath = "Title";
  }

  private void CmbWorkshops_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
  {
    if (cmbWorkshops.SelectedItem == null)
    {
      return;
    }
    _selectedWorkshop = (Workshop)cmbWorkshops.SelectedItem;
    lblCategory.Content = _selectedWorkshop.Category;
    lblDuration.Content = $"{_selectedWorkshop.DurationMinutes} min";
    lblPrice.Content = $"{_selectedWorkshop.Price} €";
    UpdateOverview();
  }

  private void TxtboxStudentName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    => btnRegisterStudent.IsEnabled = txtboxStudentName.Text.Length > 1;

  private void BtnRegisterStudent_Click(object sender, RoutedEventArgs e)
  {
    if (cmbWorkshops.SelectedItem == null)
    {
      MessageBox.Show("No Workshop selected!");
      return;
    }
    if (txtboxStudentName.Text.Length <= 1)
    {
      MessageBox.Show("No Name written");
      return;
    }
    if (_selectedWorkshop.RemainingCapacity <= 0)
    {
      MessageBox.Show($"{_selectedWorkshop.Title} is full!");
      return;
    }

    int totalPrice = _selectedWorkshop.Price;
    if (_participationType == "Premium")
    {
      totalPrice += 5;
    }
    if (_materialsOption)
    {
      totalPrice += 3;
    }

    _registrations.Add(new Registration
    {
      StudentName = txtboxStudentName.Text,
      SelectedWorkshop = _selectedWorkshop,
      ParticipationType = _participationType,
      TimeSlot = _timeSlot,
      MaterialsOption = _materialsOption,
      TotalPrice = totalPrice,
    });
    _selectedWorkshop.RemainingCapacity--;
    txtboxStudentName.Text = "";
    UpdateOverview();
  }

  private void BtnRemoveRegistration_Click(object sender, RoutedEventArgs e)
  {
    if (dgrRegistrations.SelectedItem == null)
    {
      MessageBox.Show("No Registration selected!");
      return;
    }
    Registration registration = (Registration)dgrRegistrations.SelectedItem;
    registration.SelectedWorkshop.RemainingCapacity++;
    _registrations.Remove(registration);
    UpdateOverview();
  }

  private void UpdateOverview()
  {
    dgrWorkshops.Items.Refresh();
    dgrRegistrations.Items.Refresh();
    lblRemaining.Content = _selectedWorkshop.RemainingCapacity;

    lstStudents.Items.Clear();
    double totalRevenue = 0;
    foreach (Registration registration in _registrations)
    {
      totalRevenue += registration.TotalPrice;
      if (registration.SelectedWorkshop == _selectedWorkshop)
      {
        lstStudents.Items.Add(registration.StudentName);
      }
    }
    lblTotalRegistrations.Content = $"Total registrations: {_registrations.Count}";
    lblTotalRevenue.Content = $"Total revenue: {totalRevenue} €";
  }

  private void RbtnParticipationTypeStandard_Checked(object sender, RoutedEventArgs e) => _participationType = "Standard";

  private void RbtnParticipationTypePremium_Checked(object sender, RoutedEventArgs e) => _participationType = "Premium";

  private void ChkPrintedMaterials_Checked(object sender, RoutedEventArgs e) => _materialsOption = true;

  private void ChkPrintedMaterials_Unchecked(object sender, RoutedEventArgs e) => _materialsOption = false;

  private void RbtnTimeSlotMorning_Checked(object sender, RoutedEventArgs e) => _timeSlot = "Morning";

  private void RbtnTimeSlotAfternoon_Checked(object sender, RoutedEventArgs e) => _timeSlot = "Afternoon";
}
