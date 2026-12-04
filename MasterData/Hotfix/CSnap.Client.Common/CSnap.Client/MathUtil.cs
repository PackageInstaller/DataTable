using UnityEngine;

namespace CSnap.Client;

public static class MathUtil
{
	public const float kLogNegligibleResidual = -4.6051702f;

	public const float Epsilon = 0.0001f;

	public static Quaternion Lerp(Quaternion fromValue, Quaternion toValue, float lerpTime, float deltaTime)
	{
		if (deltaTime < 0.0001f)
		{
			return fromValue;
		}
		if (lerpTime < 0.0001f)
		{
			return toValue;
		}
		float num = 4.6051702f / lerpTime;
		float t = 1f - Mathf.Exp((0f - num) * deltaTime);
		return Quaternion.Lerp(fromValue, toValue, t);
	}

	public static Vector3 Lerp(Vector3 fromValue, Vector3 toValue, float lerpTime, float deltaTime)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < 3; i++)
		{
			zero.set_Item(i, Lerp(fromValue.get_Item(i), toValue.get_Item(i), lerpTime, deltaTime));
		}
		return zero;
	}

	public static float Lerp(float fromValue, float toValue, float lerpTime, float deltaTime)
	{
		if (deltaTime < 0.0001f)
		{
			return fromValue;
		}
		if (lerpTime < 0.0001f)
		{
			return toValue;
		}
		float num = 4.6051702f / lerpTime;
		float t = 1f - Mathf.Exp((0f - num) * deltaTime);
		return Mathf.Lerp(fromValue, toValue, t);
	}
}
