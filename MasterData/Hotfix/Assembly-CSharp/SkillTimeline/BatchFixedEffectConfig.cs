using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public class BatchFixedEffectConfig
{
	[Min(2f)]
	[SerializeField]
	private int spawnCount = 2;

	[SerializeField]
	private int singleEffectDuration = 60;

	[SerializeField]
	private IntervalType intervalType;

	[SerializeField]
	private int fixedInterval = 30;

	[SerializeField]
	private int[] specifiedIntervals = new int[1] { 30 };

	public int SpawnCount => spawnCount;

	public int SingleEffectDuration => singleEffectDuration;

	public IntervalType IntervalType => intervalType;

	public int FixedInterval => fixedInterval;

	public int[] SpecifiedIntervals => specifiedIntervals;

	private void MENHDCMMINI()
	{
		if (!LKDPOLJICGJ() || spawnCount <= 0)
		{
			return;
		}
		int num = spawnCount - 1;
		if (num < 0)
		{
			num = 0;
		}
		int[] array = new int[num];
		for (int i = 0; i < num; i++)
		{
			if (i < specifiedIntervals.Length)
			{
				array[i] = specifiedIntervals[i];
			}
			else
			{
				array[i] = 30;
			}
		}
		specifiedIntervals = array;
	}

	public int[] CJCHJFKINPP()
	{
		int[] array = new int[spawnCount - 1];
		if (intervalType == IntervalType.Fixed)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = fixedInterval;
			}
		}
		else if (intervalType == IntervalType.Specified)
		{
			for (int j = 0; j < array.Length; j++)
			{
				if (j < specifiedIntervals.Length)
				{
					array[j] = specifiedIntervals[j];
				}
				else
				{
					array[j] = specifiedIntervals[specifiedIntervals.Length - 1];
				}
			}
		}
		return array;
	}

	private bool KKJOBHNDEJK()
	{
		return intervalType == IntervalType.Fixed;
	}

	private bool LKDPOLJICGJ()
	{
		return intervalType == IntervalType.Specified;
	}

	public double IFLHMKCLFLB(double GAOCHIINDPA)
	{
		double num = 0.0;
		num += (double)singleEffectDuration / GAOCHIINDPA;
		if (spawnCount > 1)
		{
			if (intervalType == IntervalType.Fixed)
			{
				num += (double)((spawnCount - 1) * fixedInterval) / GAOCHIINDPA;
			}
			else if (intervalType == IntervalType.Specified)
			{
				for (int i = 0; i < Math.Min(spawnCount - 1, specifiedIntervals.Length); i++)
				{
					num += (double)specifiedIntervals[i] / GAOCHIINDPA;
				}
			}
		}
		return num;
	}

	public static int GHMPPJJFJON(int JFDBEBMJNEE, int[] IPHDFDKENFM)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		_ = 2.4188972E-24f;
		if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)(/*Error near IL_000a: Stack underflow*/ / checked((long)/*Error near IL_0009: Stack underflow*/)) < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ == /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ >= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0014: Handle with invalid row number.*/;
	}
}
