namespace COSXML.Utils
{
	public sealed class URLEncodeUtils
	{
		public const string URLAllowChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.~";

		public static string EncodePathOfURL(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			char value = '/';
			int num = 0;
			int length = path.Length;
			int num2 = path.IndexOf(value, num);
			StringBuilder stringBuilder = new StringBuilder();
			while (num2 != -1 && num < length)
			{
				if (num != num2)
				{
					stringBuilder.Append(Encode(path.Substring(num, num2 - num)));
				}
				stringBuilder.Append(value);
				num = num2 + 1;
				num2 = path.IndexOf(value, num);
			}
			if (num < length)
			{
				stringBuilder.Append(Encode(path.Substring(num)));
			}
			return stringBuilder.ToString();
		}

		public static string Encode(string value)
		{
			return Encode(value, Encoding.UTF8);
		}

		public static string Encode(string value, Encoding encoding)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(value.Length * 2);
			byte[] bytes = encoding.GetBytes(value);
			foreach (byte b in bytes)
			{
				char value2 = (char)b;
				if ("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.~".IndexOf(value2) != -1)
				{
					stringBuilder.Append(value2);
				}
				else
				{
					stringBuilder.Append('%').Append(string.Format(CultureInfo.InvariantCulture, "{0:X2}", (int)b));
				}
			}
			return stringBuilder.ToString();
		}

		public static string Decode(string valueEncode)
		{
			if (string.IsNullOrEmpty(valueEncode))
			{
				return string.Empty;
			}
			valueEncode.Replace('+', ' ');
			return Uri.UnescapeDataString(valueEncode);
		}
	}
}
