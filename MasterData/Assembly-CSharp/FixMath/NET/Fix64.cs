using System;
using System.IO;

namespace FixMath.NET;

public struct Fix64 : IEquatable<Fix64>, IComparable<Fix64>
{
	private readonly long m_rawValue;

	public static readonly decimal Precision = (decimal)new Fix64(1L);

	public static readonly Fix64 MaxValue = new Fix64(long.MaxValue);

	public static readonly Fix64 MinValue = new Fix64(long.MinValue);

	public static readonly Fix64 One = new Fix64(4294967296L);

	public static readonly Fix64 Zero = default;

	public static readonly Fix64 Pi = new Fix64(13493037704L);

	public static readonly Fix64 PiOver2 = new Fix64(6746518852L);

	public static readonly Fix64 PiTimes2 = new Fix64(26986075409L);

	public static readonly Fix64 PiInv = (Fix64)0.3183098861837906715377675267m;

	public static readonly Fix64 PiOver2Inv = (Fix64)0.6366197723675813430755350535m;

	private static readonly Fix64 LutInterval = (Fix64)205886L / PiOver2;

	private const long MAX_VALUE = long.MaxValue;

	private const long MIN_VALUE = long.MinValue;

	private const int NUM_BITS = 64;

	private const int FRACTIONAL_PLACES = 32;

	private const long ONE = 4294967296L;

	private const long PI_TIMES_2 = 26986075409L;

	private const long PI = 13493037704L;

	private const long PI_OVER_2 = 6746518852L;

	private const int LUT_SIZE = 205887;

	public long RawValue => m_rawValue;

