using System;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Config;

[Serializable]
public class PerfConfig
{
	public static readonly int CurrentVersion = 3;

	public bool enableLog;

	public bool mirrorLogToFile;

	public bool enableUnityProfiler;

	public bool enableChromeTrace;

	public bool autoSaveTrace;

	public bool autoOutputSummary;

	public double unityLogThresholdMs = 500.0;

	public bool rotateLogPerSession;

	public int version = CurrentVersion;

	public PerfConfig DeepClone()
	{
		return JsonUtility.FromJson<PerfConfig>(JsonUtility.ToJson(this));
	}
}
