namespace GameDevWare.Dynamic.Expressions.CSharp
{
	internal class StringUtils
	{
		public static string UnescapeAndUnquote(string stringToUnescape)
		{
			if (stringToUnescape == null)
			{
				throw new ArgumentNullException("stringToUnescape");
			}
			int num = 0;
			int num2 = stringToUnescape.Length;
			bool flag = false;
			string text = stringToUnescape;
			if (stringToUnescape.Length > 0 && (stringToUnescape[0] == '"' || stringToUnescape[0] == '\''))
			{
				num++;
				num2 -= 2;
				flag = stringToUnescape[0] == '\'';
			}
			if (num != 0 || num2 != stringToUnescape.Length || stringToUnescape.IndexOf('\\') >= 0)
			{
				StringBuilder stringBuilder = new StringBuilder(num2);
				int startIndex = num;
				int num3 = 0;
				int num4 = num + num2;
				for (int i = num; i < num4; i++)
				{
					if (stringToUnescape[i] == '\\')
					{
						int num5 = 1;
						if (num3 != 0)
						{
							stringBuilder.Append(stringToUnescape, startIndex, num3);
							num3 = 0;
						}
						char c = stringToUnescape[i + 1];
						switch (c)
						{
						case 'n':
							stringBuilder.Append('\n');
							break;
						case 'r':
							stringBuilder.Append('\r');
							break;
						case 'b':
							stringBuilder.Append('\b');
							break;
						case 'f':
							stringBuilder.Append('\f');
							break;
						case 't':
							stringBuilder.Append('\t');
							break;
						case '\\':
							stringBuilder.Append('\\');
							break;
						case '\'':
							stringBuilder.Append('\'');
							break;
						case '"':
							stringBuilder.Append('"');
							break;
						case 'u':
							stringBuilder.Append((char)HexStringToUInt32(stringToUnescape, i + 2, 4));
							num5 = 5;
							break;
						case 'x':
							stringBuilder.Append((char)HexStringToUInt32(stringToUnescape, i + 2, 2));
							num5 = 3;
							break;
						case '0':
						case '1':
						case '2':
						case '3':
						case '4':
						case '5':
						case '6':
						case '7':
						case '8':
						case '9':
							stringBuilder.Append((char)StringToInt32(stringToUnescape, i + 1, 3));
							num5 = 3;
							break;
						default:
							throw new InvalidOperationException(string.Format(Resources.EXCEPTION_STRINGUTILS_UNEXPECTEDESCAPESEQ, "//" + c));
						}
						startIndex = i + num5 + 1;
						i += num5;
					}
					else
					{
						num3++;
					}
				}
				if (num3 != 0)
				{
					stringBuilder.Append(stringToUnescape, startIndex, num3);
				}
				text = stringBuilder.ToString();
			}
			if (flag && string.IsNullOrEmpty(text) && text.Length != 1)
			{
				throw new InvalidOperationException(Resources.EXCEPTION_TOKENIZER_INVALIDCHARLITERAL);
			}
			return text;
		}

		private static int StringToInt32(string value, int offset, int count, IFormatProvider formatProvider = null)
		{
			uint num = 0u;
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				char c = value[offset + i];
				if (i == 0 && c == '-')
				{
					flag = true;
					continue;
				}
				if (c < '0' || c > '9')
				{
					throw new FormatException();
				}
				checked
				{
					num = 10 * num + (unchecked((uint)c) - 48u);
				}
			}
			if (flag)
			{
				return (int)(0 - num);
			}
			return (int)num;
		}

		private static uint HexStringToUInt32(string value, int offset, int count)
		{
			uint num = 0u;
			for (int i = 0; i < count; i++)
			{
				char c = value[offset + i];
				uint num2 = 0u;
				if (c >= '0' && c <= '9')
				{
					num2 = (uint)(c - 48);
				}
				else if (c >= 'a' && c <= 'f')
				{
					num2 = (uint)(10 + (c - 97));
				}
				else
				{
					if (c < 'A' || c > 'F')
					{
						throw new FormatException();
					}
					num2 = (uint)(10 + (c - 65));
				}
				num = 16 * num + num2;
			}
			return num;
		}
	}
}
