using System.Runtime.InteropServices;

namespace FlyingWormConsole3.LiteNetLib.Utils;

public static class FastBitConverter
{
	[StructLayout(LayoutKind.Explicit)]
	private struct ConverterHelperDouble
	{
		[FieldOffset(0)]
		public ulong Along;

		[FieldOffset(0)]
		public double Adouble;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct ConverterHelperFloat
	{
		[FieldOffset(0)]
		public int Aint;

		[FieldOffset(0)]
		public float Afloat;
	}

	private static void WriteLittleEndian(byte[] _1, int _1, ulong _1)
	{
		_1[_1] = (byte)_1;
		_1[_1 + 1] = (byte)(_1 >> 8);
		_1[_1 + 2] = (byte)(_1 >> 16);
		_1[_1 + 3] = (byte)(_1 >> 24);
		_1[_1 + 4] = (byte)(_1 >> 32);
		_1[_1 + 5] = (byte)(_1 >> 40);
		_1[_1 + 6] = (byte)(_1 >> 48);
		_1[_1 + 7] = (byte)(_1 >> 56);
	}

	private static void WriteLittleEndian(byte[] _1, int _1, int _1)
	{
		_1[_1] = (byte)_1;
		_1[_1 + 1] = (byte)(_1 >> 8);
		_1[_1 + 2] = (byte)(_1 >> 16);
		_1[_1 + 3] = (byte)(_1 >> 24);
	}

	public static void WriteLittleEndian(byte[] _1, int _1, short _1)
	{
		_1[_1] = (byte)_1;
		_1[_1 + 1] = (byte)(_1 >> 8);
	}

	public static void GetBytes(byte[] _1, int _1, double _1)
	{
		ConverterHelperDouble converterHelperDouble = new ConverterHelperDouble
		{
			Adouble = _1
		};
		WriteLittleEndian(_1, _1, converterHelperDouble.Along);
	}

	public static void GetBytes(byte[] _1, int _1, float _1)
	{
		ConverterHelperFloat converterHelperFloat = new ConverterHelperFloat
		{
			Afloat = _1
		};
		WriteLittleEndian(_1, _1, converterHelperFloat.Aint);
	}

	public static void GetBytes(byte[] _1, int _1, short _1)
	{
		WriteLittleEndian(_1, _1, _1);
	}

	public static void GetBytes(byte[] _1, int _1, ushort _1)
	{
		WriteLittleEndian(_1, _1, (short)_1);
	}

	public static void GetBytes(byte[] _1, int _1, int _1)
	{
		WriteLittleEndian(_1, _1, _1);
	}

	public static void GetBytes(byte[] _1, int _1, uint _1)
	{
		WriteLittleEndian(_1, _1, (int)_1);
	}

	public static void GetBytes(byte[] _1, int _1, long _1)
	{
		WriteLittleEndian(_1, _1, (ulong)_1);
	}

	public static void GetBytes(byte[] _1, int _1, ulong _1)
	{
		WriteLittleEndian(_1, _1, _1);
	}
}
