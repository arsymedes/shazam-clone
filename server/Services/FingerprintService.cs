namespace ShazamClone.Services;

using System.Collections.Immutable;
using ScottPlot;
using ScottPlot.Plottables;
using Constants;

public class FingerprintService
{
    private static readonly ImmutableList<(int lower, int upper)> bands = [(0, 10), (10, 20), (20, 40), (40, 80), (80, 160), (160, 512)];

    public static Dictionary<uint, List<(Guid songId, int anchorTime)>> CreateFingerprint(List<float[]> spectrogram, Guid songId)
    {
        List<(int time, int bin)> peaks = GetPeaks(spectrogram);
        CreatePeaksPlot(peaks);

        Dictionary<uint, List<(Guid songId, int anchorTime)>> fingerprint = new Dictionary<uint, List<(Guid songId, int anchorTime)>> { };
        foreach (((int anchorTime, int anchorBin), int i) in peaks.Select((peak, i) => (peak, i)))
        {
            Console.WriteLine($"{anchorTime} {anchorBin} {i}");
            for (int j = i + Constants.AnchorDistance; j < peaks.Count && j < i + Constants.AnchorDistance + Constants.TargetZoneSize; j++)
            {
                (int targetTime, int targetBin) = peaks[j];
                uint address = CreateAddress(anchorBin, anchorTime, targetBin, targetTime);
                Console.WriteLine($"{anchorBin} {anchorTime} {targetBin} {targetTime} {address}");
                fingerprint.TryAdd(address, new());
                fingerprint[address].Add((songId, anchorTime));
            }
        }

        return fingerprint;

    }

    public static List<(int time, int bin)> GetPeaks(List<float[]> spectrogram)
    {
        // Get all maximum frequency bin for each band in every time slice
        List<List<(float maxMagnitude, int maxBin)>> maxPoints = new List<List<(float maxMagnitude, int maxBin)>> { };

        foreach (float[] bins in spectrogram)
        {
            List<(float maxMagnitude, int maxBin)> maxMagAndBins = new List<(float maxMagnitude, int maxBin)> { };

            foreach ((int lower, int upper) in bands)
            {
                float[] band = bins[lower..upper];
                (float maxMagnitude, int maxBin) = band.Select((mag, i) => (mag, i)).Max(); // Get max magnitude with its index

                maxMagAndBins.Add((maxMagnitude, lower + maxBin));
            }

            maxPoints.Add(maxMagAndBins);
        }

        // Get only the magnitude that's above the whole song average
        List<float> averageOfEachBand = Enumerable.Range(0, bands.Count)
            .Select(i => maxPoints.Average(slice => slice[i].maxMagnitude))
            .ToList();

        // Select the peaks
        List<(int time, int bin)> peaks = maxPoints
            .SelectMany((magAndBins, time) =>
                magAndBins.Select((magAndBin, index) => (time, magAndBin, index)))
            .Where(item => item.magAndBin.maxMagnitude > averageOfEachBand[item.index])
            .Select(item => (item.time, item.magAndBin.maxBin))
            .ToList();

        return peaks;
    }

    private static uint CreateAddress(int anchorBin, int anchorTime, int targetBin, int targetTime)
    {
        int timeDifference = targetTime - anchorTime;
        uint address = (uint)anchorBin << 23 | (uint)targetBin << 14 | (uint)timeDifference;

        return address;
    }

    public static void CreatePeaksPlot(List<(int time, int bin)> peaks)
    {
        Plot myPlot = new();
        myPlot.Title("Spectrogram of Yoasobi's Idol");

        Scatter scatter = myPlot.Add.ScatterPoints(peaks.Select(p => p.time).ToArray(), peaks.Select(p => Math.Log10(p.bin)).ToArray());

        myPlot.Axes.Bottom.Label.Text = "Time Slice";
        myPlot.Axes.Left.Label.Text = "Frequency Bin";
        myPlot.Axes.SetLimitsY(-1, 3);

        myPlot.SavePng("peaks.png", 800, 300);
    }
}

