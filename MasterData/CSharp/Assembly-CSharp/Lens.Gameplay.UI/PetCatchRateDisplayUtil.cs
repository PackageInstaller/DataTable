using UnityEngine;

namespace Lens.Gameplay.UI;

public static class PetCatchRateDisplayUtil
{
	public static float TruncateRateValue(float value)
	{
		float num = Mathf.Abs(value);
		if (num >= 100f)
		{
			return TruncateTowardZero(value, 1f);
		}
		if (num >= 1f)
		{
			return TruncateTowardZero(value, 10f);
		}
		return TruncateTowardZero(value, 100f);
	}

	public static string FormatRateText(float value)
	{
		float num = TruncateRateValue(value);
		float num2 = Mathf.Abs(num);
		if (num2 >= 100f)
		{
			return $"{num:0}";
		}
		if (num2 >= 1f)
		{
			return $"{num:F1}";
		}
		return $"{num:F2}";
	}

	private static float TruncateTowardZero(float value, float scale)
	{
		if (value >= 0f)
		{
			return Mathf.Floor(value * scale) / scale;
		}
		return Mathf.Ceil(value * scale) / scale;
	}
}
