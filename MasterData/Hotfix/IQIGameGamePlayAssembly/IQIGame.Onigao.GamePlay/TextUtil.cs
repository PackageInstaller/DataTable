using System;

namespace IQIGame.Onigao.GamePlay;

public static class TextUtil
{
	public static int GetCharacterCount(this string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		int num = 0;
		for (int num2 = 0; num2 < text.Length; num2 = ((num2 + 1 >= text.Length || !char.IsHighSurrogate(text.get_Chars(num2)) || !char.IsLowSurrogate(text.get_Chars(num2 + 1))) ? (num2 + 1) : (num2 + 2)))
		{
			num++;
		}
		return num;
	}

	public static int GetUnicodeWith(this string text, bool zero2one)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		int num = 0;
		bool flag;
		for (int i = 0; i < text.Length; i += ((!flag) ? 1 : 2))
		{
			flag = i + 1 < text.Length && char.IsHighSurrogate(text.get_Chars(i)) && char.IsLowSurrogate(text.get_Chars(i + 1));
			int elementWidth = GetElementWidth(char.ConvertToUtf32(text, i));
			num += (zero2one ? Math.Max(elementWidth, 1) : elementWidth);
		}
		return num;
	}

	public static int GetElementWidth(string element)
	{
		if (string.IsNullOrEmpty(element))
		{
			return 0;
		}
		return GetElementWidth(char.ConvertToUtf32(element, 0));
	}

	private static int GetElementWidth(int codePoint)
	{
		if (codePoint >= 32 && (codePoint < 127 || codePoint > 159))
		{
			switch (codePoint)
			{
			case 173:
				break;
			case 8203:
			case 8204:
			case 8205:
				return 0;
			default:
				if (codePoint >= 32 && codePoint <= 126)
				{
					return 1;
				}
				if (codePoint >= 160 && codePoint <= 767)
				{
					return 1;
				}
				if (codePoint >= 880 && codePoint <= 1327)
				{
					return 1;
				}
				if (codePoint >= 8208 && codePoint <= 8231)
				{
					return 1;
				}
				if (codePoint >= 8240 && codePoint <= 8286)
				{
					return 1;
				}
				if (codePoint >= 8592 && codePoint <= 8703)
				{
					return 1;
				}
				if (codePoint == 8364 || codePoint == 8353 || codePoint == 8358)
				{
					return 1;
				}
				if (codePoint >= 65377 && codePoint <= 65500)
				{
					return 1;
				}
				if (codePoint >= 9728 && codePoint <= 9983)
				{
					if (codePoint == 9749 || codePoint == 9888 || codePoint == 9917)
					{
						return 2;
					}
					return 1;
				}
				return 2;
			}
		}
		return 0;
	}
}
