using System.Diagnostics;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.DormProcess;

public static class DormProcessLog
{
	[Conditional("MANJUU_ENABLE_LOG")]
	public static void Log(string txt)
	{
	}

	public static void LogError(string txt)
	{
		MJLog.LogError("[StoryProject]:{0}", txt, ELogModule.DormProcess);
	}

	public static void LogWarning(string txt)
	{
	}
}
