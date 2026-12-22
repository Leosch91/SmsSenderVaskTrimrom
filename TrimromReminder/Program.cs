using System.Globalization;

//Testmodus eller ikke
bool dryRun = bool.Parse(Environment.GetEnvironmentVariable("ElksDryRun") ?? "true");

DateTime today = DateTime.Today;

// Dobbeltsjekker at det er mandag
if (today.DayOfWeek != DayOfWeek.Monday)
{
    System.Console.WriteLine("Ikke mandag.");
    return;
}

int week = ISOWeek.GetWeekOfYear(today);
int year = ISOWeek.GetYear(today);

try
{
    //Finn ukens ansvarlige
    string schedulePath = Path.Combine(AppContext.BaseDirectory,"VaskelisteTest.json");

    CleaningSchedule schedule = new CleaningSchedule(schedulePath);
    CleaningAssignment? person = schedule.GetCurrentAssignment();

    if (person == null)
    {
        System.Console.WriteLine("Ingen ansvarlige denne uken.");
        return;
    }

    string? configuredDirectory = Environment.GetEnvironmentVariable("TrimromDirectory");
    string logDirectory = string.IsNullOrWhiteSpace(configuredDirectory) ? Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),"TrimromReminder"): configuredDirectory;
    
    SmsLog smsLog = new SmsLog(Path.Combine(logDirectory, "smslog.json"));

    //Undersøke om sms er sendt
    if (smsLog.HasSent(year, week))
    {
        System.Console.WriteLine("Sms er allerede sendt.");
        return;
    }

    //Hente API-Opplysinger som skal brukes i programmet
    string? username = Environment.GetEnvironmentVariable("ElksUsername");
    string? password = Environment.GetEnvironmentVariable("ElksPassword");

    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
    {
        Console.WriteLine("Mangler API-Opplysninger.");
        Environment.ExitCode = 1;
        return;
    }

    //Lage sms
    string message = $"Hei {person.Navn}, du har ansvar for vasking av trimrommet i blokken denne uken. Mvh Leander";

    using HttpClient client = new HttpClient();

    SmsService smsService = new SmsService(client, username, password);

    // Sende sms forespørsel
    await smsService.SendSmsAsync(person.Mobilnummer, message, dryRun);

    if (!dryRun)
    {
        //registrerer kun ekte godkjente api-kall
        smsLog.MarkAsSent(year, week);
        System.Console.WriteLine($"SMS registrert som sendt for uke {week}/{year}.");
    }
    else
    {
        Console.Error.WriteLine($"Test vellykket for uke {week}/{year}.");

    }

}

catch (Exception ex)
{
    System.Console.WriteLine($"Feil: {ex.Message}");
    Environment.ExitCode = 1;
}

