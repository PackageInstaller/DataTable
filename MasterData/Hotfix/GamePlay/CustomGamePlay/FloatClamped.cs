using UnityEngine;

namespace CustomGamePlay;

public struct FloatClamped
{
	private float _value;

	public float MaxFloat;

	public float MinFloat;

	public float Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = Mathf.Clamp(value, MinFloat, MaxFloat);
		}
	}

	public static implicit operator FloatClamped(float value)
	{
		return new FloatClamped(value);
	}

	public static FloatClamped operator +(FloatClamped self, float addFloat)
	{
		return new FloatClamped(self.Value + addFloat, self.MinFloat, self.MaxFloat);
	}

	public static bool operator >=(FloatClamped self, float value)
	{
		return self.Value >= value;
	}

	public static bool operator <=(FloatClamped self, float value)
	{
		return self.Value <= value;
	}

	public static bool operator >(FloatClamped self, float value)
	{
		return self.Value > value;
	}

	public static bool operator <(FloatClamped self, float value)
	{
		return self.Value < value;
	}

	public float GetPercentToValue(float percent)
	{
		return percent * (MaxFloat - MinFloat) + MinFloat;
	}

	public FloatClamped(float value = 0f, float minFloat = 0f, float maxFloat = float.MaxValue)
	{
		MinFloat = minFloat;
		MaxFloat = maxFloat;
		_value = value;
	}
}
