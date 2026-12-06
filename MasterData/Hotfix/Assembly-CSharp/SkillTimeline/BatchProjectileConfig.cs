using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public class BatchProjectileConfig
{
	[SerializeField]
	[Min(2f)]
	private int spawnCount = 2;

	[SerializeField]
	private IntervalType intervalType;

	[SerializeField]
	private int fixedInterval = 30;

	[SerializeField]
	private int[] specifiedIntervals = new int[1] { 30 };

	public int SpawnCount => spawnCount;

	public IntervalType IntervalType => intervalType;

	public int FixedInterval => fixedInterval;

	public int[] SpecifiedIntervals => specifiedIntervals;

	private bool KKJOBHNDEJK()
	{
		return intervalType == IntervalType.Fixed;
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

	private bool LKDPOLJICGJ()
	{
		return intervalType == IntervalType.Specified;
	}

	public int[] CJCHJFKINPP()
	{
		int[] array = new int[SpawnCount - 1];
		if (IntervalType == IntervalType.Fixed)
		{
			int num = FixedInterval;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = num;
			}
		}
		else if (IntervalType == IntervalType.Specified)
		{
			int[] array2 = SpecifiedIntervals;
			for (int j = 0; j < array.Length; j++)
			{
				if (j < array2.Length)
				{
					array[j] = array2[j];
				}
				else
				{
					array[j] = array2[array2.Length - 1];
				}
			}
		}
		return array;
	}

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
}
