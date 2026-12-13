using System;
using FixMath.NET;

namespace UtilityTools.Utility;

public class RandomFix64
{
	private const int MBIG = int.MaxValue;

	private const int MSEED = 161803398;

	private int inext;

	private int inextp;

	private int[] SeedArray = new int[56];

	private Fix64 m_seed;

	private Fix64 m_lastResult;

	public RandomFix64()
	{
		SetSeed(Fix64.Zero);
	}

	public RandomFix64(Fix64 _1)
	{
		SetSeed(_1);
	}

	public void SetSeed(Fix64 _1)
	{
		m_seed = _1;
		int num = (int)(long)((_1 == Fix64.MinValue) ? Fix64.MaxValue : Fix64.Abs(_1));
		int num2 = 161803398 - num;
		SeedArray[55] = num2;
		int num3 = 1;
		for (int i = 1; i < 55; i++)
		{
			int num4 = 21 * i % 55;
			SeedArray[num4] = num3;
			num3 = num2 - num3;
			if (num3 < 0)
			{
				num3 += int.MaxValue;
			}
			num2 = SeedArray[num4];
		}
		for (int j = 1; j < 5; j++)
		{
			for (int k = 1; k < 56; k++)
			{
				SeedArray[k] -= SeedArray[1 + (k + 30) % 55];
				if (SeedArray[k] < 0)
				{
					SeedArray[k] += int.MaxValue;
				}
			}
		}
		inext = 0;
		inextp = 21;
	}

	private Fix64 Sample()
	{
		return InternalSample() * (Fix64)1.0 / (Fix64)2147483647L;
	}

	private Fix64 InternalSample()
	{
		int num = inext;
		int num2 = inextp;
		if (++num >= 56)
		{
			num = 1;
		}
		if (++num2 >= 56)
		{
			num2 = 1;
		}
		int num3 = SeedArray[num] - SeedArray[num2];
		if (num3 == int.MaxValue)
		{
			num3--;
		}
		if (num3 < 0)
		{
			num3 += int.MaxValue;
		}
		SeedArray[num] = num3;
		inext = num;
		inextp = num2;
		m_lastResult = new Fix64(num3);
		return m_lastResult;
	}

	public Fix64 Next()
	{
		return Next(Fix64.Zero, Fix64.MaxValue);
	}

	public int NextInt()
	{
		return (int)(long)Next();
	}

	public Fix64 Next(Fix64 _1, Fix64 _1)
	{
		if (_1 > _1)
		{
			throw new ArgumentOutOfRangeException("minValue");
		}
		Fix64 fix = _1 - _1;
		if (fix > (Fix64)2147483647L)
		{
			fix = (Fix64)2147483647L;
		}
		return Sample() * fix + _1;
	}

	public int Next(int _1, int _1)
	{
		return (int)(long)Next((Fix64)_1, (Fix64)_1);
	}

	public Fix64 Next(Fix64 _1)
	{
		if (_1 < Fix64.Zero)
		{
			throw new ArgumentOutOfRangeException("maxValue");
		}
		return Sample() * _1;
	}

	public Fix64 GetLastResult()
	{
		return m_lastResult;
	}

	public int Next(int _1)
	{
		if ((Fix64)_1 < Fix64.Zero)
		{
			throw new ArgumentOutOfRangeException("maxValue");
		}
		return (int)(long)(Sample() * (Fix64)_1);
	}

	public override string ToString()
	{
		return $"seed:{m_seed} lastResult:{m_lastResult}";
	}
}
