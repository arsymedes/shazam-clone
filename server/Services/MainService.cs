namespace ShazamClone.Services;

using ShazamClone.Contexts;
using ShazamClone.Models.Entities;
using ShazamClone.Models.Requests;
using ShazamClone.Helpers;

public class MainService
{
    private readonly DatabaseContext _databaseContext;
    public MainService(DatabaseContext databaseContext)
    {
        _databaseContext = databaseContext;
    }

    public async Task<Page<SongEntity>> GetSongs(int pageIndex, int pageSize)
    {
        var songs = _databaseContext.SongEntities.OrderBy(s => s.Title);
        return await Page<SongEntity>.CreateAsync(songs, pageIndex, pageSize);
    }

    public async Task<int> ProcessNewSong(UploadSongRequest uploadSongRequest)
    {
        IFormFile uploadedFile = uploadSongRequest.File;
        FileService.ValidateNewFile(uploadedFile);

        string tempPath = Path.GetTempFileName();
        using (FileStream stream = System.IO.File.Create(tempPath))
        {
            await uploadedFile.CopyToAsync(stream);
        }
        Guid newSongId = Guid.NewGuid();
        string wavPath = await FileService.CreateWavFile(tempPath);

        List<float[]> spectrogram = SpectogramService.CreateSpectogram(wavPath);
        Dictionary<uint, List<(Guid songId, int anchorTime)>> fingerprint = FingerprintService.CreateFingerprint(spectrogram, newSongId);

        SongEntity songEntity = new SongEntity
        {
            Id = newSongId,
            Title = uploadSongRequest.Title,
            Artist = uploadSongRequest.Artist,
        };
        await _databaseContext.SongEntities.AddAsync(songEntity);

        List<FingerprintEntity> fingerprintEntities = [];
        foreach (var item in fingerprint)
        {
            List<CoupleEntity> coupleEntities = [];
            foreach ((Guid songId, int anchorTime) in item.Value)
            {
                CoupleEntity coupleEntity = new CoupleEntity { AnchorTime = anchorTime, SongId = songId };
                coupleEntities.Add(coupleEntity);
            }

            FingerprintEntity fingerprintEntity = new FingerprintEntity { Id = item.Key, Couples = coupleEntities };
            fingerprintEntities.Add(fingerprintEntity);
        }
        await _databaseContext.FingerprintEntities.AddRangeAsync(fingerprintEntities);
        
        await _databaseContext.SaveChangesAsync();

        return fingerprint.Count;
    }
}