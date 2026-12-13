namespace Client.Models;

public class AppSettings
{
    public string? DownloadFolder { get; set; }
    public bool DownloadSeparately { get; set; }
    public bool KeepMetadata { get; set; }
    public bool MakeZip { get; set; }
}
