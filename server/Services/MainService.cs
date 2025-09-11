namespace ShazamClone.Services;

using ShazamClone.Contexts;
using ShazamClone.Models.Entities;
using ShazamClone.Models.Requests;
using ShazamClone.Helpers;

using Microsoft.EntityFrameworkCore;

public class MainService
{
    private readonly DatabaseContext _databaseContext;
    private readonly MatchingService _matchingService;
    public MainService(DatabaseContext databaseContext, MatchingService matchingService)
    {
        _databaseContext = databaseContext;
        _matchingService = matchingService;
    }

    public async Task<Page<SongEntity>> GetSongs(int pageIndex, int pageSize)
    {
        var songs = _databaseContext.SongEntities.OrderBy(s => s.Title);
        return await Page<SongEntity>.CreateAsync(songs, pageIndex, pageSize);
    }

    public async Task<int> ProcessNewSong(UploadSongRequest uploadSongRequest)
    {
        string songTitle = uploadSongRequest.Title;
        string songArtist = uploadSongRequest.Artist;

        SongEntity songEntity = await _databaseContext.SongEntities
            .FirstOrDefaultAsync(s => s.Artist == songArtist && s.Title == songTitle);
        if (songEntity is not null)
        {
            throw new InvalidOperationException($"Song with Title: {songTitle} from Artist: {songArtist} already exists.");
        }

        IFormFile uploadedFile = uploadSongRequest.File;
        FileService.ValidateNewFile(uploadedFile);

        string tempPath = Path.GetTempFileName();
        using (FileStream stream = File.Create(tempPath))
        {
            await uploadedFile.CopyToAsync(stream);
        }

        Guid newSongId = Guid.NewGuid();

        string wavPath = await FileService.CreateWavFile(tempPath);
        List<float[]> spectrogram = SpectogramService.CreateSpectogram(wavPath);
        var fingerprint = FingerprintService.CreateFingerprint(spectrogram, newSongId);

        SongEntity newSongEntity = new SongEntity
        {
            Id = newSongId,
            Title = uploadSongRequest.Title,
            Artist = uploadSongRequest.Artist,
        };
        await _databaseContext.SongEntities.AddAsync(newSongEntity);

        foreach (var item in fingerprint)
        {
            List<CoupleEntity> coupleEntities = item.Value
                .Select(v => new CoupleEntity { SongId = v.songId, AnchorTime = v.anchorTime })
                .ToList();

            FingerprintEntity fingerprintEntity = await _databaseContext.FingerprintEntities
                .Include(f => f.Couples)
                .FirstOrDefaultAsync(f => f.Id == item.Key);
            
            if (fingerprintEntity is not null)
            {
                fingerprintEntity.Couples.AddRange(coupleEntities);
            }
            else
            {
                FingerprintEntity newFingerprintEntity = new FingerprintEntity { Id = item.Key, Couples = coupleEntities };
                await _databaseContext.FingerprintEntities.AddAsync(fingerprintEntity);
            }
        }
        await _databaseContext.SaveChangesAsync();

        return fingerprint.Count;
    }

    public async Task<List<SongEntity>> FindMatches(IFormFile sampleFile)
    {
        FileService.ValidateNewFile(sampleFile);

        string tempPath = Path.GetTempFileName();
        using (FileStream stream = File.Create(tempPath))
        {
            await sampleFile.CopyToAsync(stream);
        }

        string wavPath = await FileService.CreateWavFile(tempPath);
        List<float[]> spectrogram = SpectogramService.CreateSpectogram(wavPath);
        var sampleFingerprint = FingerprintService.CreateFingerprint(spectrogram, Guid.NewGuid());

        List<Guid> matches = await _matchingService.FindMatches(sampleFingerprint);

        List<SongEntity> songEntities = [];
        foreach (Guid songId in matches)
        {
            songEntities.Add(_databaseContext.SongEntities.Find(songId));
        }

        return songEntities;
    }
}
