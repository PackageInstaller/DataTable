using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.Azur;

public static class WorldTimeUtil
{
	public static float NormalizeTimeOfDay(float timeOfDay)
	{
		timeOfDay %= TimeDefine.DAY_TIME_MAX;
		if (timeOfDay < 0f)
		{
			timeOfDay += TimeDefine.DAY_TIME_MAX;
		}
		return timeOfDay;
	}

	public static ETimePeriod FromTimeOfDay(float timeOfDay)
	{
		timeOfDay = NormalizeTimeOfDay(timeOfDay);
		float num = timeOfDay / 100f;
		if (num < 18f)
		{
			if (!(num < 10f))
			{
				if (num < 14f)
				{
					return ETimePeriod.Noon;
				}
				return ETimePeriod.Afternoon;
			}
			if (num >= 6f)
			{
				return ETimePeriod.Morning;
			}
		}
		else if (num < 20f)
		{
			return ETimePeriod.Evening;
		}
		return ETimePeriod.Night;
	}

	public static ETimePeriod NextPeriod(this ETimePeriod period)
	{
		return period switch
		{
			ETimePeriod.Morning => ETimePeriod.Noon, 
			ETimePeriod.Noon => ETimePeriod.Afternoon, 
			ETimePeriod.Afternoon => ETimePeriod.Evening, 
			ETimePeriod.Evening => ETimePeriod.Night, 
			_ => ETimePeriod.Morning, 
		};
	}
}
