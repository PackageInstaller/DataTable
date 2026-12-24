namespace COSXML.Utils
{
	public class Crc64
	{
		private static ulong[] _table;

		private static object _lock = new object();

		private const int GF2_DIM = 64;

		private static ulong _poly;

		private static void GenStdCrcTable(ulong poly)
		{
			_poly = poly;
			_table = new ulong[256];
			for (uint num = 0u; num < 256; num++)
			{
				ulong num2 = num;
				for (int i = 0; i < 8; i++)
				{
					num2 = (((num2 & 1) != 1) ? (num2 >> 1) : ((num2 >> 1) ^ poly));
				}
				_table[num] = num2;
			}
		}

		private static ulong TableValue(ulong[] table, byte b, ulong crc)
		{
			return (crc >> 8) ^ table[(crc ^ b) & 0xFF];
		}

		public static void Init(ulong poly)
		{
			if (_table != null)
			{
				return;
			}
			lock (_lock)
			{
				if (_table == null)
				{
					GenStdCrcTable(poly);
				}
			}
		}

		public static void InitECMA()
		{
			Init(14514072000185962306uL);
		}

		public static ulong Compute(byte[] bytes, int start, int size, ulong crc = 0uL)
		{
			crc = ~crc;
			for (int i = start; i < start + size; i++)
			{
				crc = TableValue(_table, bytes[i], crc);
			}
			crc = ~crc;
			return crc;
		}

		private static ulong Gf2MatrixTimes(ulong[] mat, ulong vec)
		{
			ulong num = 0uL;
			int num2 = 0;
			while (vec != 0L)
			{
				if ((vec & 1) == 1)
				{
					num ^= mat[num2];
				}
				vec >>= 1;
				num2++;
			}
			return num;
		}

		private static void Gf2MatrixSquare(ulong[] square, ulong[] mat)
		{
			for (int i = 0; i < 64; i++)
			{
				square[i] = Gf2MatrixTimes(mat, mat[i]);
			}
		}

		public static ulong Combine(ulong crc1, ulong crc2, long len2)
		{
			if (len2 == 0L)
			{
				return crc1;
			}
			ulong[] array = new ulong[64];
			ulong[] array2 = new ulong[64];
			array2[0] = _poly;
			ulong num = 1uL;
			for (int i = 1; i < 64; i++)
			{
				array2[i] = num;
				num <<= 1;
			}
			Gf2MatrixSquare(array, array2);
			Gf2MatrixSquare(array2, array);
			do
			{
				Gf2MatrixSquare(array, array2);
				if ((len2 & 1) == 1)
				{
					crc1 = Gf2MatrixTimes(array, crc1);
				}
				len2 >>= 1;
				if (len2 == 0L)
				{
					break;
				}
				Gf2MatrixSquare(array2, array);
				if ((len2 & 1) == 1)
				{
					crc1 = Gf2MatrixTimes(array2, crc1);
				}
				len2 >>= 1;
			}
			while (len2 != 0L);
			crc1 ^= crc2;
			return crc1;
		}

		public static string GetFileCrc64(string localFile)
		{
			InitECMA();
			using FileStream fileStream = File.Open(localFile, FileMode.Open);
			byte[] array = new byte[2048];
			ulong num = 0uL;
			int num2;
			while ((num2 = fileStream.Read(array, 0, array.Length)) > 0)
			{
				ulong num3 = Compute(array, 0, num2, 0uL);
				num = ((num != 0L) ? Combine(num, num3, num2) : num3);
			}
			return num.ToString();
		}

		public static bool CompareCrc64(string localFile, string crc64ecma)
		{
			InitECMA();
			_ = string.Empty;
			using FileStream fileStream = File.Open(localFile, FileMode.Open);
			byte[] array = new byte[2048];
			ulong num = 0uL;
			int num2;
			while ((num2 = fileStream.Read(array, 0, array.Length)) > 0)
			{
				ulong num3 = Compute(array, 0, num2, 0uL);
				num = ((num != 0L) ? Combine(num, num3, num2) : num3);
			}
			return num.ToString() == crc64ecma;
		}
	}
}
