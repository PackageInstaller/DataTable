using UnityEngine;

namespace AzurEngine.Profiler.Perf;

public static class PerfBootstrap
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void Reset()
	{
		PerfTagRegistry.DisableRecordingAll();
		PerfTagRegistry.Clear();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		PerfTags.Initialize();
	}
}
