using System.Runtime.InteropServices;
using FixMath.NET;

namespace BlackJack.UtilityTools;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct MathUtility
{
	public static Fix64 Min(Fix64 p1, Fix64 p2)
	{
		if (!(p1 <= p2))
		{
			return p2;
		}
		return p1;
	}

	public static Fix64 Max(Fix64 p1, Fix64 p2)
	{
		if (!(p1 >= p2))
		{
			return p2;
		}
		return p1;
	}

	public static Fix64 Lerp(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return p1 + (p2 - p1) * p3;
	}

	public static Fix64 Clamp(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		if (p1 < p2)
		{
			return p1;
		}
		if (p1 > p3)
		{
			return p3;
		}
		return p1;
	}

	public static int Clamp(int p1, int p2, int p3)
	{
		if (p1 >= p3)
		{
			return p3;
		}
		if (p1 <= p2)
		{
			return p2;
		}
		return p1;
	}

	public static uint SetByte(uint p1, int p2, int p3)
	{
		int num = p2 * 8;
		p1 &= (uint)(~(255 << num));
		p1 |= (uint)(p3 << num);
		return p1;
	}

	public static int GetByte(uint p1, int p2)
	{
		int num = p2 * 8;
		return (int)((p1 >> num) & 0xFF);
	}

	public static uint SetBit(uint p1, int p2, bool p3)
	{
		uint num = (uint)(1 << p2);
		p1 = ((!p3) ? (p1 & ~num) : (p1 | num));
		return p1;
	}

	public static ulong SetBit(ulong p1, int p2, bool p3)
	{
		ulong num = (ulong)(1L << p2);
		p1 = ((!p3) ? (p1 & ~num) : (p1 | num));
		return p1;
	}

	public static bool GetBit(uint p1, int p2)
	{
		uint num = (uint)(1 << p2);
		return (p1 & num) != 0;
	}

	public static bool GetBit(ulong p1, int p2)
	{
		ulong num = (ulong)(1L << p2);
		return (p1 & num) != 0;
	}
}
