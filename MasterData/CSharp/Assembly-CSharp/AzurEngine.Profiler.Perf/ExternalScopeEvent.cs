using System.Collections.Generic;
using System.Diagnostics;

namespace AzurEngine.Profiler.Perf;

public readonly struct ExternalScopeEvent
{
	public readonly string Name;

	public readonly long StartTicks;

	public readonly long EndTicks;

	public readonly int Depth;

	public readonly int ThreadId;

	public readonly long ParentId;

	public readonly long Id;

	public readonly long ParentStartTicks;

	public readonly double ThresholdMs;

	public readonly bool DisablePrint;

	public readonly string ChannelName;

	public readonly IReadOnlyDictionary<string, object> Extra;

	public double DurationMs => (double)(EndTicks - StartTicks) * 1000.0 / (double)Stopwatch.Frequency;

	public ExternalScopeEvent(string name, long start, long end, int depth, int threadId, long parentId, long id, long parentStartTicks, double thresholdMs, bool disablePrint, string channelName, IReadOnlyDictionary<string, object> extra = null)
	{
		Name = name;
		StartTicks = start;
		EndTicks = end;
		Depth = depth;
		ThreadId = threadId;
		ParentId = parentId;
		Id = id;
		ParentStartTicks = parentStartTicks;
		Extra = extra;
		ThresholdMs = thresholdMs;
		DisablePrint = disablePrint;
		ChannelName = channelName;
	}
}
