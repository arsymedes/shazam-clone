namespace ShazamClone.Models.Requests;

public class UploadSongRequest
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public IFormFile File { get; set; }
}