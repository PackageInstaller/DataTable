using System;
using GF2.FixedMath;

public static class GFMath
{
	public static Func<float, float> CeilImp;

	public static Func<float, int> CeilToIntImp;

	public static Func<float, float> FloorImp;

	public static Func<float, int> FloorToIntImp;

	public static Func<float, float> RoundImp;

	public static Func<float, int> RoundToIntImp;

	public static float Ceil(float num)
	{
		return CeilImp(num);
	}

	public static int CeilToInt(float num)
	{
		return CeilToIntImp(num);
	}

	public static int CeilToInt(fix64 num)
	{
		return CeilToIntImp(num.AEGDKGKFIEC());
	}

	public static float Floor(float num)
	{
		return FloorImp(num);
	}

	public static int FloorToInt(float num)
	{
		return FloorToIntImp(num);
	}

	public static float Round(float num)
	{
		return RoundImp(num);
	}

	public static int RoundToInt(float num)
	{
		return RoundToIntImp(num);
	}
}
