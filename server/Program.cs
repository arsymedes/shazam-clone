using ShazamClone.Services;


List<float[]> spectrogram = SpectogramService.CreateSpectogram("sample.webm");
Dictionary<uint, List<(Guid songId, int anchorTime)>> fingerprint = FingerprintService.CreateFingerprint(spectrogram, Guid.NewGuid());

int i = 0;
foreach ((uint address, List<(Guid songId, int anchorTime)> couples) in fingerprint)
{
    foreach ((Guid songId, int anchorTime) in couples)
    {
        Console.WriteLine($"Address: {address}, Song ID: {songId}, Anchor Time: {anchorTime}");
        i++;
    }
}
Console.WriteLine(i);
