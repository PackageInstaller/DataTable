namespace RemoteFileExplorer.DbgGw
{
	public static class GwJson
	{
		private const int MaxDepth = 32;

		public static Dictionary<string, object> ParseObject(byte[] utf8)
		{
			return ParseObject(Encoding.UTF8.GetString(utf8 ?? new byte[0]));
		}

		public static Dictionary<string, object> ParseObject(string s)
		{
			int p = 0;
			SkipWs(s, ref p);
			Dictionary<string, object> obj = ParseValue(s, ref p, 0) as Dictionary<string, object>;
			SkipWs(s, ref p);
			if (obj == null || p != s.Length)
			{
				throw new FormatException("json: expect single object");
			}
			return obj;
		}

		public static byte[] Bytes(Dictionary<string, object> obj)
		{
			return Encoding.UTF8.GetBytes(Write(obj));
		}

		public static string Write(object v)
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			WriteValue(stringBuilder, v, 0);
			return stringBuilder.ToString();
		}

		public static string Str(Dictionary<string, object> d, string k, string def = null)
		{
			if (d == null || !d.TryGetValue(k, out var value) || !(value is string))
			{
				return def;
			}
			return (string)value;
		}

		public static long Long(Dictionary<string, object> d, string k, long def = 0L)
		{
			if (d == null || !d.TryGetValue(k, out var value))
			{
				return def;
			}
			if (value is long)
			{
				return (long)value;
			}
			if (value is double)
			{
				return (long)(double)value;
			}
			return def;
		}

		public static double Num(Dictionary<string, object> d, string k, double def = 0.0)
		{
			if (d == null || !d.TryGetValue(k, out var value))
			{
				return def;
			}
			if (value is long)
			{
				return (long)value;
			}
			if (value is double)
			{
				return (double)value;
			}
			return def;
		}

		public static bool Bool(Dictionary<string, object> d, string k, bool def = false)
		{
			if (d == null || !d.TryGetValue(k, out var value) || !(value is bool))
			{
				return def;
			}
			return (bool)value;
		}

		public static bool IsInt(Dictionary<string, object> d, string k)
		{
			if (d != null && d.TryGetValue(k, out var value))
			{
				return value is long;
			}
			return false;
		}

		public static List<object> List(Dictionary<string, object> d, string k)
		{
			if (d == null || !d.TryGetValue(k, out var value))
			{
				return null;
			}
			return value as List<object>;
		}

		public static Dictionary<string, object> Obj(Dictionary<string, object> d, string k)
		{
			if (d == null || !d.TryGetValue(k, out var value))
			{
				return null;
			}
			return value as Dictionary<string, object>;
		}

		public static string[] StrArray(Dictionary<string, object> d, string k)
		{
			List<object> list = List(d, k);
			if (list == null)
			{
				return null;
			}
			string[] array = new string[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list[i] as string;
				if (array[i] == null)
				{
					return null;
				}
			}
			return array;
		}

		private static void SkipWs(string s, ref int p)
		{
			while (p < s.Length && (s[p] == ' ' || s[p] == '\t' || s[p] == '\r' || s[p] == '\n'))
			{
				p++;
			}
		}

		private static object ParseValue(string s, ref int p, int depth)
		{
			if (depth > 32)
			{
				throw new FormatException("json: too deep");
			}
			SkipWs(s, ref p);
			if (p >= s.Length)
			{
				throw new FormatException("json: eof");
			}
			char c = s[p];
			switch (c)
			{
			case '{':
				return ParseObj(s, ref p, depth);
			case '[':
				return ParseArr(s, ref p, depth);
			case '"':
				return ParseStr(s, ref p);
			case 't':
				if (string.CompareOrdinal(s, p, "true", 0, 4) == 0)
				{
					p += 4;
					return true;
				}
				break;
			}
			if (c == 'f' && string.CompareOrdinal(s, p, "false", 0, 5) == 0)
			{
				p += 5;
				return false;
			}
			if (c == 'n' && string.CompareOrdinal(s, p, "null", 0, 4) == 0)
			{
				p += 4;
				return null;
			}
			return ParseNum(s, ref p);
		}

		private static Dictionary<string, object> ParseObj(string s, ref int p, int depth)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			p++;
			SkipWs(s, ref p);
			if (p < s.Length && s[p] == '}')
			{
				p++;
				return dictionary;
			}
			while (true)
			{
				SkipWs(s, ref p);
				if (p >= s.Length || s[p] != '"')
				{
					throw new FormatException("json: expect key");
				}
				string key = ParseStr(s, ref p);
				SkipWs(s, ref p);
				if (p >= s.Length || s[p] != ':')
				{
					throw new FormatException("json: expect ':'");
				}
				p++;
				dictionary[key] = ParseValue(s, ref p, depth + 1);
				SkipWs(s, ref p);
				if (p >= s.Length)
				{
					throw new FormatException("json: eof in object");
				}
				if (s[p] != ',')
				{
					break;
				}
				p++;
			}
			if (s[p] == '}')
			{
				p++;
				return dictionary;
			}
			throw new FormatException("json: expect ',' or '}'");
		}

		private static List<object> ParseArr(string s, ref int p, int depth)
		{
			List<object> list = new List<object>();
			p++;
			SkipWs(s, ref p);
			if (p < s.Length && s[p] == ']')
			{
				p++;
				return list;
			}
			while (true)
			{
				list.Add(ParseValue(s, ref p, depth + 1));
				SkipWs(s, ref p);
				if (p >= s.Length)
				{
					throw new FormatException("json: eof in array");
				}
				if (s[p] != ',')
				{
					break;
				}
				p++;
			}
			if (s[p] == ']')
			{
				p++;
				return list;
			}
			throw new FormatException("json: expect ',' or ']'");
		}

		private static string ParseStr(string s, ref int p)
		{
			StringBuilder stringBuilder = new StringBuilder();
			p++;
			while (p < s.Length)
			{
				char c = s[p++];
				switch (c)
				{
				case '"':
					return stringBuilder.ToString();
				default:
					stringBuilder.Append(c);
					continue;
				case '\\':
					break;
				}
				if (p >= s.Length)
				{
					break;
				}
				switch (s[p++])
				{
				case '"':
					stringBuilder.Append('"');
					break;
				case '\\':
					stringBuilder.Append('\\');
					break;
				case '/':
					stringBuilder.Append('/');
					break;
				case 'b':
					stringBuilder.Append('\b');
					break;
				case 'f':
					stringBuilder.Append('\f');
					break;
				case 'n':
					stringBuilder.Append('\n');
					break;
				case 'r':
					stringBuilder.Append('\r');
					break;
				case 't':
					stringBuilder.Append('\t');
					break;
				case 'u':
					if (p + 4 > s.Length)
					{
						throw new FormatException("json: bad \\u");
					}
					stringBuilder.Append((char)int.Parse(s.Substring(p, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
					p += 4;
					break;
				default:
					throw new FormatException("json: bad escape");
				}
			}
			throw new FormatException("json: unterminated string");
		}

		private static object ParseNum(string s, ref int p)
		{
			int num = p;
			bool flag = false;
			if (p < s.Length && s[p] == '-')
			{
				p++;
			}
			while (p < s.Length)
			{
				char c = s[p];
				if (c >= '0' && c <= '9')
				{
					p++;
					continue;
				}
				if (c != '.' && c != 'e' && c != 'E' && c != '+' && c != '-')
				{
					break;
				}
				flag = true;
				p++;
			}
			string text = s.Substring(num, p - num);
			if (text.Length == 0 || text == "-")
			{
				throw new FormatException("json: bad token");
			}
			if (!flag && long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
		}

		private static void WriteValue(StringBuilder sb, object v, int depth)
		{
			if (depth > 32)
			{
				throw new FormatException("json: too deep");
			}
			if (v == null)
			{
				sb.Append("null");
			}
			else if (v is string)
			{
				WriteStr(sb, (string)v);
			}
			else if (v is bool)
			{
				sb.Append(((bool)v) ? "true" : "false");
			}
			else if (v is int || v is long || v is uint || v is ulong || v is short || v is ushort || v is byte)
			{
				sb.Append(Convert.ToString(v, CultureInfo.InvariantCulture));
			}
			else if (v is float || v is double)
			{
				sb.Append(Convert.ToDouble(v).ToString("R", CultureInfo.InvariantCulture));
			}
			else if (v is IDictionary<string, object> dictionary)
			{
				sb.Append('{');
				bool flag = true;
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					if (!flag)
					{
						sb.Append(',');
					}
					flag = false;
					WriteStr(sb, item.Key);
					sb.Append(':');
					WriteValue(sb, item.Value, depth + 1);
				}
				sb.Append('}');
			}
			else if (v is IEnumerable enumerable)
			{
				sb.Append('[');
				bool flag2 = true;
				foreach (object item2 in enumerable)
				{
					if (!flag2)
					{
						sb.Append(',');
					}
					flag2 = false;
					WriteValue(sb, item2, depth + 1);
				}
				sb.Append(']');
			}
			else
			{
				WriteStr(sb, v.ToString());
			}
		}

		private static void WriteStr(StringBuilder sb, string s)
		{
			sb.Append('"');
			foreach (char c in s)
			{
				switch (c)
				{
				case '"':
					sb.Append("\\\"");
					continue;
				case '\\':
					sb.Append("\\\\");
					continue;
				case '\n':
					sb.Append("\\n");
					continue;
				case '\r':
					sb.Append("\\r");
					continue;
				case '\t':
					sb.Append("\\t");
					continue;
				}
				if (c < ' ')
				{
					StringBuilder stringBuilder = sb.Append("\\u");
					int num = c;
					stringBuilder.Append(num.ToString("x4"));
				}
				else
				{
					sb.Append(c);
				}
			}
			sb.Append('"');
		}
	}
}
