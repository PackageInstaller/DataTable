using System;

namespace IQIGame.Rendering;

public static class AdaptiveReflectionResolution
{
	public static float EffectiveRenderScale(float scale)
	{
		if (!Valid(scale))
		{
			return 1f;
		}
		if (!(Math.Abs(1f - scale) < 0.05f))
		{
			return scale;
		}
		return 1f;
	}

	public static int BaseDimension(int pixelDimension, float baseScale)
	{
		if (pixelDimension <= 0)
		{
			return 0;
		}
		float num = (float)pixelDimension * EffectiveRenderScale(baseScale);
		return (int)Math.Max(1.0, Math.Min(2147483647.0, num));
	}

	private static bool Valid(float value)
	{
		if (!float.IsNaN(value) && !float.IsInfinity(value))
		{
			return value > 0f;
		}
		return false;
	}
}
