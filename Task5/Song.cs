namespace Task5;

public class Song
{
    // Properties for Title and DurationSeconds
    public string Title { get; set; }
    public int DurationSeconds { get; set; }

    public Song(string title, int durationSeconds)
    {
        Title = title;
        DurationSeconds = durationSeconds;
    }
    // Method to format duration as mm:ss
    public string FormatDuration()
    {
        int minutes = DurationSeconds / 60;
        int seconds = DurationSeconds % 60;
        return $"{minutes}:{seconds:D2}";
    }
}
