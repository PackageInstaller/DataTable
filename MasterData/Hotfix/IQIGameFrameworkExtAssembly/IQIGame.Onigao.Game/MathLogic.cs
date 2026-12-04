using System;

namespace IQIGame.Onigao.Game;

public static class MathLogic
{
	public static readonly float Deg2Rad = (float)Math.PI / 180f;

	public static readonly float Rad2Deg = 57.29578f;

	public static float Lerp(float a, float b, float t)
	{
		return a + (b - a) * Clamp01(t);
	}

	public static float InverseLerp(float a, float b, float value)
	{
		if (a != b)
		{
			return Clamp01((value - a) / (b - a));
		}
		return 0f;
	}

	public static float Clamp01(float value)
	{
		if (value < 0f)
		{
			return 0f;
		}
		if (value > 1f)
		{
			return 1f;
		}
		return value;
	}

	public static float Cos(float radAngle)
	{
		return (float)Math.Cos(radAngle);
	}

	public static float Sin(float radAngle)
	{
		return (float)Math.Sin(radAngle);
	}

	public static float Sqrt(float v)
	{
		return (float)Math.Sqrt(v);
	}
}
