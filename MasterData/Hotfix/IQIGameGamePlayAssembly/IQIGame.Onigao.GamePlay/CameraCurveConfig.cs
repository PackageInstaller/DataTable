using System;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class CameraCurveConfig : ScriptableObject
{
	[Serializable]
	public class AnimationCurveArr
	{
		public AnimationCurve[] value;

		public AnimationCurveArr(int num)
		{
			value = new AnimationCurve[num];
		}
	}

	public const int targetMaxNum = 6;

	public Quaternion rootRotation;

	public AnimationCurveArr pos;

	public AnimationCurveArr rot;

	public AnimationCurve fov;

	public float duration;

	public AnimationCurveArr[] targetPos = new AnimationCurveArr[6];

	public AnimationCurveArr[] targetRot = new AnimationCurveArr[6];

	public static bool TryGetVector3(AnimationCurveArr arr, float time, out Vector3 value)
	{
		AnimationCurve[] value2 = arr.value;
		if (value2 != null && value2.Length >= 3)
		{
			float curveValue = GetCurveValue(value2[0], time);
			float curveValue2 = GetCurveValue(value2[1], time);
			float curveValue3 = GetCurveValue(value2[2], time);
			value = new Vector3(curveValue, curveValue2, curveValue3);
			return value != Vector3.zero;
		}
		value = Vector3.zero;
		return false;
	}

	public static bool TryGetQuaternion(AnimationCurveArr arr, float time, out Quaternion value)
	{
		AnimationCurve[] value2 = arr.value;
		if (value2 != null && value2.Length >= 4)
		{
			float curveValue = GetCurveValue(value2[0], time);
			float curveValue2 = GetCurveValue(value2[1], time);
			float curveValue3 = GetCurveValue(value2[2], time);
			float curveValue4 = GetCurveValue(value2[3], time);
			value = new Quaternion(curveValue, curveValue2, curveValue3, curveValue4);
			if (curveValue == 0f && curveValue2 == 0f && curveValue3 == 0f)
			{
				return curveValue4 != 0f;
			}
			return true;
		}
		if (value2 != null && value2.Length >= 3)
		{
			float curveValue5 = GetCurveValue(value2[0], time);
			float curveValue6 = GetCurveValue(value2[1], time);
			float curveValue7 = GetCurveValue(value2[2], time);
			value = Quaternion.Euler(curveValue5, curveValue6, curveValue7);
			if (curveValue5 == 0f && curveValue6 == 0f)
			{
				return curveValue7 != 0f;
			}
			return true;
		}
		value = Quaternion.identity;
		return false;
	}

	public static float GetCurveValue(AnimationCurve curve, float time)
	{
		return curve.GetValue(time);
	}
}
