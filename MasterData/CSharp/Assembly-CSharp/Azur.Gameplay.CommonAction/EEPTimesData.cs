using System;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class EEPTimesData
{
	public EEPTimesMode timesMode = EEPTimesMode.FixedTimes;

	public int times = 3;

	public int timesMin = 2;

	public int timesMax = 4;

	public bool IsInfinite()
	{
		return timesMode == EEPTimesMode.Infinite;
	}

	public int GetRepeatTimes()
	{
		return timesMode switch
		{
			EEPTimesMode.FixedTimes => times, 
			EEPTimesMode.RandomRange => UnityEngine.Random.Range(timesMin, timesMax + 1), 
			_ => 1, 
		};
	}
}
