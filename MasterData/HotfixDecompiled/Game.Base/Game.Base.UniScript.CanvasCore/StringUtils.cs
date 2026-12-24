namespace Game.Base.UniScript.CanvasCore
{
	public static class StringUtils
	{
		public const string SPACE = " ";

		public const string ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

		public static readonly char[] CHAR_SPACE_ARRAY;

		private static readonly ConcurrentDictionary<string, string> splitCaseCache;

		public static string SplitCamelCase(this string s)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00a5;
			IL_00a5:
			num = 4;
			goto IL_000b;
			IL_000b:
			ConcurrentDictionary<string, string> concurrentDictionary = default;
			object obj = default;
			object obj2 = default;
			string value = default;
			string result = default;
			int num2 = default;
			while (true)
			{
				ConcurrentDictionary<string, string> concurrentDictionary2;
				object obj3;
				object obj4;
				switch (num)
				{
				case 4:
					if (string.IsNullOrEmpty(s))
					{
						return s;
					}
					num = 5;
					continue;
				case 0:
					concurrentDictionary2 = concurrentDictionary;
					obj3 = obj;
					obj4 = obj2;
					TraceRt.WS((49200815));
					goto IL_0169;
				case 2:
					value = ((string)(Regex.Replace((string)(value), (string)("(?<=[a-z])([A-Z])"), (string)(" $1")))).CapitalizeFirst().Trim();
					concurrentDictionary2 = splitCaseCache;
					obj3 = s;
					obj4 = (result = value);
					if (TraceRt.On)
					{
						obj2 = obj4;
						obj = obj3;
						concurrentDictionary = concurrentDictionary2;
						num = 0;
						continue;
					}
					goto IL_0169;
				case 5:
					if (!splitCaseCache.TryGetValue(s, out value))
					{
						num = 7;
						continue;
					}
					return value;
				case 1:
					value = value.Substring(num2 + (1));
					goto IL_00fc;
				case 7:
					value = s;
					num2 = value.IndexOf((char)ExprUtility.Multiply((961009273), (-355420265)));
					if (num2 <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					goto IL_00fc;
				case 3:
					{
						concurrentDictionary[(string)obj] = (string)obj2;
						return result;
					}
					IL_00fc:
					num = 2;
					continue;
					IL_0169:
					obj2 = obj4;
					obj = obj3;
					concurrentDictionary = concurrentDictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((271831211));
			goto IL_00a5;
		}

		public static string CapitalizeFirst(this string s)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(s))
					{
						return s;
					}
					break;
				case 0:
					return ZString.Concat((string)(((IEnumerable<char>)(s)).First().ToString().ToUpper()), (string)(s.Substring(1)));
				}
				num = 0;
			}
		}

		public static string CapLength(this string s, int max)
		{
						goto __obf_state_218_default;
			__obf_state_218_default:
				if (!string.IsNullOrEmpty(s))
				{
					goto __obf_state_218_0;
				}
				goto IL_0040;
			__obf_state_218_2:
				if (max <= 3)
				{
					goto IL_0040;
				}
				goto __obf_state_218_1;
			__obf_state_218_0:
				if (s.Length > max)
				{
					goto __obf_state_218_2;
				}
				goto IL_0040;
			__obf_state_218_1:
				{
					return s.Substring(0, ExprUtility.Subtract((TSMath.Min((s.Length), (max))), (3))) + "...";
				}
			IL_0040:
				return s;


		}

		public static string GetCapitals(this string s)
		{
			int num = 6;
			string text = default;
			string text2 = default;
			int num2 = default;
			char c = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = "";
					text2 = s;
					num2 = 0;
					goto IL_0056;
				case 0:
					num = ((num2 < text2.Length) ? 2 : 3);
					break;
				case 4:
					text += c;
					goto IL_0079;
				default:
					if (string.IsNullOrEmpty(s))
					{
						return string.Empty;
					}
					num = 1;
					break;
				case 2:
					c = text2[num2];
					if (char.IsUpper(c))
					{
						num = 4;
						break;
					}
					goto IL_0079;
				case 5:
					num2 += 1;
					goto IL_0056;
				case 3:
					{
						return text.Trim();
					}
					IL_0056:
					num = 0;
					break;
					IL_0079:
					num = 5;
					break;
				}
			}
		}

		public static string FormatError(this string input)
		{
			return ZString.Format((string)("<color=#ff6457>* {0} *</color>"), (string)(input));
		}

		public static string GetAlphabetLetter(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return index.ToString();
				case 3:
					num = ((index < "ABCDEFGHIJKLMNOPQRSTUVWXYZ".Length) ? 2 : 1);
					continue;
				case 2:
					return "ABCDEFGHIJKLMNOPQRSTUVWXYZ"[index].ToString();
				}
				if (index < 0)
				{
					return null;
				}
				num = 3;
			}
		}

		public static string GetStringWithinOuter(this string input, char from, char to)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_219_default;
			__obf_state_219_default:
				num2 = input.IndexOf(from) + ExprUtility.Xor((-2097817526), (-2097817525));
				num3 = input.LastIndexOf(to);
				if (num2 >= 0)
				{
					goto __obf_state_219_0;
				}
				goto IL_002a;
			__obf_state_219_0:
				if (num3 >= num2)
				{
					goto __obf_state_219_1;
				}
				goto IL_002a;
			__obf_state_219_1:
				{
					return input.Substring(num2, num3 - num2);
				}
			IL_002a:
				return null;


		}

		public static string GetStringWithinInner(this string input, char from, char to)
		{
			int num4 = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_220_default;
			__obf_state_220_4:
				if (num4 >= input.Length)
				{
					goto IL_0095;
				}
				goto __obf_state_220_3;
			__obf_state_220_7:
				num4 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00fd;
			__obf_state_220_6:
				if (num3 >= num2)
				{
					goto __obf_state_220_0;
				}
				goto IL_006e;
			__obf_state_220_1:
				if (input[num4] == from)
				{
					num2 = num4;
				}
				goto __obf_state_220_7;
			__obf_state_220_3:
				if (num4 <= num3)
				{
					goto __obf_state_220_1;
				}
				goto IL_0095;
			__obf_state_220_default:
				num3 = input.IndexOf(to);
				num2 = -2147483648;
				num4 = 0;
				goto IL_00fd;
			__obf_state_220_2:
				num2 = ExprUtility.Add((num2), (1));
				if (num2 >= 0)
				{
					goto __obf_state_220_6;
				}
				goto IL_006e;
			__obf_state_220_0:
				{
					return input.Substring(num2, ExprUtility.Subtract((num3), (num2)));
				}
			IL_0095:
				goto __obf_state_220_2;
			IL_00fd:
				goto __obf_state_220_4;
			IL_006e:
				return null;


		}

		public static string ReplaceWithin(this string text, char startChar, char endChar, Func<string, string> Process)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00f6;
			IL_00f6:
			num = 3;
			goto IL_000c;
			IL_000c:
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					text2 = text;
					num3 = 0;
					goto IL_0039;
				case 0:
					if ((num3 = text2.IndexOf(startChar, num3)) != -1)
					{
						num = 1;
						continue;
					}
					return text2;
				case 1:
					{
						int num2 = text2.Substring(ExprUtility.Add((num3), (1))).IndexOf(endChar);
						string arg = text2.Substring(num3 + (1), num2);
						string oldValue = text2.Substring(num3, num2 + 2);
						string newValue = Process(arg);
						text2 = text2.Replace(oldValue, newValue);
						num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0039;
					}
					IL_0039:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((269233073));
			goto IL_00f6;
		}

		public static bool SearchMatch(string input, string leafName, string categoryName = "")
		{
			int num;
			if (input != null && leafName != null)
			{
				if (categoryName == null)
				{
					categoryName = string.Empty;
				}
				num = 11;
			}
			else
			{
				num = 7;
			}
			string value2 = default;
			string text = default;
			string text3 = default;
			int num2 = default;
			string[] array = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (leafName.Length <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_031f;
				case 5:
					value2 = null;
					if (ReflectionTools.op_CSharpAliases.TryGetValue(input, out value2))
					{
						num = 10;
						break;
					}
					goto IL_031f;
				case 0:
					num = ((((IEnumerable<char>)(input)).LastOrDefault() == ExprUtility.Xor((-1358065151), (-1358065105))) ? 12 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					text = text.Substring(ExprUtility.Add((text.IndexOf(text3)), (text3.Length)));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0169;
				case 3:
					if (input.Length <= 2)
					{
						num = 5;
						break;
					}
					goto IL_031f;
				case 16:
					text3 = array[num2];
					num = (text.Contains(text3) ? 15 : 14);
					break;
				case 2:
					return input == leafName;
				case 6:
					return (byte)(0) != 0;
				case 9:
					input = input.ToUpper();
					leafName = leafName.ToUpper().Replace(" ", string.Empty);
					categoryName = categoryName.ToUpper().Replace(" ", string.Empty);
					text2 = ZString.Concat((string)(categoryName), (string)("/"), (string)(leafName));
					array = input.Replace((char)ExprUtility.Xor((-1358065151), (-1358065105)), (char)32).Split(CHAR_SPACE_ARRAY, (StringSplitOptions)ExprUtility.Xor((-2097817526), (-2097817525)));
					num = ((array.Length != 0) ? 0 : 6);
					break;
				case 4:
					num = ((input.Length > ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 2);
					break;
				case 8:
					text = text2;
					num2 = 0;
					goto IL_0169;
				case 12:
					return categoryName.Contains(array[0]);
				case 14:
					return (byte)(0) != 0;
				case 10:
					return value2 == leafName;
				case 1:
					num = ((num2 < array.Length) ? 16 : 13);
					break;
				case 13:
					{
						string value = array[array.Length - (1)];
						return leafName.Contains(value);
					}
					IL_0169:
					num = 1;
					break;
					IL_031f:
					num = 4;
					break;
				}
			}
		}

		public static string ToStringAdvanced(this object o)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0050;
			IL_0050:
			num = 2;
			goto IL_000b;
			IL_000b:
			Type type = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					type = o.GetType();
					if (((Type)(type)).RTIsSubclassOf((Type)(typeof(Enum))))
					{
						num = 0;
						continue;
					}
					goto IL_00c7;
				case 5:
					if (o.ToString().Contains((char)(44)))
					{
						return "Mixed...";
					}
					goto IL_00c7;
				case 8:
					return ZString.Format((string)("\"{0}\""), (string)((string)o));
				case 6:
					if (o.ToString() == "-1")
					{
						return "Everything";
					}
					num = 5;
					continue;
				case 2:
					if (o != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c1;
				case 9:
					if (o.ToString() == "0")
					{
						return "Nothing";
					}
					num = 6;
					continue;
				case 0:
					if (((Type)(type)).RTIsDefined<FlagsAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						num = 9;
						continue;
					}
					goto IL_00c7;
				case 1:
					if (!o.Equals(null))
					{
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 3:
					num = ((o is string) ? 8 : 4);
					continue;
				case 10:
					{
						return o.ToString();
					}
					IL_00c1:
					return "NULL";
					IL_00c7:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((31378413));
			goto IL_0050;
		}

		static StringUtils()
		{
			char[] array = new char[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = (char)32;
			CHAR_SPACE_ARRAY = array;
			splitCaseCache = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
		}
	}
}
