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

	private static void WriteLittleEndian(byte[] p1, int p2, ulong p3)
	{
		p1[p2] = (byte)p3;
		p1[p2 + 1] = (byte)(p3 >> 8);
		p1[p2 + 2] = (byte)(p3 >> 16);
		p1[p2 + 3] = (byte)(p3 >> 24);
		p1[p2 + 4] = (byte)(p3 >> 32);
		p1[p2 + 5] = (byte)(p3 >> 40);
		p1[p2 + 6] = (byte)(p3 >> 48);
		p1[p2 + 7] = (byte)(p3 >> 56);
	}

	private static void WriteLittleEndian(byte[] p1, int p2, int p3)
	{
		p1[p2] = (byte)p3;
		p1[p2 + 1] = (byte)(p3 >> 8);
		p1[p2 + 2] = (byte)(p3 >> 16);
		p1[p2 + 3] = (byte)(p3 >> 24);
	}

	public static void WriteLittleEndian(byte[] p1, int p2, short p3)
	{
		p1[p2] = (byte)p3;
		p1[p2 + 1] = (byte)(p3 >> 8);
	}

	public static void GetBytes(byte[] p1, int p2, double p3)
	{
		ConverterHelperDouble converterHelperDouble = new ConverterHelperDouble
		{
			Adouble = p3
		};
		WriteLittleEndian(p1, p2, converterHelperDouble.Along);
	}

	public static void GetBytes(byte[] p1, int p2, float p3)
	{
		ConverterHelperFloat converterHelperFloat = new ConverterHelperFloat
		{
			Afloat = p3
		};
		WriteLittleEndian(p1, p2, converterHelperFloat.Aint);
	}

	public static void GetBytes(byte[] p1, int p2, short p3)
	{
		WriteLittleEndian(p1, p2, p3);
	}

	public static void GetBytes(byte[] p1, int p2, ushort p3)
	{
		WriteLittleEndian(p1, p2, (short)p3);
	}

	public static void GetBytes(byte[] p1, int p2, int p3)
	{
		WriteLittleEndian(p1, p2, p3);
	}

	public static void GetBytes(byte[] p1, int p2, uint p3)
	{
		WriteLittleEndian(p1, p2, (int)p3);
	}

	public static void GetBytes(byte[] p1, int p2, long p3)
	{
		WriteLittleEndian(p1, p2, (ulong)p3);
	}

	public static void GetBytes(byte[] p1, int p2, ulong p3)
	{
		WriteLittleEndian(p1, p2, p3);
	}
}
