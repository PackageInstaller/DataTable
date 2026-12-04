using Animancer;
using UnityEngine;

namespace CSnap.Client;

public static class GPUAnimExtensions
{
	public static (int lowerIndex, int upperIndex, float lowerWeight) CalculateWeights(this MixerTransition2D mixer, Vector2 parameter)
	{
		int num = 0;
		int item = 1;
		float num2 = float.MaxValue;
		float num3 = float.MaxValue;
		for (int i = 0; i < mixer.Thresholds.Length; i++)
		{
			float num4 = Vector2.Distance(mixer.Thresholds[i], parameter);
			if (num4 < num2)
			{
				item = num;
				num3 = num2;
				num = i;
				num2 = num4;
			}
			else if (num4 < num3)
			{
				item = i;
				num3 = num4;
			}
		}
		float num5 = num2 + num3;
		float num6 = 1f - num2 / num5;
		float num7 = 1f - num3 / num5;
		float num8 = num6 + num7;
		num6 /= num8;
		num7 /= num8;
		return (lowerIndex: num, upperIndex: item, lowerWeight: num6);
	}

	public static (int lowerIndex, int upperIndex, float lowerWeight, float upperWeight) CalculateWeights(this LinearMixerTransition mixer, float parameter)
	{
		float[] thresholds = mixer.Thresholds;
		if (thresholds.Length == 0)
		{
			return (lowerIndex: -1, upperIndex: -1, lowerWeight: 0f, upperWeight: 0f);
		}
		if (parameter <= thresholds[0])
		{
			return (lowerIndex: 0, upperIndex: 0, lowerWeight: 1f, upperWeight: 0f);
		}
		if (parameter >= thresholds[thresholds.Length - 1])
		{
			return (lowerIndex: thresholds.Length - 1, upperIndex: thresholds.Length - 1, lowerWeight: 0f, upperWeight: 1f);
		}
		int num = 0;
		int i;
		for (i = 1; i < thresholds.Length && parameter > thresholds[i]; i++)
		{
			num++;
		}
		float num2 = thresholds[num];
		float num3 = thresholds[i] - num2;
		float num4 = (parameter - num2) / num3;
		float item = 1f - num4;
		return (lowerIndex: num, upperIndex: i, lowerWeight: item, upperWeight: num4);
	}
}
