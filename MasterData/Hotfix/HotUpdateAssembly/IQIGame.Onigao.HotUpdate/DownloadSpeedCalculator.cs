using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.HotUpdate;

public class DownloadSpeedCalculator : IDisposable
{
	private ulong TotalBytes;

	private ulong LastTotalBytes;

	private double CurrentSpeed;

	private DateTime LastUpdateTime;

	private Queue<(DateTime time, ulong bytes)> SpeedSamples;

	private (DateTime time, ulong bytes) _newestSample;

	private readonly int _sampleWindowSeconds;

	private ulong _totalBytesAllDownloaders;

	private ulong _lastTotalBytesAllDownloaders;

	private double _totalSpeed;

	public DownloadSpeedCalculator(int sampleWindowSeconds = 5)
	{
		_sampleWindowSeconds = sampleWindowSeconds;
		SpeedSamples = new Queue<(DateTime, ulong)>();
	}

	public void ReportDownloadProgress(ulong bytesReceived)
	{
		TotalBytes += bytesReceived;
		LastUpdateTime = DateTime.Now;
		_newestSample = (time: DateTime.Now, bytes: TotalBytes);
		SpeedSamples.Enqueue(_newestSample);
		DateTime dateTime = DateTime.Now.AddSeconds(-_sampleWindowSeconds);
		while (SpeedSamples.Count > 0 && SpeedSamples.Peek().Item1 < dateTime)
		{
			SpeedSamples.Dequeue();
		}
		_totalBytesAllDownloaders += bytesReceived;
	}

	public double GetTotalDownloadSpeed()
	{
		return _totalSpeed;
	}

	public void Clear()
	{
		_totalBytesAllDownloaders = 0uL;
		_lastTotalBytesAllDownloaders = 0uL;
		_totalSpeed = 0.0;
	}

	public void CalculateSpeeds()
	{
		_totalSpeed = 0.0;
		DateTime dateTime = DateTime.Now.AddSeconds(-_sampleWindowSeconds);
		while (SpeedSamples.Count > 0 && SpeedSamples.Peek().Item1 < dateTime)
		{
			SpeedSamples.Dequeue();
		}
		double num = 0.0;
		if (SpeedSamples.Count >= 2)
		{
			(DateTime, ulong) tuple = SpeedSamples.Peek();
			(DateTime time, ulong bytes) newestSample = _newestSample;
			double totalSeconds = (newestSample.time - tuple.Item1).TotalSeconds;
			ulong num2 = newestSample.bytes - tuple.Item2;
			if (totalSeconds > 0.0)
			{
				num = (double)num2 / totalSeconds;
			}
		}
		CurrentSpeed = num;
		LastTotalBytes = TotalBytes;
		_totalSpeed += num;
		_lastTotalBytesAllDownloaders = _totalBytesAllDownloaders;
	}

	public void Dispose()
	{
	}
}