	public static int Sign(Fix64 _1)
	{
		if (_1.m_rawValue >= 0)
		{
			if (_1.m_rawValue <= 0)
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public static Fix64 Abs(Fix64 _1)
	{
		if (_1.m_rawValue == long.MinValue)
		{
			return MaxValue;
		}
		long num = _1.m_rawValue >> 63;
		return new Fix64((_1.m_rawValue + num) ^ num);
	}

	public static Fix64 FastAbs(Fix64 _1)
	{
		long num = _1.m_rawValue >> 63;
		return new Fix64((_1.m_rawValue + num) ^ num);
	}

	public static Fix64 Floor(Fix64 _1)
	{
		return new Fix64(_1.m_rawValue & -4294967296L);
	}

	public static Fix64 Ceiling(Fix64 _1)
	{
		if ((_1.m_rawValue & 0xFFFFFFFFu) == 0)
		{
			return _1;
		}
		return Floor(_1) + One;
	}

	public static Fix64 Round(Fix64 _1)
	{
		long num = _1.m_rawValue & 0xFFFFFFFFu;
		Fix64 fix = Floor(_1);
		if (num < 2147483648u)
		{
			return fix;
		}
		if (num > 2147483648u)
		{
			return fix + One;
		}
		if ((fix.m_rawValue & 0x100000000L) != 0L)
		{
			return fix + One;
		}
		return fix;
	}

	public static Fix64 Max(Fix64 _1, Fix64 _1)
	{
		if (!(_1 > _1))
		{
			return _1;
		}
		return _1;
	}

	public static Fix64 Min(Fix64 _1, Fix64 _1)
	{
		if (!(_1 > _1))
		{
			return _1;
		}
		return _1;
	}

	public static Fix64 operator +(Fix64 _1, Fix64 _1)
	{
		long rawValue = _1.m_rawValue;
		long rawValue2 = _1.m_rawValue;
		long num = rawValue + rawValue2;
		if ((~(rawValue ^ rawValue2) & (rawValue ^ num) & long.MinValue) != 0L)
		{
			num = ((rawValue > 0) ? long.MaxValue : long.MinValue);
		}
		return new Fix64(num);
	}

	public static Fix64 FastAdd(Fix64 _1, Fix64 _1)
	{
		return new Fix64(_1.m_rawValue + _1.m_rawValue);
	}

	public static Fix64 operator -(Fix64 _1, Fix64 _1)
	{
		long rawValue = _1.m_rawValue;
		long rawValue2 = _1.m_rawValue;
		long num = rawValue - rawValue2;
		if (((rawValue ^ rawValue2) & (rawValue ^ num) & long.MinValue) != 0L)
		{
			num = ((rawValue < 0) ? long.MinValue : long.MaxValue);
		}
		return new Fix64(num);
	}

	public static Fix64 FastSub(Fix64 _1, Fix64 _1)
	{
		return new Fix64(_1.m_rawValue - _1.m_rawValue);
	}

	private static long AddOverflowHelper(long _1, long _1, ref bool _1)
	{
		long num = _1 + _1;
		_1 |= ((_1 ^ _1 ^ num) & long.MinValue) != 0;
		return num;
	}

	public static Fix64 operator *(Fix64 _1, Fix64 _1)
	{
		long rawValue = _1.m_rawValue;
		long rawValue2 = _1.m_rawValue;
		long num = rawValue & 0xFFFFFFFFu;
		long num2 = rawValue >> 32;
		ulong num3 = (ulong)(rawValue2 & 0xFFFFFFFFu);
		long num4 = rawValue2 >> 32;
		ulong num5 = (ulong)num * num3;
		long num6 = num * num4;
		long num7 = num2 * (long)num3;
		long num8 = num2 * num4;
		ulong num9 = num5 >> 32;
		long num10 = num6;
		long num11 = num7;
		long num12 = num8 << 32;
		bool _2 = false;
		long num13 = AddOverflowHelper((long)num9, num10, ref _2);
		num13 = AddOverflowHelper(num13, num11, ref _2);
		num13 = AddOverflowHelper(num13, num12, ref _2);
		bool flag = ((rawValue ^ rawValue2) & long.MinValue) == 0;
		if (flag)
		{
			if (num13 < 0 || (_2 && rawValue > 0))
			{
				return MaxValue;
			}
		}
		else if (num13 > 0)
		{
			return MinValue;
		}
		long num14 = num8 >> 32;
		if (num14 != 0L && num14 != -1)
		{
			if (!flag)
			{
				return MinValue;
			}
			return MaxValue;
		}
		if (!flag)
		{
			long num15;
			long num16;
			if (rawValue > rawValue2)
			{
				num15 = rawValue;
				num16 = rawValue2;
			}
			else
			{
				num15 = rawValue2;
				num16 = rawValue;
			}
			if (num13 > num16 && num16 < -4294967296L && num15 > 4294967296L)
			{
				return MinValue;
			}
		}
		return new Fix64(num13);
	}

	public static Fix64 FastMul(Fix64 _1, Fix64 _1)
	{
		long rawValue = _1.m_rawValue;
		long rawValue2 = _1.m_rawValue;
		ulong num = (ulong)(rawValue & 0xFFFFFFFFu);
		long num2 = rawValue >> 32;
		ulong num3 = (ulong)(rawValue2 & 0xFFFFFFFFu);
		long num4 = rawValue2 >> 32;
		ulong num5 = num * num3;
		long num6 = (long)num * num4;
		long num7 = num2 * (long)num3;
		long num8 = num2 * num4;
		ulong num9 = num5 >> 32;
		long num10 = num6;
		long num11 = num7;
		long num12 = num8 << 32;
		return new Fix64((long)num9 + num10 + num11 + num12);
	}

	private static int CountLeadingZeroes(ulong _1)
	{
		int num = 0;
		while ((_1 & 0xF000000000000000uL) == 0L)
		{
			num += 4;
			_1 <<= 4;
		}
		while ((_1 & 0x8000000000000000uL) == 0L)
		{
			num++;
			_1 <<= 1;
		}
		return num;
	}

	public static Fix64 operator /(Fix64 _1, Fix64 _1)
	{
		long rawValue = _1.m_rawValue;
		long rawValue2 = _1.m_rawValue;
		if (rawValue2 == 0L)
		{
			throw new DivideByZeroException();
		}
		ulong num = (ulong)((rawValue >= 0) ? rawValue : (-rawValue));
		ulong num2 = (ulong)((rawValue2 >= 0) ? rawValue2 : (-rawValue2));
		ulong num3 = 0uL;
		int num4 = 33;
		while ((num2 & 0xF) == 0L && num4 >= 4)
		{
			num2 >>= 4;
			num4 -= 4;
		}
		while (num != 0L && num4 >= 0)
		{
			int num5 = CountLeadingZeroes(num);
			if (num5 > num4)
			{
				num5 = num4;
			}
			num <<= num5;
			num4 -= num5;
			ulong num6 = num / num2;
			num %= num2;
			num3 += num6 << num4;
			if ((num6 & ~(ulong.MaxValue >> num4)) != 0L)
			{
				if (((rawValue ^ rawValue2) & long.MinValue) != 0L)
				{
					return MinValue;
				}
				return MaxValue;
			}
			num <<= 1;
			num4--;
		}
		num3++;
		long num7 = (long)(num3 >> 1);
		if (((rawValue ^ rawValue2) & long.MinValue) != 0L)
		{
			num7 = -num7;
		}
		return new Fix64(num7);
	}

	public static Fix64 operator %(Fix64 _1, Fix64 _1)
	{
		return new Fix64(((_1.m_rawValue == long.MinValue) & (_1.m_rawValue == -1)) ? 0 : (_1.m_rawValue % _1.m_rawValue));
	}

	public static Fix64 FastMod(Fix64 _1, Fix64 _1)
	{
		return new Fix64(_1.m_rawValue % _1.m_rawValue);
	}

	public static Fix64 operator -(Fix64 _1)
	{
		if (_1.m_rawValue != long.MinValue)
		{
			return new Fix64(-_1.m_rawValue);
		}
		return MaxValue;
	}

	public static bool operator ==(Fix64 _1, Fix64 _1)
	{
		return _1.m_rawValue == _1.m_rawValue;
	}

	public static bool operator !=(Fix64 _1, Fix64 _1)
	{
		return _1.m_rawValue != _1.m_rawValue;
	}

	public static bool operator >(Fix64 _1, Fix64 _1)
	{
		return _1.m_rawValue > _1.m_rawValue;
	}

	public static bool operator <(Fix64 _1, Fix64 _1)
	{
		return _1.m_rawValue < _1.m_rawValue;
	}

	public static bool operator >=(Fix64 _1, Fix64 _1)
	{
		return _1.m_rawValue >= _1.m_rawValue;
	}

	public static bool operator <=(Fix64 _1, Fix64 _1)
	{
		return _1.m_rawValue <= _1.m_rawValue;
	}

	public static Fix64 Sqrt(Fix64 _1)
	{
		long rawValue = _1.m_rawValue;
		if (rawValue < 0)
		{
			throw new ArgumentOutOfRangeException("Negative value passed to Sqrt", "x");
		}
		ulong num = (ulong)rawValue;
		ulong num2 = 0uL;
		ulong num3;
		for (num3 = 4611686018427387904uL; num3 > num; num3 >>= 2)
		{
		}
		for (int i = 0; i < 2; i++)
		{
			while (num3 != 0L)
			{
				if (num >= num2 + num3)
				{
					num -= num2 + num3;
					num2 = (num2 >> 1) + num3;
				}
				else
				{
					num2 >>= 1;
				}
				num3 >>= 2;
			}
			if (i == 0)
			{
				if (num > uint.MaxValue)
				{
					num -= num2;
					num = (num << 32) - 2147483648u;
					num2 = (num2 << 32) + 2147483648u;
				}
				else
				{
					num <<= 32;
					num2 <<= 32;
				}
				num3 = 1073741824uL;
			}
		}
		if (num > num2)
		{
			num2++;
		}
		return new Fix64((long)num2);
	}

	private static long ClampSinValue(long _1, out bool _1, out bool _1)
	{
		long num = _1 % 26986075409L;
		if (_1 < 0)
		{
			num += 26986075409L;
		}
		_1 = num >= 13493037704L;
		long num2;
		for (num2 = num; num2 >= 13493037704L; num2 -= 13493037704L)
		{
		}
		_1 = num2 >= 6746518852L;
		long num3 = num2;
		if (num3 >= 6746518852L)
		{
			num3 -= 6746518852L;
		}
		return num3;
	}

	public static Fix64 Atan2(Fix64 _1, Fix64 _1)
	{
		long rawValue = _1.m_rawValue;
		long rawValue2 = _1.m_rawValue;
		if (rawValue2 == 0L)
		{
			if (rawValue > 0)
			{
				return PiOver2;
			}
			if (rawValue == 0L)
			{
				return Zero;
			}
			return -PiOver2;
		}
		Fix64 fix = _1 / _1;
		if (One + (Fix64)0.28m * fix * fix == MaxValue)
		{
			if (!(_1 < Zero))
			{
				return PiOver2;
			}
			return -PiOver2;
		}
		Fix64 fix2;
		if (Abs(fix) < One)
		{
			fix2 = fix / (One + (Fix64)0.28m * fix * fix);
			if (rawValue2 < 0)
			{
				if (rawValue < 0)
				{
					return fix2 - Pi;
				}
				return fix2 + Pi;
			}
		}
		else
		{
			fix2 = PiOver2 - fix / (fix * fix + (Fix64)0.28m);
			if (rawValue < 0)
			{
				return fix2 - Pi;
			}
		}
		return fix2;
	}

	public static explicit operator Fix64(long _1)
	{
		return new Fix64(_1 * 4294967296L);
	}

	public static explicit operator long(Fix64 _1)
	{
		return _1.m_rawValue >> 32;
	}

	public static explicit operator Fix64(float _1)
	{
		return new Fix64((long)(_1 * 4.2949673E+09f));
	}

	public static explicit operator float(Fix64 _1)
	{
		return (float)_1.m_rawValue / 4.2949673E+09f;
	}

	public static explicit operator Fix64(double _1)
	{
		return new Fix64((long)(_1 * 4294967296.0));
	}

	public static explicit operator double(Fix64 _1)
	{
		return (double)_1.m_rawValue / 4294967296.0;
	}

	public static explicit operator Fix64(decimal _1)
	{
		return new Fix64((long)(_1 * 4294967296m));
	}

	public static explicit operator decimal(Fix64 _1)
	{
		return (decimal)_1.m_rawValue / 4294967296m;
	}

	public override bool Equals(object _1)
	{
		if (_1 is Fix64)
		{
			return ((Fix64)_1).m_rawValue == m_rawValue;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return m_rawValue.GetHashCode();
	}

	public bool Equals(Fix64 _1)
	{
		return m_rawValue == _1.m_rawValue;
	}

	public int CompareTo(Fix64 _1)
	{
		return m_rawValue.CompareTo(_1.m_rawValue);
	}

	public override string ToString()
	{
		return ((decimal)this).ToString();
	}

	public static Fix64 FromRaw(long _1)
	{
		return new Fix64(_1);
	}

	internal static void GenerateSinLut()
	{
		using StreamWriter streamWriter = new StreamWriter("Fix64SinLut.cs");
		streamWriter.Write("namespace FixMath.NET {\r\n    partial struct Fix64 {\r\n        public static readonly long[] SinLut = new[] {");
		int num = 0;
		for (int i = 0; i < 205887; i++)
		{
			double a = (double)i * Math.PI * 0.5 / 205886.0;
			if (num++ % 8 == 0)
			{
				streamWriter.WriteLine();
				streamWriter.Write("            ");
			}
			long rawValue = ((Fix64)Math.Sin(a)).m_rawValue;
			streamWriter.Write($"0x{rawValue:X}L, ");
		}
		streamWriter.Write("\r\n        };\r\n    }\r\n}");
	}

	internal static void GenerateTanLut()
	{
		using StreamWriter streamWriter = new StreamWriter("Fix64TanLut.cs");
		streamWriter.Write("namespace FixMath.NET {\r\n    partial struct Fix64 {\r\n        public static readonly long[] TanLut = new[] {");
		int num = 0;
		for (int i = 0; i < 205887; i++)
		{
			double a = (double)i * Math.PI * 0.5 / 205886.0;
			if (num++ % 8 == 0)
			{
				streamWriter.WriteLine();
				streamWriter.Write("            ");
			}
			double num2 = Math.Tan(a);
			if (num2 > (double)MaxValue || num2 < 0.0)
			{
				num2 = (double)MaxValue;
			}
			long rawValue = (((decimal)num2 > (decimal)MaxValue || num2 < 0.0) ? MaxValue : ((Fix64)num2)).m_rawValue;
			streamWriter.Write($"0x{rawValue:X}L, ");
		}
		streamWriter.Write("\r\n        };\r\n    }\r\n}");
	}

	private Fix64(long _1)
	{
		m_rawValue = _1;
	}

	public Fix64(int _1)
	{
		m_rawValue = _1 * 4294967296L;
	}
}
