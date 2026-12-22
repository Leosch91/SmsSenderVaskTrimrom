using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

public class SmsLog
{

    private readonly string _filePath;
    private readonly HashSet<string> _sentWeeks;

    public SmsLog(string filePath)
    {
        _filePath = filePath;

        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);
            _sentWeeks = JsonSerializer.Deserialize<HashSet<string>>(json) ?? new HashSet<string>();
        }
        else
        {
            _sentWeeks = new HashSet<string>();
        }
    }

    // Kontrollerer om sms er sendt
    public bool HasSent(int year, int week)
    {
        string key = $"{year}-W{week:D2}";
        return _sentWeeks.Contains(key);
    }

    // Registrerer som sendt

    public void MarkAsSent(int year, int week)
    {
        string key = $"{year}-W{week:D2}";

        if (_sentWeeks.Contains(key))
            return;

        var updated = new HashSet<string>(_sentWeeks);
        updated.Add(key);

        string directory = Path.GetDirectoryName(_filePath) ?? ".";

        Directory.CreateDirectory(directory);

        string tempPath = _filePath + ".tmp";

        string json = JsonSerializer.Serialize(updated.OrderBy(x => x),new JsonSerializerOptions{WriteIndented = true});

        //Midlertidig fil
        File.WriteAllText(tempPath, json);

        //Erstatte loggfilen med oppdatert
        File.Move(tempPath, _filePath, overwrite: true);

        _sentWeeks.Add(key);
    }

}