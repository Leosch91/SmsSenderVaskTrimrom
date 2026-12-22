using System.Globalization;
using System.Text.Json;

public class CleaningSchedule
{
    private readonly List<CleaningAssignment> _assignments;

    public CleaningSchedule(string filePath)
    {
        string json = File.ReadAllText(filePath);
        
        _assignments = 
            JsonSerializer.Deserialize<List<CleaningAssignment>>(json) ?? new List<CleaningAssignment>();
    }

    //Finne personen
    public CleaningAssignment? GetCurrentAssignment()
    {
        DateTime today = DateTime.Today;

        int week = ISOWeek.GetWeekOfYear(today);
        int year = ISOWeek.GetYear(today);

        return _assignments.FirstOrDefault(person => person.Uke == week && person.Ar == year);
    }
}