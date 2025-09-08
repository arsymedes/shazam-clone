namespace ShazamClone.Services;

using FFMpegCore;
using NWaves.Audio;
using NWaves.Signals;
using NWaves.Windows;
using NWaves.Transforms;
using NWaves.Filters.Butterworth;
using NWaves.Operations;

using ShazamClone.Constants;

using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.Panels;

public class SpectogramService
{
    public static List<float[]> CreateSpectogram(string fileName)
    {
        WaveFile waveFile;
        using (var stream = new FileStream("classic.wav", FileMode.Open))
        {
            waveFile = new WaveFile(stream);
        }
        LowPassFilter lowPassFilter = new LowPassFilter(0.25, 2);

        DiscreteSignal rawSignal = waveFile[Channels.Average];
        DiscreteSignal filteredSignal = lowPassFilter.ApplyTo(rawSignal);
        DiscreteSignal resampledSignal = Operation.Resample(filteredSignal, Constants.DownSamplingRate);

        Stft stft = new Stft(Constants.WindowSize, Constants.WindowSize, WindowType.Hamming);
        List<float[]> spectrogram = stft.Spectrogram(resampledSignal);

        return spectrogram;
    }

    private static void CreateWavFile(string fileName)
    {
        FFMpegArguments
            .FromFileInput(fileName)
            .OutputToFile("temp.wav", true, options => options
                .WithAudioCodec("pcm_s16le")
                .WithAudioSamplingRate(Constants.RawSamplingRate)
                .WithCustomArgument($"-ac 1")
            )
            .ProcessSynchronously();
    }

    public static void CreateSpectogramPlot(List<float[]> spectrogram)
    {
        // Convert List<float[]> into double[,] for heatmap
        int rows = spectrogram.Count;
        int cols = spectrogram[0].Length;

        double[,] data = new double[cols, rows];
        for (int f = 0; f < cols; f++)
        {
            for (int t = 0; t < rows; t++)
            {
                data[f, t] = 10 * Math.Log10(Math.Abs(spectrogram[t][f]) + 1e-15);
            }
        }

        Plot myPlot = new();
        myPlot.Title("Spectrogram of Yoasobi's Idol");

        Heatmap heatmap = myPlot.Add.Heatmap(data);
        heatmap.Colormap = new ScottPlot.Colormaps.Inferno();
        heatmap.FlipVertically = true;

        myPlot.Axes.Bottom.Label.Text = "Time Slice";
        myPlot.Axes.Left.Label.Text = "Frequency Bin";

        ColorBar colorbar = myPlot.Add.ColorBar(heatmap);
        colorbar.Label = "Magnitude (dB)";

        myPlot.SavePng("demo.png", 800, 300);
    }
}

