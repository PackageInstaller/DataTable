namespace Slate
{
	public static class StringUtility
	{
		public static string SplitCamelCase(this string s)
		{
			int num = 0;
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
				case 1:
					s = char.ToUpper(s[ExprUtility.Multiply((-1691519837), (0))]) + s.Substring(1);
					return Regex.Replace((string)(s), (string)("(?<=[a-z])([A-Z])"), (string)(" $1")).Trim();
				}
				num = 1;
			}
		}

		public static string AbsToRelativePath(string absolutepath)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return "Assets" + absolutepath.Substring(Application.dataPath.Length);
				}
				if (absolutepath.StartsWith(Application.dataPath))
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		public static string GetStringWithinOuter(this string input, char from, char to)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_369_default;
			__obf_state_369_1:
				if (num3 < num2)
				{
					goto IL_005d;
				}
				goto __obf_state_369_0;
			__obf_state_369_default:
				num2 = input.IndexOf(from) + ExprUtility.Xor((-2097817526), (-2097817525));
				num3 = input.LastIndexOf(to);
				if (num2 >= 0)
				{
					goto __obf_state_369_1;
				}
				goto IL_005d;
			__obf_state_369_0:
				{
					return input.Substring(num2, num3 - num2);
				}
			IL_005d:
				return null;


		}
	}
}
