namespace ET
{
	public class FrameSyncEncoding
	{
		public static char[] digits = new char[16]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'a', 'b', 'c', 'd', 'e', 'f'
		};

		public static string BytesToHex(byte[] bytes, int size = 0)
		{
			if (WrappersManagerImpl.IsPatched(406))
			{
				return WrappersManagerImpl.GetPatch(406).__Gen_Wrap_159(bytes, size);
			}
			if (bytes == null || bytes.Length == 0)
			{
				return null;
			}
			if (size <= 0 || size > bytes.Length)
			{
				size = bytes.Length;
			}
			char[] array = new char[2 * size];
			for (int i = 0; i < size; i++)
			{
				byte b = bytes[i];
				array[2 * i + 1] = digits[b & 0xF];
				b >>= 4;
				array[2 * i] = digits[b & 0xF];
			}
			return new string(array);
		}

		public static byte[] HexToBytes(string s)
		{
			if (WrappersManagerImpl.IsPatched(407))
			{
				return WrappersManagerImpl.GetPatch(407).__Gen_Wrap_8(s);
			}
			int length = s.Length;
			byte[] array = new byte[length / 2];
			for (int i = 0; i < length; i += 2)
			{
				array[i / 2] = (byte)((CharToValue(s[i]) << 4) + CharToValue(s[i + 1]));
			}
			return array;
		}

		private static byte CharToValue(char ch)
		{
			if (WrappersManagerImpl.IsPatched(408))
			{
				return WrappersManagerImpl.GetPatch(408).__Gen_Wrap_160(ch);
			}
			if (ch >= '0' && ch <= '9')
			{
				return (byte)(ch - 48);
			}
			if (ch >= 'a' && ch <= 'f')
			{
				return (byte)(ch - 97 + 10);
			}
			if (ch >= 'A' && ch <= 'F')
			{
				return (byte)(ch - 65 + 10);
			}
			return 0;
		}

		[IDTag(0)]
		public static int XORCodec(byte[] buffer, int begin, int len, byte[] key)
		{
			if (WrappersManagerImpl.IsPatched(409))
			{
				return WrappersManagerImpl.GetPatch(409).__Gen_Wrap_161(buffer, begin, len, key);
			}
			if (buffer == null || key == null || key.Length == 0)
			{
				return -1;
			}
			if (begin + len >= buffer.Length)
			{
				return -1;
			}
			int num = key.Length;
			int num2 = 0;
			for (num2 = begin; num2 < begin + len; num2++)
			{
				buffer[num2] ^= key[(num2 - begin) % num];
			}
			return num2;
		}

		[IDTag(1)]
		public static int XORCodec(byte[] inBytes, byte[] outBytes, byte[] keyBytes)
		{
			if (WrappersManagerImpl.IsPatched(410))
			{
				return WrappersManagerImpl.GetPatch(410).__Gen_Wrap_162(inBytes, outBytes, keyBytes);
			}
			if (inBytes == null || outBytes == null || keyBytes == null || keyBytes.Length == 0)
			{
				return -1;
			}
			if (outBytes.Length < inBytes.Length)
			{
				return -1;
			}
			int num = keyBytes.Length;
			int num2 = 0;
			for (num2 = 0; num2 < inBytes.Length; num2++)
			{
				outBytes[num2] = (byte)(inBytes[num2] ^ keyBytes[num2 % num]);
			}
			return num2;
		}

		public static ushort CheckSum(byte[] buffer, int size)
		{
			if (WrappersManagerImpl.IsPatched(411))
			{
				return WrappersManagerImpl.GetPatch(411).__Gen_Wrap_163(buffer, size);
			}
			ulong num = 0uL;
			int num2 = 0;
			while (size > 1)
			{
				num += BitConverter.ToUInt16(buffer, num2);
				size -= 2;
				num2 += 2;
			}
			if (size > 0)
			{
				num += buffer[num2];
			}
			while (num >> 16 != 0L)
			{
				num = (num >> 16) + (num & 0xFFFF);
			}
			return (ushort)(~num);
		}
	}
}
