namespace CIN.cerely_North_Pole.Services;

// Holds the letter between the Photo Studio and the Letter page (kept per visitor, in memory).
public class LetterState
{
    public string CharacterFile { get; set; } = "";
    public string CharacterName { get; set; } = "";
    public double FaceX { get; set; }
    public double FaceY { get; set; }
    public double FaceSize { get; set; }
    public string? Photo { get; set; }
    public int Zoom { get; set; } = 100;
    public int MoveX { get; set; }
    public int MoveY { get; set; }
    public string To { get; set; } = "";
    public string Message { get; set; } = "";
    public string From { get; set; } = "";
    public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
}