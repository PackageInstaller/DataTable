using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class RandomHelper
{
	public static Vector3 RandomInsideCircularRingPolar(float minRadius, float maxRadius, float minAngle = 0f, float maxAngle = 360f)
	{
		float num = UnityEngine.Random.Range(minRadius, maxRadius);
		float f = UnityEngine.Random.Range(minAngle, maxAngle) * (MathF.PI / 180f);
		return new Vector3(Mathf.Sin(f) * num, 0f, Mathf.Cos(f) * num);
	}

	public static int RandomIndexWithCumWeights(List<float> cumWeights, float totalWeight)
	{
		if (totalWeight == 0f)
		{
			return -1;
		}
		float num = UnityEngine.Random.Range(0f, totalWeight);
		int i = 0;
		int num2 = -1;
		for (; i < cumWeights.Count; i++)
		{
			float num3 = cumWeights.get_Item(i);
			if (num3 > num)
			{
				return i;
			}
			if (num2 < 0 && num3 == num)
			{
				num2 = i;
			}
		}
		if (num != 0f)
		{
			return num2;
		}
		return -1;
	}
}
