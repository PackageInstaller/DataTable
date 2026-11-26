using System;

namespace Lens.Framework.Managers;

public class EndianBitConverter
{
	private static int swapByteOrder(int value)
	{
		return (0xFF & (value >>> 24)) | (0xFF00 & (value >>> 8)) | (0xFF0000 & (value << 8)) | (-16777216 & (value << 24));
	}

	private static long swapByteOrder(long value)
	{
		return (0xFF & (value >>> 56)) | (0xFF00 & (value >>> 40)) | (0xFF0000 & (value >>> 24)) | (0xFF000000u & (value >>> 8)) | (0xFF00000000L & (value << 8)) | (0xFF0000000000L & (value << 24)) | (0xFF000000000000L & (value << 40)) | (-72057594037927936L & (value << 56));
	}

	private static ulong swapByteOrder(ulong value)
	{
		return (0xFF & (value >> 56)) | (0xFF00 & (value >> 40)) | (0xFF0000 & (value >> 24)) | (0xFF000000u & (value >> 8)) | (0xFF00000000L & (value << 8)) | (0xFF0000000000L & (value << 24)) | (0xFF000000000000L & (value << 40)) | (0xFF00000000000000uL & (value << 56));
	}

	private static ushort swapByteOrder(ushort value)
	{
		return (ushort)((0xFF & (value >> 8)) | (0xFF00 & (value << 8)));
	}

	private static byte swapByteOrder(byte value)
	{
		byte b = 0;
		for (int i = 0; i < 8; i++)
		{
			b <<= 1;
			b |= (byte)(value & 1);
			value >>= 1;
		}
		return b;
	}

	private static uint swapByteOrder(uint value)
	{
		return (0xFF & (value >> 24)) | (0xFF00 & (value >> 8)) | (0xFF0000 & (value << 8)) | (0xFF000000u & (value << 24));
	}

	private static double swapByteOrder(double value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		Array.Reverse(bytes, 0, bytes.Length);
		return BitConverter.ToDouble(bytes, 0);
	}

	public static int GetBigEndian(int value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder(value);
		}
		return value;
	}

	public static ushort GetBigEndian(ushort value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder(value);
		}
		return value;
	}

	public static byte GetBigEndian(byte value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder(value);
		}
		return value;
	}

	public static uint GetBigEndian(uint value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder(value);
		}
		return value;
	}

	public static ulong GetBigEndian(ulong value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder(value);
		}
		return value;
	}

	public static long GetBigEndian(long value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder(value);
		}
		return value;
	}

	public static double GetBigEndian(double value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder(value);
		}
		return value;
	}

	public static float GetBigEndian(float value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return swapByteOrder((int)value);
		}
		return value;
	}

	public static int GetLittleEndian(int value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return value;
		}
		return swapByteOrder(value);
	}

	public static uint GetLittleEndian(uint value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return value;
		}
		return swapByteOrder(value);
	}

	public static ulong GetLittleEndian(ulong value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return value;
		}
		return swapByteOrder(value);
	}

	public static ushort GetLittleEndian(ushort value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return value;
		}
		return swapByteOrder(value);
	}

	public static double GetLittleEndian(double value)
	{
		if (BitConverter.IsLittleEndian)
		{
			return value;
		}
		return swapByteOrder(value);
	}
}
