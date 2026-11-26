using System;
using System.Collections.Generic;
using AzurEngine.Profiler.Perf.Sinks;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Config;

public static class RuntimePerfBootstrap
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		if (false)
		{
			return;
		}
		PerfConfig cfg = PerfConfigIO.LoadOrDefault();
		List<IExternalScopeSink> list = new List<IExternalScopeSink>(3);
		UnityLogSink unityLogSink = null;
		if (cfg.enableLog)
		{
			unityLogSink = new UnityLogSink
			{
				ThresholdMs = 0.0,
				IndentByDepth = true,
				PrintPerEvent = true,
				SummaryRoot = string.Empty,
				MirrorToFileEnabled = cfg.mirrorLogToFile,
				MirrorPathProvider = (cfg.mirrorLogToFile ? ((Func<string>)(() => PathUtil.TextLogPath(cfg.rotateLogPerSession))) : null)
			};
			list.Add(unityLogSink);
		}
		if (cfg.enableUnityProfiler)
		{
			list.Add(new UnityProfilerSink());
		}
		ChromeTraceSink chromeTraceSink = null;
		if (cfg.enableChromeTrace)
		{
			chromeTraceSink = new ChromeTraceSink
			{
				ProcessName = Application.productName,
				AutoSaveOnRootEnd = cfg.autoSaveTrace
			};
			list.Add(chromeTraceSink);
		}
		ExternalScopeSamplerConfig.Sink = list.Count switch
		{
			0 => null, 
			1 => list.get_Item(0), 
			_ => new ExternalMultiSink(list.ToArray()), 
		};
		ExternalScopeSamplerConfig.Enabled = list.Count > 0;
	}
}
