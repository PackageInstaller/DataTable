namespace Obfuz
{
	public static class ConstUtility
	{
		public static int GetInt(byte[] data, int offset)
		{
			return BitConverter.ToInt32(data, offset);
		}

		public static long GetLong(byte[] data, int offset)
		{
			return BitConverter.ToInt64(data, offset);
		}

		public static float GetFloat(byte[] data, int offset)
		{
			return BitConverter.ToSingle(data, offset);
		}

		public static double GetDouble(byte[] data, int offset)
		{
			return BitConverter.ToDouble(data, offset);
		}

		public static string GetString(byte[] data, int offset, int length)
		{
			return Encoding.UTF8.GetString(data, offset, length);
		}

		public static byte[] GetBytes(byte[] data, int offset, int length)
		{
			byte[] array = new byte[length];
			Array.Copy(data, offset, array, 0, length);
			return array;
		}

		public static int[] GetInts(byte[] data, int offset, int byteLength)
		{
			int[] array = new int[byteLength >> 2];
			Buffer.BlockCopy(data, offset, array, 0, byteLength);
			return array;
		}

		public static void InitializeArray(Array array, byte[] data, int offset, int length)
		{
			Buffer.BlockCopy(data, offset, array, 0, length);
		}

		public unsafe static int CastFloatAsInt(float value)
		{
			int* ptr = (int*)(&value);
			return *ptr;
		}

		public unsafe static float CastIntAsFloat(int value)
		{
			float* ptr = (float*)(&value);
			return *ptr;
		}

		public unsafe static long CastDoubleAsLong(double value)
		{
			long* ptr = (long*)(&value);
			return *ptr;
		}

		public unsafe static double CastLongAsDouble(long value)
		{
			double* ptr = (double*)(&value);
			return *ptr;
		}
	}
}
