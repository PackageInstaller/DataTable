using System;

namespace BlackJack.BJFramework.Runtime.Tools;

public class CLZF
{
	private static readonly uint HLOG = 14u;

	private static readonly uint HSIZE = 16384u;

	private static readonly uint MAX_LIT = 32u;

	private static readonly uint MAX_OFF = 8192u;

	private static readonly uint MAX_REF = 264u;

	private static readonly long[] HashTable = new long[HSIZE];

	public static byte[] Compress(byte[] p1)
	{
		if (p1 == null || p1.Length == 0)
		{
			return null;
		}
		int num = p1.Length * 2;
		byte[] p2 = new byte[num];
		int num2;
		for (num2 = lzf_compress(p1, ref p2); num2 == 0; num2 = lzf_compress(p1, ref p2))
		{
			num *= 2;
			p2 = new byte[num];
		}
		byte[] array = new byte[num2];
		Buffer.BlockCopy(p2, 0, array, 0, num2);
		return array;
	}

	public static byte[] Decompress(byte[] p1)
	{
		int num = p1.Length * 2;
		byte[] p2 = new byte[num];
		int num2;
		for (num2 = lzf_decompress(p1, ref p2); num2 == 0; num2 = lzf_decompress(p1, ref p2))
		{
			num *= 2;
			p2 = new byte[num];
		}
		byte[] array = new byte[num2];
		Buffer.BlockCopy(p2, 0, array, 0, num2);
		return array;
	}

	public static int lzf_compress(byte[] p1, ref byte[] p2)
	{
		int num = p1.Length;
		int num2 = p2.Length;
		Array.Clear(HashTable, 0, (int)HSIZE);
		uint num3 = 0u;
		uint num4 = 0u;
		uint num5 = (uint)((p1[num3] << 8) | p1[num3 + 1]);
		int num6 = 0;
		while (true)
		{
			if (num3 < num - 2)
			{
				num5 = (num5 << 8) | p1[num3 + 2];
				long num7 = ((num5 ^ (num5 << 5)) >> (int)(24 - HLOG - num5 * 5)) & (HSIZE - 1);
				long num8 = HashTable[num7];
				HashTable[num7] = num3;
				long num9;
				if ((num9 = num3 - num8 - 1) < MAX_OFF && num3 + 4 < num && num8 > 0 && p1[num8] == p1[num3] && p1[num8 + 1] == p1[num3 + 1] && p1[num8 + 2] == p1[num3 + 2])
				{
					uint num10 = 2u;
					uint num11 = (uint)(num - (int)num3) - num10;
					num11 = ((num11 > MAX_REF) ? MAX_REF : num11);
					if (num4 + num6 + 1 + 3 >= num2)
					{
						return 0;
					}
					do
					{
						num10++;
					}
					while (num10 < num11 && p1[num8 + num10] == p1[num3 + num10]);
					if (num6 != 0)
					{
						p2[num4++] = (byte)(num6 - 1);
						num6 = -num6;
						do
						{
							p2[num4++] = p1[num3 + num6];
						}
						while (++num6 != 0);
					}
					num10 -= 2;
					num3++;
					if (num10 < 7)
					{
						p2[num4++] = (byte)((num9 >> 8) + (num10 << 5));
					}
					else
					{
						p2[num4++] = (byte)((num9 >> 8) + 224);
						p2[num4++] = (byte)(num10 - 7);
					}
					p2[num4++] = (byte)num9;
					num3 += num10 - 1;
					num5 = (uint)((p1[num3] << 8) | p1[num3 + 1]);
					num5 = (num5 << 8) | p1[num3 + 2];
					HashTable[((num5 ^ (num5 << 5)) >> (int)(24 - HLOG - num5 * 5)) & (HSIZE - 1)] = num3;
					num3++;
					num5 = (num5 << 8) | p1[num3 + 2];
					HashTable[((num5 ^ (num5 << 5)) >> (int)(24 - HLOG - num5 * 5)) & (HSIZE - 1)] = num3;
					num3++;
					continue;
				}
			}
			else if (num3 == num)
			{
				break;
			}
			num6++;
			num3++;
			if (num6 == MAX_LIT)
			{
				if (num4 + 1 + MAX_LIT >= num2)
				{
					return 0;
				}
				p2[num4++] = (byte)(MAX_LIT - 1);
				num6 = -num6;
				do
				{
					p2[num4++] = p1[num3 + num6];
				}
				while (++num6 != 0);
			}
		}
		if (num6 != 0)
		{
			if (num4 + num6 + 1 >= num2)
			{
				return 0;
			}
			p2[num4++] = (byte)(num6 - 1);
			num6 = -num6;
			do
			{
				p2[num4++] = p1[num3 + num6];
			}
			while (++num6 != 0);
		}
		return (int)num4;
	}

	public static int lzf_decompress(byte[] p1, ref byte[] p2)
	{
		int num = p1.Length;
		int num2 = p2.Length;
		uint num3 = 0u;
		uint num4 = 0u;
		do
		{
			uint num5 = p1[num3++];
			if (num5 < 32)
			{
				num5++;
				if (num4 + num5 > num2)
				{
					return 0;
				}
				do
				{
					p2[num4++] = p1[num3++];
				}
				while (--num5 != 0);
				continue;
			}
			uint num6 = num5 >> 5;
			int num7 = (int)(num4 - ((num5 & 0x1F) << 8) - 1);
			if (num6 == 7)
			{
				num6 += p1[num3++];
			}
			num7 -= p1[num3++];
			if (num4 + num6 + 2 > num2)
			{
				return 0;
			}
			if (num7 < 0)
			{
				return 0;
			}
			p2[num4++] = p2[num7++];
			p2[num4++] = p2[num7++];
			do
			{
				p2[num4++] = p2[num7++];
			}
			while (--num6 != 0);
		}
		while (num3 < num);
		return (int)num4;
	}
}
