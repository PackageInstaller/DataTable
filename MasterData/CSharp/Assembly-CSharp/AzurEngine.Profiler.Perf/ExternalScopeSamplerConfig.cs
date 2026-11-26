using AzurEngine.Profiler.Perf.Sinks;

namespace AzurEngine.Profiler.Perf;

public static class ExternalScopeSamplerConfig
{
	public static volatile bool Enabled;

	public static IExternalScopeSink Sink;
}
