using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.PlayerModule;

public class CommonTimeLuaManger
{
	public static ulong GetStartTime(int timeId)
	{
		AzurWorld.CommonTimeManager.TryGetStartTime(timeId, out var startTime);
		return startTime;
	}

	public static ulong GetEndTime(int timeId)
	{
		AzurWorld.CommonTimeManager.TryGetEndTime(timeId, out var endTime);
		return endTime;
	}

	public static bool IsTimeLimitOnline(int timeId, double time)
	{
		return AzurWorld.CommonTimeManager.IsTimeLimitOnline(timeId, time);
	}
}
