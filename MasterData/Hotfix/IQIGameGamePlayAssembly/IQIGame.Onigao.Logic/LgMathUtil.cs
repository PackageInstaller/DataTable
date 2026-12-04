using System;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public static class LgMathUtil
{
	public static int ToIntInRange(long value)
	{
		if (value > int.MaxValue)
		{
			return int.MaxValue;
		}
		if (value < int.MinValue)
		{
			return int.MinValue;
		}
		return (int)value;
	}

	public static bool FastCos(int angleDeg, out float cosValue)
	{
		if (LgMathConst.CosValueMap.TryGetValue(angleDeg, out var value))
		{
			cosValue = value;
			return true;
		}
		LogicLog.LogFatal("逻辑层快速cos计算只支持0-180度中，间隔15度的角度。");
		cosValue = 0f;
		return false;
	}

	public static Vector3Logic RotateOffset(Vector3Logic offset, float rotationY)
	{
		float num = rotationY * MathLogic.Deg2Rad;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		double num4 = (double)offset.x * num2 + (double)offset.z * num3;
		return new Vector3Logic(z: (float)((double)(0f - offset.x) * num3 + (double)offset.z * num2), x: (float)num4, y: offset.y);
	}
}
