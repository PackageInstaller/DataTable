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

	public static uint Compute(byte[] _1, int _1, int _1)
	{
		uint num = uint.MaxValue;
		while (_1 >= 16)
		{
			uint num2 = Table[768 + _1[_1 + 12]] ^ Table[512 + _1[_1 + 13]] ^ Table[256 + _1[_1 + 14]] ^ Table[_1[_1 + 15]];
			uint num3 = Table[1792 + _1[_1 + 8]] ^ Table[1536 + _1[_1 + 9]] ^ Table[1280 + _1[_1 + 10]] ^ Table[1024 + _1[_1 + 11]];
			uint num4 = Table[2816 + _1[_1 + 4]] ^ Table[2560 + _1[_1 + 5]] ^ Table[2304 + _1[_1 + 6]] ^ Table[2048 + _1[_1 + 7]];
			num = Table[3840 + ((byte)num ^ _1[_1])] ^ Table[3584 + ((byte)(num >> 8) ^ _1[_1 + 1])] ^ Table[3328 + ((byte)(num >> 16) ^ _1[_1 + 2])] ^ Table[3072 + ((num >> 24) ^ _1[_1 + 3])] ^ num4 ^ num3 ^ num2;
			_1 += 16;
			_1 -= 16;
		}
		while (--_1 >= 0)
		{
			num = Table[(byte)(num ^ _1[_1++])] ^ (num >> 8);
		}
		return num ^ 0xFFFFFFFFu;
	}
}
