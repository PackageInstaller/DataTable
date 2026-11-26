using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EffectAutoPlayProbe
{
	public static bool Enabled = false;

	public static bool LogNonUnitySpeed = false;

	private static long s_writes;

	private static long s_zeroSpeedWithLogic;

	private static long s_nonUnityWrites;

	private static float s_minSpeed = float.MaxValue;

	private static float s_maxSpeed = float.MinValue;

	private static string s_lastNonUnityEffect;

	public static void Record(string effectName, float speed, float logicDeltaTime)
	{
		if (!Enabled)
		{
			return;
		}
		s_writes++;
		if (speed < s_minSpeed)
		{
			s_minSpeed = speed;
		}
		if (speed > s_maxSpeed)
		{
			s_maxSpeed = speed;
		}
		if (speed <= 0f && logicDeltaTime > 0f)
		{
			s_zeroSpeedWithLogic++;
			MJLog.LogError("[EffectAutoPlayProbe] zeroSpeedWithLogic effect={0} logicDt={1:F4} writes={2}", effectName, logicDeltaTime, s_writes, ELogModule.Effect);
		}
		if (speed < 0.99f || speed > 1.01f)
		{
			s_nonUnityWrites++;
			s_lastNonUnityEffect = effectName;
			if (LogNonUnitySpeed && (s_nonUnityWrites == 1 || s_nonUnityWrites % 120 == 0L))
			{
				MJLog.LogError("[EffectAutoPlayProbe] nonUnitySpeed effect={0} speed={1:F3} logicDt={2:F4} nonUnityWrites={3}/{4} speedRange[{5:F3}~{6:F3}] zeroSpeedWithLogic={7}", effectName, speed, logicDeltaTime, s_nonUnityWrites, s_writes, (s_minSpeed == float.MaxValue) ? 0f : s_minSpeed, (s_maxSpeed == float.MinValue) ? 0f : s_maxSpeed, s_zeroSpeedWithLogic, ELogModule.Effect);
			}
		}
	}

	public static void Reset()
	{
		s_writes = 0L;
		s_zeroSpeedWithLogic = 0L;
		s_nonUnityWrites = 0L;
		s_minSpeed = float.MaxValue;
		s_maxSpeed = float.MinValue;
		s_lastNonUnityEffect = null;
	}

	public static string Dump()
	{
		return string.Format("[EffectAutoPlayProbe] writes={0} speedRange[{1:F3}~{2:F3}] zeroSpeedWithLogic={3} nonUnityWrites={4} lastNonUnityEffect={5}", s_writes, (s_minSpeed == float.MaxValue) ? 0f : s_minSpeed, (s_maxSpeed == float.MinValue) ? 0f : s_maxSpeed, s_zeroSpeedWithLogic, s_nonUnityWrites, s_lastNonUnityEffect ?? "-");
	}
}
