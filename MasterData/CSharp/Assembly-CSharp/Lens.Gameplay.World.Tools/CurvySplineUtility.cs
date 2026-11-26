using System;
using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class CurvySplineUtility
{
	public static float ClampTF(float tf, CurvyClamping clamping)
	{
		return clamping switch
		{
			CurvyClamping.Loop => Mathf.Repeat(tf, 1f), 
			CurvyClamping.PingPong => Mathf.PingPong(tf, 1f), 
			CurvyClamping.Clamp => Mathf.Clamp01(tf), 
			_ => throw new InvalidEnumArgumentException(), 
		};
	}

	public static float ClampDistance(float distance, CurvyClamping clamping, float length)
	{
		if (length == 0f)
		{
			return 0f;
		}
		return clamping switch
		{
			CurvyClamping.Loop => Mathf.Repeat(distance, length), 
			CurvyClamping.PingPong => Mathf.PingPong(distance, length), 
			CurvyClamping.Clamp => Mathf.Clamp(distance, 0f, length), 
			_ => throw new InvalidEnumArgumentException(), 
		};
	}

	public static Vector3 SnapPrecision(Vector3 value, int decimals)
	{
		value.x = SnapPrecision(value.x, decimals);
		value.y = SnapPrecision(value.y, decimals);
		value.z = SnapPrecision(value.z, decimals);
		return value;
	}

	public static float SnapPrecision(float value, int decimals)
	{
		if (decimals < 0)
		{
			return value;
		}
		return (float)Math.Round(value, decimals);
	}

	public static int InterpolationSearch(float[] array, int elementsCount, float x)
	{
		int num = 0;
		int i = elementsCount - 1;
		while (num <= i && array[num] <= x && x <= array[i])
		{
			if (num == i)
			{
				if (array[num] != x)
				{
					break;
				}
				return num;
			}
			int num2 = num + (int)((float)(i - num) / (array[i] - array[num]) * (x - array[num]));
			if (array[num2] == x)
			{
				return num2;
			}
			if (array[num2] < x)
			{
				num = num2 + 1;
			}
			else
			{
				i = num2 - 1;
			}
		}
		if (num > i)
		{
			int num3 = i;
			int num4 = num;
			num = num3;
			i = num4;
		}
		if (x <= array[num])
		{
			while (num >= 0)
			{
				if (array[num] <= x)
				{
					return num;
				}
				num--;
			}
			return 0;
		}
		if (array[i] < x)
		{
			for (; i < elementsCount; i++)
			{
				if (x < array[i])
				{
					return i - 1;
				}
			}
			return elementsCount - 1;
		}
		return -1;
	}
}
