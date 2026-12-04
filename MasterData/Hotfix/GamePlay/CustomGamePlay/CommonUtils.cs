using UnityEngine;

namespace CustomGamePlay;

public static class CommonUtils
{
	public static float GetInitDuration(this AnimationCurve curve)
	{
		if (curve.length < 1)
		{
			return 0f;
		}
		return curve.keys[curve.length - 1].time;
	}

	public static bool IsEnding(this AnimationCurve curve, float currentTime, float curveDuration)
	{
		if (curve.length < 1)
		{
			return true;
		}
		return currentTime >= curveDuration;
	}

	public static Transform FindDeepChildByName(this Transform parent, string name)
	{
		Transform transform = parent.Find(name);
		if (transform != null)
		{
			return transform;
		}
		foreach (Transform item in parent)
		{
			transform = item.FindDeepChildByName(name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
