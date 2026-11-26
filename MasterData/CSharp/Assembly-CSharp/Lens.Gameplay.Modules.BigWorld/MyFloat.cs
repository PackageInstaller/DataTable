using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct MyFloat : IEquatable<MyFloat>, IComparable<MyFloat>
{
	public long _serializedValue;

	private const long MAX_VALUE = long.MaxValue;

	private const long MIN_VALUE = long.MinValue;

	private const int NUM_BITS = 64;

	private const int FRACTIONAL_PLACES = 16;

	private const long ONE = 65536L;

	private const long TEN = 655360L;

	private const long HALF = 32768L;

	private const long PI_TIMES_2 = 411774L;

	private const long PI = 205887L;

	private const long PI_OVER_2 = 102943L;

	private const ulong INTEGER_MASK = 18446744073709486080uL;

	private const long FRACTION_MASK = 65535L;

	private const int LUT_SIZE = 205886;

	private const long LN2 = 45426L;

	private static readonly MyFloat Ln2 = new MyFloat(45426L);

	public static decimal Precision => (long)new MyFloat(isRaw: true, 1L);

	public static MyFloat RVO_EPSILON => new MyFloat(65536L) / 100000;

	public static MyFloat EPSILON => new MyFloat(65536L) / 1000;

	public static MyFloat MaxValue => new MyFloat(9223372036854775806L);

	public static MyFloat MinValue => new MyFloat(-9223372036854775806L);

	public static MyFloat One => new MyFloat(65536L);

	public static MyFloat NegOne => -new MyFloat(65536L);

	public static MyFloat Ten => new MyFloat(655360L);

	public static MyFloat Half => new MyFloat(32768L);

	public static MyFloat Zero => default;

	public static MyFloat PositiveInfinity => new MyFloat(long.MaxValue);

	public static MyFloat NegativeInfinity => new MyFloat(-9223372036854775807L);

	public static MyFloat NaN => new MyFloat(long.MinValue);

	public static MyFloat EN1 => new MyFloat(65536L) / 10;

	public static MyFloat EN2 => new MyFloat(65536L) / 100;

	public static MyFloat EN3 => new MyFloat(65536L) / 1000;

	public static MyFloat EN4 => new MyFloat(65536L) / 10000;

	public static MyFloat EN5 => new MyFloat(65536L) / 100000;

	public static MyFloat Epsilon => EN3;

	public static MyFloat Hundred => new MyFloat(65536L) * 100;

	public static MyFloat Thousand => new MyFloat(65536L) * 1000;

	public static MyFloat Pi => new MyFloat(205887L);

	public static MyFloat PiOver2 => new MyFloat(102943L);

	public static MyFloat PiTimes2 => new MyFloat(411774L);

	public static MyFloat PiInv => (MyFloat)0.3183098861837906715377675267m;

	public static MyFloat PiOver2Inv => (MyFloat)0.6366197723675813430755350535m;

	public static MyFloat Deg2Rad => Pi / new MyFloat(180);

	public static MyFloat Rad2Deg => new MyFloat(180) / Pi;

	public static MyFloat LutInterval => 205885 / PiOver2;

	public long RawValue => _serializedValue;

	public static int Sign(MyFloat value)
	{
		if (value._serializedValue >= 0)
		{
			if (value._serializedValue <= 0)
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public static MyFloat Abs(MyFloat value)
	{
		if (value._serializedValue == long.MinValue)
		{
			return MaxValue;
		}
		long num = value._serializedValue >> 63;
		return new MyFloat((value._serializedValue + num) ^ num);
	}

	public static MyFloat FastAbs(MyFloat value)
	{
		long num = value._serializedValue >> 63;
		return new MyFloat((value._serializedValue + num) ^ num);
	}

	public static MyFloat Floor(MyFloat value)
	{
		return new MyFloat(value._serializedValue & -65536);
	}

	public static MyFloat Ceiling(MyFloat value)
	{
		if ((value._serializedValue & 0xFFFF) == 0)
		{
			return value;
		}
		return Floor(value) + One;
	}

	public static MyFloat Round(MyFloat value)
	{
		long num = value._serializedValue & 0xFFFF;
		MyFloat myFloat = Floor(value);
		if (num < 32768)
		{
			return myFloat;
		}
		if (num > 32768)
		{
			return myFloat + One;
		}
		if ((myFloat._serializedValue & 0x10000) != 0L)
		{
			return myFloat + One;
		}
		return myFloat;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat operator +(MyFloat x, MyFloat y)
	{
		return new MyFloat(x._serializedValue + y._serializedValue);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat OverflowAdd(MyFloat x, MyFloat y)
	{
		long serializedValue = x._serializedValue;
		long serializedValue2 = y._serializedValue;
		long num = serializedValue + serializedValue2;
		if ((~(serializedValue ^ serializedValue2) & (serializedValue ^ num) & long.MinValue) != 0L)
		{
			num = ((serializedValue > 0) ? long.MaxValue : long.MinValue);
		}
		return new MyFloat(num);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat FastAdd(MyFloat x, MyFloat y)
	{
		return new MyFloat(x._serializedValue + y._serializedValue);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat operator -(MyFloat x, MyFloat y)
	{
		return new MyFloat(x._serializedValue - y._serializedValue);
	}

	public static MyFloat OverflowSub(MyFloat x, MyFloat y)
	{
		long serializedValue = x._serializedValue;
		long serializedValue2 = y._serializedValue;
		long num = serializedValue - serializedValue2;
		if (((serializedValue ^ serializedValue2) & (serializedValue ^ num) & long.MinValue) != 0L)
		{
			num = ((serializedValue < 0) ? long.MinValue : long.MaxValue);
		}
		return new MyFloat(num);
	}

	public static MyFloat FastSub(MyFloat x, MyFloat y)
	{
		return new MyFloat(x._serializedValue - y._serializedValue);
	}

	private static long AddOverflowHelper(long x, long y, ref bool overflow)
	{
		long num = x + y;
		overflow |= ((x ^ y ^ num) & long.MinValue) != 0;
		return num;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat operator *(MyFloat x, MyFloat y)
	{
		long serializedValue = x._serializedValue;
		long serializedValue2 = y._serializedValue;
		ulong num = (ulong)(serializedValue & 0xFFFF);
		long num2 = serializedValue >> 16;
		ulong num3 = (ulong)(serializedValue2 & 0xFFFF);
		long num4 = serializedValue2 >> 16;
		ulong num5 = num * num3;
		long num6 = (long)num * num4;
		long num7 = num2 * (long)num3;
		long num8 = num2 * num4;
		ulong num9 = num5 >> 16;
		long num10 = num6;
		long num11 = num7;
		long num12 = num8 << 16;
		long serializedValue3 = (long)num9 + num10 + num11 + num12;
		return new MyFloat
		{
			_serializedValue = serializedValue3
		};
	}

	public static MyFloat OverflowMul(MyFloat x, MyFloat y)
	{
		long serializedValue = x._serializedValue;
		long serializedValue2 = y._serializedValue;
		long num = serializedValue & 0xFFFF;
		long num2 = serializedValue >> 16;
		ulong num3 = (ulong)(serializedValue2 & 0xFFFF);
		long num4 = serializedValue2 >> 16;
		ulong num5 = (ulong)num * num3;
		long num6 = num * num4;
		long num7 = num2 * (long)num3;
		long num8 = num2 * num4;
		ulong x2 = num5 >> 16;
		long y2 = num6;
		long y3 = num7;
		long y4 = num8 << 16;
		bool overflow = false;
		long x3 = AddOverflowHelper((long)x2, y2, ref overflow);
		x3 = AddOverflowHelper(x3, y3, ref overflow);
		x3 = AddOverflowHelper(x3, y4, ref overflow);
		bool flag = ((serializedValue ^ serializedValue2) & long.MinValue) == 0;
		if (flag)
		{
			if (x3 < 0 || (overflow && serializedValue > 0))
			{
				return MaxValue;
			}
		}
		else if (x3 > 0)
		{
			return MinValue;
		}
		long num9 = num8 >> 16;
		if (num9 != 0L && num9 != -1)
		{
			if (!flag)
			{
				return MinValue;
			}
			return MaxValue;
		}
		if (!flag)
		{
			long num10;
			long num11;
			if (serializedValue > serializedValue2)
			{
				num10 = serializedValue;
				num11 = serializedValue2;
			}
			else
			{
				num10 = serializedValue2;
				num11 = serializedValue;
			}
			if (x3 > num11 && num11 < -65536 && num10 > 65536)
			{
				return MinValue;
			}
		}
		return new MyFloat(x3);
	}

	public static MyFloat FastMul(MyFloat x, MyFloat y)
	{
		long serializedValue = x._serializedValue;
		long serializedValue2 = y._serializedValue;
		ulong num = (ulong)(serializedValue & 0xFFFF);
		long num2 = serializedValue >> 16;
		ulong num3 = (ulong)(serializedValue2 & 0xFFFF);
		long num4 = serializedValue2 >> 16;
		ulong num5 = num * num3;
		long num6 = (long)num * num4;
		long num7 = num2 * (long)num3;
		long num8 = num2 * num4;
		ulong num9 = num5 >> 16;
		long num10 = num6;
		long num11 = num7;
		long num12 = num8 << 16;
		long serializedValue3 = (long)num9 + num10 + num11 + num12;
		return new MyFloat
		{
			_serializedValue = serializedValue3
		};
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int CountLeadingZeroes(ulong x)
	{
		int num = 0;
		while ((x & 0xF000000000000000uL) == 0L)
		{
			num += 4;
			x <<= 4;
		}
		while ((x & 0x8000000000000000uL) == 0L)
		{
			num++;
			x <<= 1;
		}
		return num;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat operator /(MyFloat x, MyFloat y)
	{
		long serializedValue = x._serializedValue;
		long serializedValue2 = y._serializedValue;
		if (serializedValue2 == 0L)
		{
			return Zero;
		}
		ulong num = (ulong)((serializedValue >= 0) ? serializedValue : (-serializedValue));
		ulong num2 = (ulong)((serializedValue2 >= 0) ? serializedValue2 : (-serializedValue2));
		ulong num3 = 0uL;
		int num4 = 17;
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
				if (((serializedValue ^ serializedValue2) & long.MinValue) != 0L)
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
		if (((serializedValue ^ serializedValue2) & long.MinValue) != 0L)
		{
			num7 = -num7;
		}
		return new MyFloat(num7);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat operator %(MyFloat x, MyFloat y)
	{
		return new MyFloat(((x._serializedValue == long.MinValue) & (y._serializedValue == -1)) ? 0 : (x._serializedValue % y._serializedValue));
	}

	public static MyFloat FastMod(MyFloat x, MyFloat y)
	{
		return new MyFloat(x._serializedValue % y._serializedValue);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static MyFloat operator -(MyFloat x)
	{
		if (x._serializedValue != long.MinValue)
		{
			return new MyFloat(-x._serializedValue);
		}
		return MaxValue;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool operator ==(MyFloat x, MyFloat y)
	{
		return x._serializedValue == y._serializedValue;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool operator !=(MyFloat x, MyFloat y)
	{
		return x._serializedValue != y._serializedValue;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool operator >(MyFloat x, MyFloat y)
	{
		return x._serializedValue > y._serializedValue;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool operator <(MyFloat x, MyFloat y)
	{
		return x._serializedValue < y._serializedValue;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool operator >=(MyFloat x, MyFloat y)
	{
		return x._serializedValue >= y._serializedValue;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool operator <=(MyFloat x, MyFloat y)
	{
		return x._serializedValue <= y._serializedValue;
	}

	public static MyFloat Sqrt(MyFloat x)
	{
		long serializedValue = x._serializedValue;
		if (serializedValue < 0)
		{
			return 0;
		}
		ulong num = (ulong)serializedValue;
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
				if (num > 65535)
				{
					num -= num2;
					num = (num << 16) - 32768;
					num2 = (num2 << 16) + 32768;
				}
				else
				{
					num <<= 16;
					num2 <<= 16;
				}
				num3 = 16384uL;
			}
		}
		if (num > num2)
		{
			num2++;
		}
		return new MyFloat((long)num2);
	}

	public static MyFloat Sin(MyFloat x)
	{
		return Mathf.Sin(x.ToFloat());
	}

	public static MyFloat FastSin(MyFloat x)
	{
		return Mathf.Sin(x.ToFloat());
	}

	public static long ClampSinValue(long angle, out bool flipHorizontal, out bool flipVertical)
	{
		long num = angle % 411774;
		if (angle < 0)
		{
			num += 411774;
		}
		flipVertical = num >= 205887;
		long num2;
		for (num2 = num; num2 >= 205887; num2 -= 205887)
		{
		}
		flipHorizontal = num2 >= 102943;
		long num3 = num2;
		if (num3 >= 102943)
		{
			num3 -= 102943;
		}
		return num3;
	}

	public static MyFloat Cos(MyFloat x)
	{
		long serializedValue = x._serializedValue;
		return Sin(new MyFloat(serializedValue + ((serializedValue > 0) ? (-308830) : 102943)));
	}

	public static MyFloat FastCos(MyFloat x)
	{
		long serializedValue = x._serializedValue;
		return FastSin(new MyFloat(serializedValue + ((serializedValue > 0) ? (-308830) : 102943)));
	}

	public static MyFloat Tan(MyFloat x)
	{
		return Mathf.Tan(x.ToFloat());
	}

	public static MyFloat Atan(MyFloat y)
	{
		return Atan2(y, 1);
	}

	public static MyFloat Atan2(MyFloat y, MyFloat x)
	{
		long serializedValue = y._serializedValue;
		long serializedValue2 = x._serializedValue;
		if (serializedValue2 == 0L)
		{
			if (serializedValue > 0)
			{
				return PiOver2;
			}
			if (serializedValue == 0L)
			{
				return Zero;
			}
			return -PiOver2;
		}
		MyFloat myFloat = y / x;
		MyFloat myFloat2 = EN2 * 28;
		if (One + myFloat2 * myFloat * myFloat == MaxValue)
		{
			if (!(y < Zero))
			{
				return PiOver2;
			}
			return -PiOver2;
		}
		MyFloat myFloat3;
		if (Abs(myFloat) < One)
		{
			myFloat3 = myFloat / (One + myFloat2 * myFloat * myFloat);
			if (serializedValue2 < 0)
			{
				if (serializedValue < 0)
				{
					return myFloat3 - Pi;
				}
				return myFloat3 + Pi;
			}
		}
		else
		{
			myFloat3 = PiOver2 - myFloat / (myFloat * myFloat + myFloat2);
			if (serializedValue < 0)
			{
				return myFloat3 - Pi;
			}
		}
		return myFloat3;
	}

	public static MyFloat Asin(MyFloat value)
	{
		return FastSub(PiOver2, Acos(value));
	}

	public static MyFloat Acos(MyFloat value)
	{
		return Mathf.Acos(value.ToFloat());
	}

	public static MyFloat Pow(MyFloat b, MyFloat exp)
	{
		if (b == One)
		{
			return One;
		}
		if (exp._serializedValue == 0L)
		{
			return One;
		}
		if (b._serializedValue == 0L)
		{
			if (exp._serializedValue < 0)
			{
				throw new DivideByZeroException();
			}
			return Zero;
		}
		MyFloat myFloat = Log2(b);
		return Pow2(exp * myFloat);
	}

	internal static MyFloat Log2(MyFloat x)
	{
		if (x._serializedValue <= 0)
		{
			throw new ArgumentOutOfRangeException("Non-positive value passed to Ln", "x");
		}
		long num = 32768L;
		long num2 = 0L;
		long num3 = x._serializedValue;
		while (num3 < 65536)
		{
			num3 <<= 1;
			num2 -= 65536;
		}
		while (num3 >= 131072)
		{
			num3 >>= 1;
			num2 += 65536;
		}
		MyFloat myFloat = new MyFloat(num3);
		for (int i = 0; i < 16; i++)
		{
			myFloat = FastMul(myFloat, myFloat);
			if (myFloat._serializedValue >= 131072)
			{
				myFloat = new MyFloat(myFloat._serializedValue >> 1);
				num2 += num;
			}
			num >>= 1;
		}
		return new MyFloat(num2);
	}

	internal static MyFloat Pow2(MyFloat x)
	{
		if (x._serializedValue == 0L)
		{
			return One;
		}
		bool flag = x._serializedValue < 0;
		if (flag)
		{
			x = -x;
		}
		if (x == One)
		{
			if (!flag)
			{
				return 2;
			}
			return One / 2;
		}
		int num = Floor(x);
		x = new MyFloat(x._serializedValue & 0xFFFF);
		MyFloat one = One;
		MyFloat myFloat = One;
		int num2 = 1;
		while (myFloat._serializedValue != 0L)
		{
			myFloat = FastMul(FastMul(x, myFloat), Ln2) / num2;
			one += myFloat;
			num2++;
		}
		one = new MyFloat(one._serializedValue << num);
		if (flag)
		{
			one = One / one;
		}
		return one;
	}

	public static implicit operator MyFloat(int value)
	{
		return new MyFloat((long)value * 65536L);
	}

	public static implicit operator int(MyFloat value)
	{
		return (int)(value._serializedValue >> 16);
	}

	public static explicit operator long(MyFloat value)
	{
		return value._serializedValue >> 16;
	}

	public static implicit operator float(MyFloat value)
	{
		return (float)value._serializedValue / 65536f;
	}

	public static implicit operator MyFloat(float value)
	{
		return new MyFloat((long)(value * 65536f));
	}

	public static explicit operator double(MyFloat value)
	{
		return (double)value._serializedValue / 65536.0;
	}

	public static explicit operator MyFloat(decimal value)
	{
		return new MyFloat((long)(value * 65536m));
	}

	public float ToFloat()
	{
		return this;
	}

	public long ToLong()
	{
		return (long)this;
	}

	public int ToInt()
	{
		return this;
	}

	public static MyFloat FromFloat(float value)
	{
		return new MyFloat((long)(value * 65536f));
	}

	public static bool IsInfinity(MyFloat value)
	{
		if (!(value == NegativeInfinity))
		{
			return value == PositiveInfinity;
		}
		return true;
	}

	public static bool IsNaN(MyFloat value)
	{
		return value == NaN;
	}

	public override bool Equals(object obj)
	{
		if (obj is MyFloat)
		{
			return ((MyFloat)obj)._serializedValue == _serializedValue;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _serializedValue.GetHashCode();
	}

	public bool Equals(MyFloat other)
	{
		return _serializedValue == other._serializedValue;
	}

	public int CompareTo(MyFloat other)
	{
		return _serializedValue.CompareTo(other._serializedValue);
	}

	public override string ToString()
	{
		return ((float)this).ToString();
	}

	public string ToStrF2()
	{
		return ((float)this).ToString("0.00");
	}

	public MyFloat(long rawValue)
	{
		_serializedValue = rawValue;
	}

	public MyFloat(bool isRaw, long val)
	{
		_serializedValue = (isRaw ? val : (val * 65536));
	}

	public MyFloat(float value)
	{
		_serializedValue = (long)(value * 65536f);
	}

	public MyFloat(double value)
	{
		_serializedValue = (long)(value * 65536.0);
	}

	public MyFloat(int value)
	{
		_serializedValue = (long)value * 65536L;
	}
}
