using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public static class WorldDirectionUtil
{
	private const int WorldDirectionCount = 4;

	private const int MaxWorldDirectionAngle = 45;

	private static readonly LVector2[] WorldDirectionVectors = CreateWorldDirectionVectors();

	private static readonly LFloat WorldDirectionCosLimit = CreateWorldDirectionCosLimit();

	public static EWorldDirection GetDirectionByDirection(LVector2 direction)
	{
		if (direction == LVector2.zero)
		{
			return EWorldDirection.None;
		}
		LVector2 normalized = direction.normalized;
		for (int i = 0; i < WorldDirectionVectors.Length; i++)
		{
			if (LVector2.Dot(WorldDirectionVectors[i], normalized) >= WorldDirectionCosLimit)
			{
				return (EWorldDirection)(1 << i);
			}
		}
		return EWorldDirection.None;
	}

	public static LVector2[] CreateWorldDirectionVectors()
	{
		LVector2[] array = new LVector2[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = LVector2.up.Rotate((-90 * i).ToLFloat()).normalized;
		}
		return array;
	}

	public static LFloat CreateWorldDirectionCosLimit()
	{
		int num = 45;
		if (num > 45)
		{
			num = 45;
		}
		else if (num < 0)
		{
			num = 0;
		}
		return LMath.Cos(num.ToLFloat() * LMath.Deg2Rad);
	}
}
