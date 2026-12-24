namespace Patch
{
	public static class Crc32Util
	{
		private static readonly uint[] s_table = CreateTable();

		private static uint[] CreateTable()
		{
			if (WrappersManagerImpl.IsPatched(139))
			{
				return WrappersManagerImpl.GetPatch(139).__Gen_Wrap_43();
			}
			uint[] array = new uint[256];
			for (uint num = 0u; num < 256; num++)
			{
				uint num2 = num;
				for (int i = 0; i < 8; i++)
				{
					num2 = (((num2 & 1) != 0) ? (0xEDB88320u ^ (num2 >> 1)) : (num2 >> 1));
				}
				array[num] = num2;
			}
			return array;
		}

		public static uint Compute(byte[] data, int offset, int length)
		{
			if (WrappersManagerImpl.IsPatched(124))
			{
				return WrappersManagerImpl.GetPatch(124).__Gen_Wrap_33(data, offset, length);
			}
			if (data == null || length <= 0)
			{
				return 0u;
			}
			uint num = uint.MaxValue;
			int num2 = offset + length;
			for (int i = offset; i < num2; i++)
			{
				num = s_table[(num ^ data[i]) & 0xFF] ^ (num >> 8);
			}
			return num ^ 0xFFFFFFFFu;
		}
	}
}
