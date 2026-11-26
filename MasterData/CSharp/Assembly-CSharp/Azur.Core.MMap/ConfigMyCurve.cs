using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigMyCurve : IAzurConfig
{
	private int _pointerOffset;

	public MyFloat Length
	{
		get
		{
			if (keys.Count > 0)
			{
				return keys[keys.Count - 1].time;
			}
			return 0;
		}
	}

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 8;

	public Hash128Key fingerprint => new Hash128Key(17065639790531231440uL, 16470418696676104489uL);

	public ConfigArray<MyCurveKeyframe> keys => AzurConfigReadHelper.ReadArray<MyCurveKeyframe>(_pointerOffset, 0);

	public MyCurve.WrapMode warpMode => (MyCurve.WrapMode)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public MyCurve ToMyCurve()
	{
		return ConfigConvertPool.Instance.ToMyCurve(this);
	}

	public MyCurve ConvertToMyCurve()
	{
		return new MyCurve
		{
			keys = keys.AsList(),
			warpMode = warpMode
		};
	}

	public AnimationCurve ChangeToAnimationCurve()
	{
		return ConfigConvertPool.Instance.ToAnimationCurve(this);
	}

	public AnimationCurve ConvertToAnimationCurve()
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
		animationCurve.postWrapMode = WrapMode.Once;
		return animationCurve;
	}

	public MyFloat Evaluate(MyFloat time)
	{
		int count = keys.Count;
		switch (count)
		{
		case 0:
			return MyFloat.Zero;
		case 1:
			return keys[0].value;
		default:
		{
			int num = Length;
			if (time >= num)
			{
				switch (warpMode)
				{
				case MyCurve.WrapMode.Once:
					return keys[0].value;
				case MyCurve.WrapMode.Loop:
				{
					MyFloat time2 = time % num;
					return EvaluateInternal(time2);
				}
				default:
					return keys[count - 1].value;
				}
			}
			if (time < num)
			{
				return EvaluateInternal(time);
			}
			return keys[0].value;
		}
		}
	}

	private MyFloat EvaluateInternal(MyFloat time)
	{
		FindIndexForSampling(time, out var lhs, out var rhs);
		MyCurveKeyframe myCurveKeyframe = keys[lhs];
		MyCurveKeyframe myCurveKeyframe2 = keys[rhs];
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
			if (keys[i].time <= time && keys[i + 1].time >= time)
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

	public static bool operator ==(ConfigMyCurve a, ConfigMyCurve b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigMyCurve a, ConfigMyCurve b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigMyCurve? a, ConfigMyCurve? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigMyCurve? a, ConfigMyCurve? b)
	{
		return !(a == b);
	}
}
