using System;

namespace IQIGame.Onigao.GamePlay;

public static class ShareLevelMathUtil
{
	public static float PlummetCurve(float x, int xRange, float minResult, float maxResult, float dropRateFactor = 0.3f)
	{
		if (x >= (float)xRange)
		{
			return minResult;
		}
		float num = (float)xRange * dropRateFactor;
		float num2 = (float)Math.Exp((0f - x) / num);
		float num3 = 1f - x / (float)xRange;
		return (maxResult - minResult) * num3 * num2 + minResult;
	}
}
