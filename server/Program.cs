using ShazamClone.Services;


List<float[]> spectrogram = SpectogramService.CreateSpectogram();
List<(int time, int bin)> peaks = FingerprintService.GetPeaks(spectrogram);
FingerprintService.CreatePeaksPlot(peaks);

