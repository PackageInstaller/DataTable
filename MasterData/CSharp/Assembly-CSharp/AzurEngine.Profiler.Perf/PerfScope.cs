using System.Collections.Generic;
using AzurEngine.Profiler.Perf.Sinks;

namespace AzurEngine.Profiler.Perf;

public static class PerfScope
{
	public static readonly Scope Null;

	public static Scope Auto(string name, in Dictionary<string, object> extra = null, double thresholdMs = 0.0, IExternalScopeSink sink = null, bool disablePrint = false)
	{
		return Auto(new PerfTag(name), in extra, thresholdMs, sink, disablePrint);
	}

	public static Scope Auto(PerfTag tag, in Dictionary<string, object> extra = null, double thresholdMs = 0.0, IExternalScopeSink sink = null, bool disablePrint = false)
	{
		if (!ExternalScopeSamplerConfig.Enabled)
		{
			return new Scope(tag, ExternalBackendPerfSampler.Null);
		}
		ExternalBackendPerfSampler externalBackendPerfSampler = new ExternalBackendPerfSampler(tag.name, disablePrint, in extra, thresholdMs, sink ?? ExternalScopeSamplerConfig.Sink);
		return new Scope(tag, externalBackendPerfSampler);
	}
}
