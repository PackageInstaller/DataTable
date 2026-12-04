using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class TimeScaleManager : Singleton<TimeScaleManager>
{
	private class TimeScaleInfo : IReusableClass
	{
		public int guid;

		public int priority;

		public float value;

		public uint MaxStore => 64u;

		public void OnReset()
		{
			guid = 0;
			priority = 0;
			value = 0f;
		}
	}

	private const int MaxScaleNum = 64;

	private List<TimeScaleInfo> scale = new List<TimeScaleInfo>(64);

	private int guidIndex;

	private TimeScaleManager()
	{
	}

	public int AddTimeScale(float scaleValue, ETimeScaleType priority = ETimeScaleType.Lowest)
	{
		TimeScaleInfo timeScaleInfo = ClassPool<TimeScaleInfo>.Get();
		timeScaleInfo.guid = ++guidIndex;
		timeScaleInfo.priority = (int)priority;
		timeScaleInfo.value = scaleValue;
		scale.Add(timeScaleInfo);
		Refresh();
		return timeScaleInfo.guid;
	}

	public void RemoveTimeScale(int guid)
	{
		for (int i = 0; i < scale.Count; i++)
		{
			TimeScaleInfo timeScaleInfo = scale.get_Item(i);
			if (timeScaleInfo.guid == guid)
			{
				scale.RemoveAt(i);
				ClassPool<TimeScaleInfo>.Put(timeScaleInfo);
				break;
			}
		}
		Refresh();
	}

	public float Refresh()
	{
		float num = 1f;
		if (scale.Count > 0)
		{
			float num2 = 1f;
			float num3 = 1f;
			bool flag = false;
			int num4 = -1;
			for (int i = 0; i < scale.Count; i++)
			{
				TimeScaleInfo timeScaleInfo = scale.get_Item(scale.Count - i - 1);
				if (timeScaleInfo.value > num2)
				{
					num2 = timeScaleInfo.value;
				}
				if (timeScaleInfo.value < num3)
				{
					num3 = timeScaleInfo.value;
				}
				if (timeScaleInfo.priority > num4)
				{
					num4 = timeScaleInfo.priority;
					flag = timeScaleInfo.value > 1f;
				}
			}
			num = (flag ? num2 : num3);
		}
		Time.timeScale = num;
		return num;
	}
}
