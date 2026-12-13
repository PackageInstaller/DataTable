using System.Runtime.InteropServices;
using FixMath.NET;

namespace BlackJack.UtilityTools;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct MathUtility
{
	public static Fix64 Min(Fix64 _1, Fix64 _1)
	{
		if (!(_1 <= _1))
		{
			return _1;
		}
		return _1;
	}

	public static Fix64 Max(Fix64 _1, Fix64 _1)
	{
		if (!(_1 >= _1))
		{
			return _1;
		}
		return _1;
	}

	public static Fix64 Lerp(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return _1 + (_1 - _1) * _1;
	}

	public static Fix64 Clamp(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		if (_1 < _1)
		{
			return _1;
		}
		if (_1 > _1)
		{
			return _1;
		}
		return _1;
	}

	public static int Clamp(int _1, int _1, int _1)
	{
		if (_1 >= _1)
		{
			return _1;
		}
		if (_1 <= _1)
		{
			return _1;
		}
		return _1;
	}

	public static uint SetByte(uint _1, int _1, int _1)
	{
		int num = _1 * 8;
		_1 &= (uint)(~(255 << num));
		_1 |= (uint)(_1 << num);
		return _1;
	}

	public static int GetByte(uint _1, int _1)
	{
		int num = _1 * 8;
		return (int)((_1 >> num) & 0xFF);
	}

	public static uint SetBit(uint _1, int _1, bool _1)
	{
		uint num = (uint)(1 << _1);
		_1 = ((!_1) ? (_1 & ~num) : (_1 | num));
		return _1;
	}

	public static ulong SetBit(ulong _1, int _1, bool _1)
	{
		ulong num = (ulong)(1L << _1);
		_1 = ((!_1) ? (_1 & ~num) : (_1 | num));
		return _1;
	}

	public static bool GetBit(uint _1, int _1)
	{
		uint num = (uint)(1 << _1);
		return (_1 & num) != 0;
	}

	public static bool GetBit(ulong _1, int _1)
	{
		ulong num = (ulong)(1L << _1);
		return (_1 & num) != 0;
	}
}
