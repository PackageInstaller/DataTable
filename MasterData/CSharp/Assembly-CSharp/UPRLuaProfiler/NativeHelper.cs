using UnityEngine.Profiling;

namespace UPRLuaProfiler;

public static class NativeHelper
{
	public static int GetPass()
	{
		return (int)Profiler.GetTotalAllocatedMemoryLong();
	}

	public static float GetBatteryLevel()
	{
		return 100f;
	}
}
