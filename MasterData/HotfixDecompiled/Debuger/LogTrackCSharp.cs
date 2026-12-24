public static class LogTrackCSharp
{
	private static string ms_logTrackClass = "FSPDebuger";

	private static string ms_logTrackMacro = "FSPDebuger";

	public const int TabSpaceSize = 4;

	public const int MaxArgCount = 7;

	private static Regex ms_regexFuncHead = new Regex("(public|private|protected)(\\s+(static|override|virtual)\\s+)?((async)?)*\\s*(\\([\\w\\s,<>]+\\)|\\w+(<\\w+>)*(\\[\\])*)\\s+\\w+(<\\w+>)*\\s*\\(([^\\)]+\\s*)?\\)");

	private static Regex ms_regexFuncName = new Regex("\\w+(<\\w+>)*\\s*\\(");

	private static Regex ms_regexFuncParam = new Regex("\\(([^\\)]+\\s*)?\\)");

	private static Regex ms_regexFuncAll = new Regex("(public|private|protected)(\\s+(static|override|virtual)\\s+)?((async)?)*\\s*(\\([\\w\\s,<>]+\\)|\\w+(<\\w+>)*(\\[\\])*)\\s+\\w+(<\\w+>)*\\s*\\(([^\\)]+\\s*)?\\)\\s*\\{[^\\{\\}]*(((?'Open'\\{)[^\\{\\}]*)+((?'-Open'\\})[^\\{\\}]*)+)*(?(Open)(?!))\\}");

	private static Regex ms_regexPropertyAll = new Regex("(public|private|protected)(\\s+(static|override|virtual)\\s+)?\\s*\\w+(<\\w+>)*(\\[\\])*\\s+\\w+\\s*\\{[^\\{\\}]*?(((?'Open'\\{)[^\\{\\}]*)+((?'-Open'\\})[^\\{\\}]*)+)*(?(Open)(?!))\\}", RegexOptions.Singleline);

	private static Regex ms_regexPropertyHead = new Regex("(public|private|protected)(\\s+(static|override|virtual)\\s+)?\\s*\\w+(<\\w+>)*(\\[\\])*\\s+\\w+\\s*\\{");

	private static Regex ms_regexPropertyName = new Regex("\\w+\\s*\\{");

	private static Regex ms_regexGetAccessor = new Regex("\\bget[\\s\\r\\n]*\\{");

	private static Regex ms_regexSetAccessor = new Regex("\\bset[\\s\\r\\n]*\\{");

	private static Regex ms_regexFirstCode = new Regex("[^;]*;");

	private static Regex ms_regexLogTrackCodeIgnore = new Regex("\\b(FSPDebuger)\\s*\\.\\s*IgnoreTrack\\s*\\(([^;]+\\s*)?\\);");

	private static Regex ms_regexLogTrackCode = new Regex("\\b(FSPDebuger)\\s*\\.\\s*LogTrack\\s*\\(([^;]+\\s*)?\\);");

	private static Regex ms_regexLogTrackMacro = new Regex("\\b(FSPDebuger)\\s*\\.\\s*(LogTrack|BeginTrack|EndTrack|EnterTrackFrame)\\s*\\(([^;]+\\s*)?\\);");

	private static Regex ms_regexLeftBrace = new Regex("\\{");

	private static Regex ms_regexValidType = new Regex("\\b(long|ulong|int|uint|short|ushort|byte|float|double|bool)\\s*\\??\\b");

	private static Regex ms_regexSemicolons = new Regex(";");

	private static Regex ms_regexNumber = new Regex("\\d+");

	private static void ResetLogCodeRegex()
	{
		ms_regexLogTrackCodeIgnore = new Regex("\\b(" + ms_logTrackMacro + ")\\s*\\.\\s*IgnoreTrack\\s*\\(([^;]+\\s*)?\\);");
		ms_regexLogTrackCode = new Regex("\\b(" + ms_logTrackClass + ")\\s*\\.\\s*LogTrack\\s*\\(([^;]+\\s*)?\\);");
		ms_regexLogTrackMacro = new Regex("\\b(" + ms_logTrackMacro + ")\\s*\\.\\s*(LogTrack|BeginTrack|EndTrack|EnterTrackFrame)\\s*\\(([^;]+\\s*)?\\);");
	}

	public static void SetLogTrackMacro(string logTrackMacro)
	{
		if (string.IsNullOrEmpty(logTrackMacro))
		{
			logTrackMacro = ms_logTrackClass;
		}
		ms_logTrackMacro = logTrackMacro;
		ResetLogCodeRegex();
	}

	public static void SetLogTrackClass(string logTrackClass)
	{
		if (string.IsNullOrEmpty(logTrackClass))
		{
			Debuger.LogError("不能为空！");
			return;
		}
		ms_logTrackClass = logTrackClass;
		ResetLogCodeRegex();
	}

	public static void InsertLogTrackCode(string baseDir, string subPath)
	{
		bool flag = false;
		string path = baseDir + subPath;
		if (!File.Exists(path))
		{
			return;
		}
		string text = File.ReadAllText(path);
		MatchCollection matchCollection = ms_regexFuncAll.Matches(text);
		for (int num = matchCollection.Count - 1; num >= 0; num--)
		{
			Match match = matchCollection[num];
			Match match2 = ms_regexFuncHead.Match(text, match.Index, match.Length);
			Match match3 = ms_regexLeftBrace.Match(text, match.Index, match.Length);
			if (match3.Success)
			{
				int length = match.Index + match.Length - (match3.Index + match3.Length);
				Match match4 = ms_regexFirstCode.Match(text, match3.Index + match3.Length, length);
				if (match4.Success)
				{
					bool flag2 = ms_regexLogTrackCode.IsMatch(match4.Value);
					bool flag3 = ms_regexLogTrackMacro.IsMatch(match4.Value);
					bool flag4 = ms_regexLogTrackCodeIgnore.IsMatch(match4.Value);
					if (!flag2 && !flag3)
					{
						if (!flag4)
						{
							string logTrackCode = GetLogTrackCode(match2.Value);
							text = text.Insert(match3.Index + match3.Length, logTrackCode);
							flag = true;
						}
					}
					else if (flag3 && !flag2)
					{
						int num2 = Math.Max(0, match4.Index - 100);
						int length2 = match4.Index - num2;
						if (!text.Substring(num2, length2).Contains("if(" + ms_logTrackClass + ".EnableLogTrackInternal)"))
						{
							string value = "if(" + ms_logTrackClass + ".EnableLogTrackInternal)";
							text = text.Insert(match4.Index, value);
							flag = true;
						}
					}
				}
			}
		}
		MatchCollection matchCollection2 = ms_regexSetAccessor.Matches(text);
		for (int num3 = matchCollection2.Count - 1; num3 >= 0; num3--)
		{
			Match match5 = matchCollection2[num3];
			int index = match5.Index;
			int num4 = Math.Max(0, index - 20);
			if (!text.Substring(num4, index - num4).Contains("=>"))
			{
				Match match6 = FindPropertyForAccessor(text, match5.Index);
				if (match6 != null)
				{
					Match match7 = ms_regexPropertyHead.Match(text, match6.Index, match6.Length);
					if (match7.Success)
					{
						flag |= InsertLogTrackCodeIntoAccessor(ref text, match7.Value, match5, match6, "set");
					}
				}
			}
		}
		MatchCollection matchCollection3 = ms_regexGetAccessor.Matches(text);
		for (int num5 = matchCollection3.Count - 1; num5 >= 0; num5--)
		{
			Match match8 = matchCollection3[num5];
			int index2 = match8.Index;
			int num6 = Math.Max(0, index2 - 20);
			if (!text.Substring(num6, index2 - num6).Contains("=>"))
			{
				Match match9 = FindPropertyForAccessor(text, match8.Index);
				if (match9 != null)
				{
					Match match10 = ms_regexPropertyHead.Match(text, match9.Index, match9.Length);
					if (match10.Success)
					{
						flag |= InsertLogTrackCodeIntoAccessor(ref text, match10.Value, match8, match9, "get");
					}
				}
			}
		}
		if (flag)
		{
			File.WriteAllText(baseDir + subPath, text);
		}
	}

	private static Match FindPropertyForAccessor(string text, int accessorIndex)
	{
		int num = Math.Max(0, accessorIndex - 500);
		foreach (Match item in ms_regexPropertyAll.Matches(text))
		{
			int num2 = item.Index + item.Length;
			if (item.Index <= accessorIndex && accessorIndex < num2)
			{
				return item;
			}
		}
		return null;
	}

	private static bool IsAutoProperty(string propertyText)
	{
		string text = Regex.Replace(propertyText, "\\s+", "");
		if (text.Contains("{get;set;}") || text.Contains("{get;}") || text.Contains("{set;}") || text.Contains("{get;privateset;}") || text.Contains("{privateset;get;}") || text.Contains("{protectedset;get;}") || text.Contains("{get;protectedset;}"))
		{
			return true;
		}
		if (propertyText.Contains("=>"))
		{
			int count = Regex.Matches(propertyText, "=>").Count;
			int count2 = Regex.Matches(propertyText, "\\{[^;]*;[^}]*\\}").Count;
			if (count > 0 && count2 == 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool InsertLogTrackCodeIntoAccessor(ref string text, string propertyHead, Match matchAccessor, Match matchPropertyAll, string accessorType)
	{
		Match match = ms_regexLeftBrace.Match(text, matchAccessor.Index, matchAccessor.Length);
		if (!match.Success)
		{
			return false;
		}
		int val = matchPropertyAll.Index + matchPropertyAll.Length;
		int num = Math.Min(text.Length, val) - (match.Index + match.Length);
		if (num <= 0)
		{
			return false;
		}
		Match match2 = ms_regexFirstCode.Match(text, match.Index + match.Length, num);
		if (!match2.Success)
		{
			return false;
		}
		bool flag = ms_regexLogTrackCode.IsMatch(match2.Value);
		bool flag2 = ms_regexLogTrackMacro.IsMatch(match2.Value);
		bool flag3 = ms_regexLogTrackCodeIgnore.IsMatch(match2.Value);
		if (!flag && !flag2 && !flag3)
		{
			string propertyLogTrackCode = GetPropertyLogTrackCode(propertyHead, accessorType);
			text = text.Insert(match.Index + match.Length, propertyLogTrackCode);
			return true;
		}
		if (flag2 && !flag)
		{
			int num2 = Math.Max(0, match2.Index - 100);
			int length = match2.Index - num2;
			if (!text.Substring(num2, length).Contains("if(" + ms_logTrackClass + ".EnableLogTrackInternal)"))
			{
				string value = "if(" + ms_logTrackClass + ".EnableLogTrackInternal)";
				text = text.Insert(match2.Index, value);
				return true;
			}
		}
		return false;
	}

	private static string GetPropertyLogTrackCode(string propertyHead, string accessorType)
	{
		string text = "if(" + ms_logTrackClass + ".EnableLogTrackInternal)" + ms_logTrackClass + ".LogTrack(0);";
		Match match = ms_regexPropertyName.Match(propertyHead);
		if (match.Success)
		{
			string value = match.Value;
			value = value.Substring(0, value.Length - 1).Trim();
			text = text + "/#" + value + "_" + accessorType + "#/";
		}
		return text;
	}

	private static int FindMatchingParenthesis(string text, int leftParenIndex)
	{
		int num = 1;
		for (int i = leftParenIndex + 1; i < text.Length; i++)
		{
			if (text[i] == '(')
			{
				num++;
			}
			else if (text[i] == ')')
			{
				num--;
				if (num == 0)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private static string GetLogTrackCode(string textFuncHead)
	{
		string text = "if(" + ms_logTrackClass + ".EnableLogTrackInternal)" + ms_logTrackClass + ".LogTrack(0";
		MatchCollection matchCollection = ms_regexFuncName.Matches(textFuncHead);
		if (matchCollection.Count == 0)
		{
			return text + ");";
		}
		Match match = matchCollection[matchCollection.Count - 1];
		int num = match.Index + match.Length - 1;
		int num2 = FindMatchingParenthesis(textFuncHead, num);
		if (num2 == -1)
		{
			text += ");";
			string value = match.Value;
			value = value.Substring(0, value.Length - 1);
			return text + "/#" + value + "#/";
		}
		string[] array = textFuncHead.Substring(num + 1, num2 - num - 1).Split(new char[1] { ',' });
		int num3 = 0;
		Regex regex = new Regex("\\w+(\\[\\])*\\??");
		foreach (string text2 in array)
		{
			if (text2.Contains("<") || text2.Contains(">") || text2.Contains("[") || text2.Contains("params"))
			{
				continue;
			}
			MatchCollection matchCollection2 = regex.Matches(text2);
			if (matchCollection2.Count <= 1)
			{
				continue;
			}
			string value2 = matchCollection2[0].Value;
			if (!ms_regexValidType.IsMatch(value2))
			{
				continue;
			}
			num3++;
			if (num3 <= 7)
			{
				string value3 = matchCollection2[1].Value;
				if (value2.EndsWith("?", StringComparison.Ordinal))
				{
					text = ((!value2.StartsWith("bool", StringComparison.Ordinal)) ? (text + ", " + value3 + "!=null?(int)" + value3 + ".Value:0") : (text + ", (" + value3 + "!=null&&" + value3 + ".Value?1:0)"));
				}
				else
				{
					text = ((!(value2 == "bool")) ? (text + ", (int)" + value3) : (text + ", (" + value3 + "?1:0)"));
				}
			}
		}
		text += ");";
		if (match != null)
		{
			string value4 = match.Value;
			value4 = value4.Substring(0, value4.Length - 1);
			text = text + "/#" + value4 + "#/";
		}
		return text;
	}

	private static string GetSpaceString(int size)
	{
		return new string(' ', size);
	}

	public static void HandleLogTrackMacro(string baseDir, string subPath)
	{
		if (ms_logTrackMacro == ms_logTrackClass)
		{
			return;
		}
		bool flag = false;
		string path = baseDir + subPath;
		if (!File.Exists(path))
		{
			return;
		}
		string[] array = File.ReadAllLines(path);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (ms_regexLogTrackMacro.IsMatch(text))
			{
				text = text.Replace(ms_logTrackMacro, ms_logTrackClass);
				array[i] = text;
				flag = true;
			}
		}
		if (flag)
		{
			File.WriteAllLines(baseDir + subPath, array);
		}
	}

	public static void HashLogTrackCode(string baseDir, string subPath, LogTrackPdbFile pdb, LogHashType hashType)
	{
		bool flag = false;
		string path = baseDir + subPath;
		if (!File.Exists(path))
		{
			return;
		}
		string[] array = File.ReadAllLines(path);
		for (int i = 0; i < array.Length; i++)
		{
			string logCode = array[i];
			Match match = ms_regexLogTrackCode.Match(logCode);
			if (!match.Success)
			{
				continue;
			}
			Match match2 = ms_regexNumber.Match(logCode, match.Index, match.Length);
			if (!match2.Success)
			{
				continue;
			}
			int result = 0;
			int.TryParse(match2.Value, out result);
			int logTrackArgCnt = GetLogTrackArgCnt(match.Value);
			string logTrackDebugString = GetLogTrackDebugString(ref logCode, match.Index + match.Length);
			if ((hashType == LogHashType.NewHash && result == 0) || (hashType == LogHashType.OldHash && result != 0))
			{
				int num = pdb.AddItem(result, logTrackArgCnt, subPath, i + 1, logTrackDebugString);
				if (num != result)
				{
					logCode = logCode.Remove(match2.Index, match2.Length);
					logCode = logCode.Insert(match2.Index, num.ToString());
					array[i] = logCode;
					flag = true;
				}
			}
		}
		if (flag)
		{
			File.WriteAllLines(baseDir + subPath, array);
		}
	}

	private static int GetLogTrackArgCnt(string code)
	{
		while (true)
		{
			int num = code.IndexOf("/*");
			int num2 = code.IndexOf("*/");
			if (num < 0 || num2 < 0)
			{
				break;
			}
			string oldValue = code.Substring(num, num2 - num + 2);
			code = code.Replace(oldValue, "");
		}
		return code.Split(new char[1] { ',' }).Length - 1;
	}

	private static string GetLogTrackDebugString(ref string logCode, int beginIndex)
	{
		int num = logCode.IndexOf("/#", beginIndex);
		int num2 = logCode.IndexOf("#/", beginIndex);
		if (num >= 0 && num2 >= 0)
		{
			string text = logCode.Substring(num, num2 - num + 2);
			logCode = logCode.Replace(text, "");
			return text.Substring(2, text.Length - 4);
		}
		num = logCode.IndexOf("/*", beginIndex);
		num2 = logCode.IndexOf("*/", beginIndex);
		if (num >= 0 && num2 >= 0)
		{
			string text2 = logCode.Substring(num, num2 - num + 2);
			return text2.Substring(2, text2.Length - 4);
		}
		return "";
	}
}
