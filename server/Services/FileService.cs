namespace ShazamClone.Services;

using FFMpegCore;
using ShazamClone.Constants;

public class FileService
{
    private static readonly List<string> permittedExtensions = [".mp3", ".webm", ".wav"];
    private const int fileSizeLimit = 10485760;

    public static void ValidateNewFile(IFormFile file)
    {
        string ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (string.IsNullOrEmpty(ext) || !permittedExtensions.Contains(ext))
        {
            throw new NotSupportedException($"This file extension is not supported. Supported extensions are {String.Join(", ", permittedExtensions)}");
        }

        if (file.Length > fileSizeLimit)
        {
            throw new InvalidOperationException("The file is too large. Max upload is 10MB");
        }
    }

    public static async Task<string> CreateWavFile(string filePath)
    {
        string newPath = Path.ChangeExtension(filePath, ".wav");

        await FFMpegArguments
            .FromFileInput(filePath)
            .OutputToFile(newPath, true, options => options
                .WithAudioCodec("pcm_s16le")
                .WithAudioSamplingRate(Constants.RawSamplingRate)
                .WithCustomArgument($"-ac 1")
            )
            .ProcessAsynchronously();

        return newPath;
    }
}
