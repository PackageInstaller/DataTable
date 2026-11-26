using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Profiling;

namespace AzurEngine.Profiler.Perf;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[IgnoredByDeepProfiler]
public struct Scope : IDisposable
{
	public Scope(PerfTag tag, ExternalBackendPerfSampler externalBackendPerfSampler)
	{
	}

	public void End(Dictionary<string, object> extra)
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
	}
}
