namespace WorkshopsRegistration;
public class Registration
{
  //student name, selected Workshop, participation type, time slot, materials option, and total price.
  public required string StudentName { get; set; }
  public required Workshop SelectedWorkshop { get; set; }
  public required string ParticipationType { get; set; }
  public required string TimeSlot { get; set; }
  public required bool MaterialsOption { get; set; }
  public required double TotalPrice { get; set; }

  public override string ToString() => base.ToString();
}
