using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MyCurve
{
	public enum WrapMode
	{
		Once,
		Loop,
		ClampForever
	}

	public List<MyCurveKeyframe> keys = new List<MyCurveKeyframe>();

	private MyFloat length;

	public WrapMode warpMode;

	private static MyCurve m_liner;

	private static MyCurve m_easeInOutSine;

	public MyFloat Length
	{
		get
		{
			if (length == 0 && keys.Count > 0)
			{
				length = keys.get_Item(keys.Count - 1).time;
			}
			return length;
		}
	}

	public static MyCurve liner
	{
		get
		{
			if (m_liner == null)
			{
				m_liner = new MyCurve
				{
					warpMode = WrapMode.Once,
					keys = new List<MyCurveKeyframe>(2)
					{
						new MyCurveKeyframe(MyFloat.Zero, MyFloat.Zero, MyFloat.One, MyFloat.One),
						new MyCurveKeyframe(MyFloat.One, MyFloat.One, MyFloat.One, MyFloat.One)
					}
				};
			}
			return m_liner;
		}
	}

	public static MyCurve easeInOutSine
	{
		get
		{
			if (m_easeInOutSine == null)
			{
				m_easeInOutSine = new MyCurve
				{
					warpMode = WrapMode.Once,
					keys = new List<MyCurveKeyframe>(2)
					{
						new MyCurveKeyframe(MyFloat.Zero, MyFloat.Zero, MyFloat.Zero, MyFloat.Zero),
						new MyCurveKeyframe(MyFloat.One, MyFloat.One, MyFloat.Zero, MyFloat.Zero)
					}
				};
			}
			return m_easeInOutSine;
		}
	}

	public MyFloat Evaluate(MyFloat time)
	{
		if (keys.Count == 0)
		{
			return MyFloat.Zero;
		}
		if (keys.Count == 1)
		{
			return keys.get_Item(0).value;
		}
		if (time >= Length)
		{
			switch (warpMode)
			{
			case WrapMode.Once:
				return keys.get_Item(0).value;
			case WrapMode.Loop:
			{
				MyFloat time2 = time % length;
				return EvaluateInternal(time2);
			}
			default:
				return keys.get_Item(keys.Count - 1).value;
			}
		}
		if (time < length)
		{
			return EvaluateInternal(time);
		}
		return keys.get_Item(0).value;
	}

	private MyFloat EvaluateInternal(MyFloat time)
	{
		FindIndexForSampling(time, out var lhs, out var rhs);
		MyCurveKeyframe myCurveKeyframe = keys.get_Item(lhs);
		MyCurveKeyframe myCurveKeyframe2 = keys.get_Item(rhs);
		MyFloat myFloat = myCurveKeyframe2.time - myCurveKeyframe.time;
		MyFloat t;
		MyFloat m;
		MyFloat m2;
		if (myFloat != MyFloat.Zero)
		{
			t = (time - myCurveKeyframe.time) / myFloat;
			m = myCurveKeyframe.outSlope * myFloat;
			m2 = myCurveKeyframe2.inSlope * myFloat;
		}
		else
		{
			t = MyFloat.Zero;
			m = MyFloat.Zero;
			m2 = MyFloat.Zero;
		}
		return HermiteInterpolate(t, myCurveKeyframe.value, m, m2, myCurveKeyframe2.value);
	}

	private void FindIndexForSampling(MyFloat time, out int lhs, out int rhs)
	{
		for (int i = 0; i < keys.Count - 1; i++)
		{
			if (keys.get_Item(i).time <= time && keys.get_Item(i + 1).time >= time)
			{
				lhs = i;
				rhs = i + 1;
				return;
			}
		}
		lhs = (rhs = 0);
	}

	private MyFloat HermiteInterpolate(MyFloat t, MyFloat p0, MyFloat m0, MyFloat m1, MyFloat p1)
	{
		MyFloat myFloat = t * t;
		MyFloat myFloat2 = myFloat * t;
		MyFloat myFloat3 = new MyFloat(2) * myFloat2 - new MyFloat(3) * myFloat + new MyFloat(1);
		MyFloat myFloat4 = myFloat2 - new MyFloat(2) * myFloat + t;
		MyFloat myFloat5 = myFloat2 - myFloat;
		MyFloat myFloat6 = new MyFloat(-2) * myFloat2 + new MyFloat(3) * myFloat;
		return myFloat3 * p0 + myFloat4 * m0 + myFloat5 * m1 + myFloat6 * p1;
	}

	private void HandleSteppedCurve(ref MyCurveKeyframe lhs, ref MyCurveKeyframe rhs, ref MyFloat value)
	{
		if (lhs.outSlope == MyFloat.PositiveInfinity || lhs.outSlope == MyFloat.NegativeInfinity || rhs.inSlope == MyFloat.PositiveInfinity || rhs.inSlope == MyFloat.NegativeInfinity)
		{
			value = lhs.value;
		}
	}

	public AnimationCurve ChangeToAnimationCurve()
	{
		AnimationCurve animationCurve = new AnimationCurve();
		foreach (MyCurveKeyframe key in keys)
		{
			animationCurve.AddKey(new Keyframe
			{
				time = key.time,
				value = key.value,
				inTangent = key.inSlope,
				outTangent = key.outSlope
			});
		}
		animationCurve.postWrapMode = UnityEngine.WrapMode.Once;
		return animationCurve;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < keys.Count; i++)
		{
			stringBuilder.Append(keys.get_Item(i).time.ToFloat()).Append("#").Append(keys.get_Item(i).value.ToFloat())
				.Append("#")
				.Append(keys.get_Item(i).inSlope.ToFloat())
				.Append("#")
				.Append(keys.get_Item(i).outSlope.ToFloat())
				.Append("#");
			stringBuilder.Append("|");
		}
		stringBuilder.Append((int)warpMode);
		return stringBuilder.ToString();
	}

	[Obsolete("Use TaskCurveData for serialization/deserialization instead.")]
	public static MyCurve Load(string str)
	{
		MyCurve myCurve = new MyCurve();
		if (!string.IsNullOrEmpty(str))
		{
			string[] array = str.Split(new char[1] { '|' });
			if (array.Length > 1)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					string[] array2 = array[i].Split(new char[1] { '#' });
					MyCurveKeyframe item = new MyCurveKeyframe
					{
						time = float.Parse(array2[0]).ToFloat(),
						value = float.Parse(array2[1]).ToFloat(),
						inSlope = float.Parse(array2[2]).ToFloat(),
						outSlope = float.Parse(array2[3]).ToFloat()
					};
					myCurve.keys.Add(item);
				}
			}
			if (myCurve.keys.Count > 0)
			{
				myCurve.length = myCurve.keys.get_Item(myCurve.keys.Count - 1).time;
			}
			myCurve.warpMode = (WrapMode)int.Parse(array[^1]);
		}
		return myCurve;
	}

	public static string SerializeCurve(AnimationCurve curve)
	{
		return Generate(curve).ToString();
	}

	public static MyCurve Generate(AnimationCurve unityCurve)
	{
		if (unityCurve == null)
		{
			return null;
		}
		MyCurve myCurve = new MyCurve();
		if (unityCurve.keys.Length != 0)
		{
			Keyframe[] array = unityCurve.keys;
			for (int i = 0; i < array.Length; i++)
			{
				MyCurveKeyframe item = ConvertFrameKey(array[i]);
				myCurve.keys.Add(item);
			}
		}
		switch (unityCurve.postWrapMode)
		{
		case UnityEngine.WrapMode.Once:
		case UnityEngine.WrapMode.ClampForever:
			myCurve.warpMode = WrapMode.ClampForever;
			break;
		case UnityEngine.WrapMode.Loop:
			myCurve.warpMode = WrapMode.Loop;
			break;
		default:
			myCurve.warpMode = WrapMode.Once;
			break;
		}
		return myCurve;
	}

	public static MyCurveKeyframe ConvertFrameKey(Keyframe unityKey)
	{
		return new MyCurveKeyframe
		{
			time = new MyFloat(unityKey.time),
			value = new MyFloat(unityKey.value),
			inSlope = new MyFloat(unityKey.inTangent),
			outSlope = new MyFloat(unityKey.outTangent)
		};
	}
}
