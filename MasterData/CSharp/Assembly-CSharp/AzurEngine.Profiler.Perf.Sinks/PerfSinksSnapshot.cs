namespace AzurEngine.Profiler.Perf.Sinks;

public readonly struct PerfSinksSnapshot(UnityLogSink log, UnityProfilerSink profiler, ChromeTraceSink trace, IExternalScopeSink root)
{
	public readonly UnityLogSink Log = log;

	public readonly UnityProfilerSink Profiler = profiler;

	public readonly ChromeTraceSink Trace = trace;

	public readonly IExternalScopeSink Root = root;

	public bool IsEmpty
	{
		get
		{
			if (Log == null && Profiler == null && Trace == null)
			{
				return Root == null;
			}
			return false;
		}
	}
}
