using System;
using System.Diagnostics;

public static class StopwatchTime
{
	private static readonly DateTime _processStartTimeUtc;

	static StopwatchTime()
	{
		_processStartTimeUtc = DateTime.UtcNow - TimeSpan.FromSeconds((double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency);
	}

	public static DateTime ToUtc(long stopwatchTicks)
	{
		double value = (double)stopwatchTicks / (double)Stopwatch.Frequency;
		DateTime processStartTimeUtc = _processStartTimeUtc;
		return processStartTimeUtc.AddSeconds(value);
	}

	public static DateTime ToLocal(long stopwatchTicks)
	{
		return ToUtc(stopwatchTicks).ToLocalTime();
	}
}
