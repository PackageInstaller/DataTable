namespace GCloud
{
	internal class ByteConverter
	{
		public static byte[] ReverseBytes(byte[] inArray)
		{
			int num = inArray.Length - 1;
			for (int i = 0; i < inArray.Length / 2; i++)
			{
				byte b = inArray[i];
				inArray[i] = inArray[num];
				inArray[num] = b;
				num--;
			}
			return inArray;
		}

		public static short ReverseEndian(short value)
		{
			if (BitConverter.IsLittleEndian)
			{
				return IPAddress.NetworkToHostOrder(value);
			}
			return value;
		}

		public static ushort ReverseEndian(ushort value)
		{
			if (BitConverter.IsLittleEndian)
			{
				return (ushort)IPAddress.NetworkToHostOrder((short)value);
			}
			return value;
		}

		public static int ReverseEndian(int value)
		{
			if (BitConverter.IsLittleEndian)
			{
				return IPAddress.NetworkToHostOrder(value);
			}
			return value;
		}

		public static uint ReverseEndian(uint value)
		{
			if (BitConverter.IsLittleEndian)
			{
				return (uint)IPAddress.NetworkToHostOrder((int)value);
			}
			return value;
		}

		public static long ReverseEndian(long value)
		{
			if (BitConverter.IsLittleEndian)
			{
				return IPAddress.NetworkToHostOrder(value);
			}
			return value;
		}

		public static ulong ReverseEndian(ulong value)
		{
			if (BitConverter.IsLittleEndian)
			{
				return (ulong)IPAddress.NetworkToHostOrder((long)value);
			}
			return value;
		}

		public static string Bytes2String(byte[] bytes)
		{
			string text = "";
			int i;
			for (i = 0; i < bytes.Length && bytes[i] != 0; i++)
			{
			}
			byte[] array = new byte[i];
			Array.Copy(bytes, array, array.Length);
			List<int> list = new List<int>();
			for (int j = 0; j < array.Length - 1 && array[j] != 0; j++)
			{
				if (array[j] == 20)
				{
					list.Add(j);
					j++;
				}
			}
			if (list.Count > 0)
			{
				if (list[0] > 0)
				{
					text += Encoding.UTF8.GetString(array, 0, list[0]);
				}
				string text2 = text;
				char c = (char)array[list[0]];
				text = text2 + c;
				string text3 = text;
				c = (char)array[list[0] + 1];
				text = text3 + c;
			}
			for (int k = 1; k < list.Count; k++)
			{
				int num = list[k] - list[k - 1] - 2;
				if (num > 0)
				{
					text += Encoding.UTF8.GetString(array, list[k - 1] + 2, num);
				}
				string text4 = text;
				char c = (char)array[list[k]];
				text = text4 + c;
				string text5 = text;
				c = (char)array[list[k] + 1];
				text = text5 + c;
			}
			int num2 = 0;
			if (list.Count > 0)
			{
				num2 = list[list.Count - 1] + 2;
			}
			if (num2 < array.Length)
			{
				text += Encoding.UTF8.GetString(array, num2, array.Length - num2);
			}
			return text;
		}

		public static bool IsCharValidate(char ch)
		{
			byte b = (byte)(((int)ch >> 8) & 0xFF);
			byte b2 = (byte)(ch & 0xFF);
			if (b == 0 && (b2 & 0x80) != 0)
			{
				return false;
			}
			return true;
		}

		public static byte[] String2Bytes(string strInput)
		{
			if (strInput == null)
			{
				return null;
			}
			return Encoding.UTF8.GetBytes(strInput);
		}
	}
}
