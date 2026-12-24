namespace ET
{
	public static class StringHelper
	{
		public static IEnumerable<byte> ToBytes(this string str)
		{
			if (WrappersManagerImpl.IsPatched(412))
			{
				return WrappersManagerImpl.GetPatch(412).__Gen_Wrap_164(str);
			}
			return Encoding.Default.GetBytes(str);
		}

		public static byte[] ToByteArray(this string str)
		{
			if (WrappersManagerImpl.IsPatched(413))
			{
				return WrappersManagerImpl.GetPatch(413).__Gen_Wrap_8(str);
			}
			return Encoding.Default.GetBytes(str);
		}

		public static byte[] ToUtf8(this string str)
		{
			if (WrappersManagerImpl.IsPatched(414))
			{
				return WrappersManagerImpl.GetPatch(414).__Gen_Wrap_8(str);
			}
			return Encoding.UTF8.GetBytes(str);
		}

		public static byte[] HexToBytes(this string hexString)
		{
			if (WrappersManagerImpl.IsPatched(415))
			{
				return WrappersManagerImpl.GetPatch(415).__Gen_Wrap_8(hexString);
			}
			if (hexString.Length % 2 != 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The binary key cannot have an odd number of digits: {0}", hexString));
			}
			byte[] array = new byte[hexString.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				string text = "";
				text += hexString[i * 2];
				text += hexString[i * 2 + 1];
				array[i] = byte.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			return array;
		}

		public static string Fmt(this string text, params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(416))
			{
				return WrappersManagerImpl.GetPatch(416).__Gen_Wrap_16(text, args);
			}
			return string.Format(text, args);
		}

		public static string ListToString<T>(this List<T> list)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (T item in list)
			{
				stringBuilder.Append(item);
				stringBuilder.Append(",");
			}
			return stringBuilder.ToString();
		}

		public static string ArrayToString<T>(this T[] args)
		{
			if (args == null)
			{
				return "";
			}
			string text = " [";
			for (int i = 0; i < args.Length; i++)
			{
				string text2 = text;
				T val = args[i];
				text = text2 + val;
				if (i != args.Length - 1)
				{
					text += ", ";
				}
			}
			return text + "]";
		}

		public static string ArrayToString<T>(this T[] args, int index, int count)
		{
			if (args == null)
			{
				return "";
			}
			string text = " [";
			for (int i = index; i < count + index; i++)
			{
				string text2 = text;
				T val = args[i];
				text = text2 + val;
				if (i != args.Length - 1)
				{
					text += ", ";
				}
			}
			return text + "]";
		}
	}
}
