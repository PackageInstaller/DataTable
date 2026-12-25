namespace FlyingWormConsole3.LiteNetLib.Utils;

public static class CRC32C
{
	public const int ChecksumSize = 4;

	private const uint Poly = 2197175160u;

	private static readonly uint[] Table;

	static CRC32C()
	{
		Table = new uint[4096];
		for (uint num = 0u; num < 256; num++)
		{
			uint num2 = num;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					num2 = (((num2 & 1) == 1) ? (0x82F63B78u ^ (num2 >> 1)) : (num2 >> 1));
				}
				Table[i * 256 + num] = num2;
			}
		}
	}

	public static uint Compute(byte[] p1, int p2, int p3)
	{
		uint num = uint.MaxValue;
		while (p3 >= 16)
		{
			uint num2 = Table[768 + p1[p2 + 12]] ^ Table[512 + p1[p2 + 13]] ^ Table[256 + p1[p2 + 14]] ^ Table[p1[p2 + 15]];
			uint num3 = Table[1792 + p1[p2 + 8]] ^ Table[1536 + p1[p2 + 9]] ^ Table[1280 + p1[p2 + 10]] ^ Table[1024 + p1[p2 + 11]];
			uint num4 = Table[2816 + p1[p2 + 4]] ^ Table[2560 + p1[p2 + 5]] ^ Table[2304 + p1[p2 + 6]] ^ Table[2048 + p1[p2 + 7]];
			num = Table[3840 + ((byte)num ^ p1[p2])] ^ Table[3584 + ((byte)(num >> 8) ^ p1[p2 + 1])] ^ Table[3328 + ((byte)(num >> 16) ^ p1[p2 + 2])] ^ Table[3072 + ((num >> 24) ^ p1[p2 + 3])] ^ num4 ^ num3 ^ num2;
			p2 += 16;
			p3 -= 16;
		}
		while (--p3 >= 0)
		{
			num = Table[(byte)(num ^ p1[p2++])] ^ (num >> 8);
		}
		return num ^ 0xFFFFFFFFu;
	}
}
