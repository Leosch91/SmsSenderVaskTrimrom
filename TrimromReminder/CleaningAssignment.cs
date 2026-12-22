using System.Text.Json.Serialization;

public class CleaningAssignment
{
      [JsonPropertyName("navn")]
    public string Navn { get; set; } = "";

    [JsonPropertyName("leilighetsnummer")]
    public string Leilighetsnummer { get; set; } = "";

    [JsonPropertyName("uke")]
    public int Uke { get; set; }

    [JsonPropertyName("år")]
    public int Ar { get; set; }

    [JsonPropertyName("mobilnummer")]
    public string Mobilnummer { get; set; } = "";
}