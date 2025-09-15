namespace ShazamClone.Services;

using ShazamClone.Constants;
using ShazamClone.Contexts;
using ShazamClone.Models.Entities;

using Microsoft.EntityFrameworkCore;
public class MatchingService
{
    private readonly DatabaseContext _databaseContext;
    public MatchingService(DatabaseContext databaseContext)
    {
        _databaseContext = databaseContext;
    }

    public async Task<List<Guid>> FindMatches(Dictionary<uint, List<(Guid songId, int sampleTime)>> sampleFingerprint)
    {
        List<uint> sampleAddresses = sampleFingerprint.Keys.ToList();

        List<FingerprintEntity> matchedFingerprints = await _databaseContext.FingerprintEntities
            .Where(f => sampleAddresses.Contains(f.Id))
            .Include(f => f.Couples)
            .ToListAsync();

        Dictionary<Guid, Dictionary<int, List<uint>>> targetZones = []; // SongId -> AnchorTime -> [Address, ...]
        foreach ((uint address, CoupleEntity couple) in matchedFingerprints.SelectMany(f => f.Couples.Select(c => (f.Id, c))))
        {
            Guid songId = couple.SongId;
            int anchorTime = couple.AnchorTime;

            targetZones.TryAdd(songId, []);
            targetZones[songId].TryAdd(anchorTime, []);
            targetZones[songId][anchorTime].Add(address);
        }

        Dictionary<Guid, Dictionary<int, List<uint>>> filteredTargetZones = []; // SongId -> AnchorTime -> Count
        foreach ((Guid songId, int anchorTime, int count) in targetZones.SelectMany(outer => outer.Value.Select(inner => (outer.Key, inner.Key, inner.Value.Count))))
        {
            if (count >= Constants.TargetZoneSize)
            {
                filteredTargetZones.TryAdd(songId, []);
                filteredTargetZones[songId][anchorTime] = targetZones[songId][anchorTime];
            }
        }

        Dictionary<Guid, Dictionary<uint, List<int>>> timings = []; // SongId -> Address -> [anchorTime, ...]
        foreach ((Guid songId, int anchorTime, uint address) in filteredTargetZones.SelectMany(outer => outer.Value.SelectMany(inner => inner.Value.Select(a => (outer.Key, inner.Key, a)))))
        {
            if (filteredTargetZones[songId].Keys.Count < 10) { continue; }

            timings.TryAdd(songId, []);
            timings[songId].TryAdd(address, []);
            timings[songId][address].Add(anchorTime);
        }

        Dictionary<Guid, Dictionary<int, int>> deltaCounts = []; // SongId -> Delta -> Count
        foreach (Guid songId in timings.Keys)
        {
            deltaCounts.Add(songId, []);
            foreach ((uint address, _, int sampleTime) in sampleFingerprint.SelectMany(f => f.Value.Select(v => (f.Key, v.songId, v.sampleTime))))
            {
                foreach (int anchorTime in timings[songId].GetValueOrDefault(address, []))
                {
                    int delta = anchorTime - sampleTime;
                    deltaCounts[songId][delta] = deltaCounts[songId].GetValueOrDefault(delta, 0) + 1;
                }
            }
        }
        

        List<(Guid songId, int delta)> matches = [];
        foreach (var item in deltaCounts)
        {
            Guid songId = item.Key;
            int maxDelta = item.Value.MaxBy(d => d.Value).Key;

            matches.Add((songId, maxDelta));
        }

        return matches.OrderByDescending(m => m.delta).Select(m => m.songId).Take(10).ToList();
    }
}