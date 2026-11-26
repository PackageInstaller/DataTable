using System;
using System.Collections.Generic;
using AzurEngine.Profiler.Perf.Config;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Sinks;

public static class PerfRuntime
{
	private static readonly object _lock = new object();

	public static UnityLogSink LogSink { get; private set; }

	public static UnityProfilerSink ProfilerSink { get; private set; }

	public static ChromeTraceSink TraceSink { get; private set; }

	public static IExternalScopeSink RootSink { get; private set; }

	public static event Action<PerfSinksSnapshot> SinksChanged;

	public static PerfSinksSnapshot GetSnapshot()
	{
		lock (_lock)
		{
			return new PerfSinksSnapshot(LogSink, ProfilerSink, TraceSink, RootSink);
		}
	}

	public static void BuildSinksFromConfig(PerfConfig cfg, bool enablePrint = true)
	{
		UnityLogSink unityLogSink = null;
		UnityProfilerSink unityProfilerSink = null;
		ChromeTraceSink chromeTraceSink = null;
		List<IExternalScopeSink> list = new List<IExternalScopeSink>(3);
		if (cfg.enableLog)
		{
			unityLogSink = new UnityLogSink
			{
				ThresholdMs = cfg.unityLogThresholdMs,
				IndentByDepth = true,
				PrintPerEvent = true,
				PrintSummaryOnRootEnd = cfg.autoOutputSummary,
				SummaryRoot = string.Empty,
				MirrorToFileEnabled = cfg.mirrorLogToFile,
				KeepLastTemporalSnapshot = true
			};
			list.Add(unityLogSink);
		}
		if (cfg.enableUnityProfiler)
		{
			unityProfilerSink = new UnityProfilerSink();
			list.Add(unityProfilerSink);
		}
		if (cfg.enableChromeTrace)
		{
			chromeTraceSink = new ChromeTraceSink
			{
				ProcessName = Application.productName,
				AutoSaveOnRootEnd = cfg.autoSaveTrace
			};
			list.Add(chromeTraceSink);
		}
		IExternalScopeSink externalScopeSink = list.Count switch
		{
			0 => null, 
			1 => list.get_Item(0), 
			_ => new ExternalMultiSink(list.ToArray()), 
		};
		lock (_lock)
		{
			ScopeRuntime.Reset();
			ExternalScopeSamplerConfig.Sink = externalScopeSink;
			ExternalScopeSamplerConfig.Enabled = externalScopeSink != null;
			LogSink = unityLogSink;
			ProfilerSink = unityProfilerSink;
			TraceSink = chromeTraceSink;
			RootSink = externalScopeSink;
			SinksChanged?.Invoke(new PerfSinksSnapshot(LogSink, ProfilerSink, TraceSink, RootSink));
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetOnDomainReload()
	{
		lock (_lock)
		{
			LogSink = null;
			ProfilerSink = null;
			TraceSink = null;
			RootSink = null;
		}
	}
}
