using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public static class ExUGUIExtension
{
	public static string FormationPunctuationInLine(this ExText t, string text, TextGenerator textGenerator = null)
	{
		if (textGenerator == null)
		{
			textGenerator = new TextGenerator();
		}
		TextGenerationSettings generationSettings = t.GetGenerationSettings(t.rectTransform.rect.size);
		string text2 = (text ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
		textGenerator.Populate(text2, generationSettings);
		IList<UILineInfo> lines = textGenerator.lines;
		int count = lines.Count;
		int num = 1;
		int num2 = -1;
		while (num < count)
		{
			int startCharIdx = lines.get_Item(num).startCharIdx;
			if (startCharIdx <= 0 || startCharIdx >= text2.Length || startCharIdx <= num2)
			{
				num++;
				continue;
			}
			int num3 = startCharIdx - 1;
			if (generationSettings.richText)
			{
				while (num3 >= 0 && text2.get_Chars(num3) == '>')
				{
					int num4 = text2.LastIndexOf('<', num3);
					if (!TryReadRichTextTag(text2, num4, out var endIndex) || endIndex != num3)
					{
						break;
					}
					num3 = num4 - 1;
				}
			}
			if (num3 >= 0 && char.IsPunctuation(text2.get_Chars(startCharIdx)) && !char.IsPunctuation(text2.get_Chars(num3)) && text2.get_Chars(num3) != '\n')
			{
				string text3 = text2.Substring(0, num3);
				string text4 = text2.Substring(num3);
				text2 = text3 + "\n" + text4;
				num2 = startCharIdx + 1;
				textGenerator.Populate(text2, generationSettings);
				lines = textGenerator.lines;
				count = lines.Count;
			}
			num++;
		}
		return text2;
	}

	public static bool TryReadRichTextTag(string value, int startIndex, out int endIndex)
	{
		endIndex = -1;
		if (string.IsNullOrEmpty(value) || startIndex < 0 || startIndex >= value.Length || value.get_Chars(startIndex) != '<')
		{
			return false;
		}
		int num = value.IndexOf('>', startIndex + 1);
		if (num < 0)
		{
			return false;
		}
		for (int i = startIndex + 1; i < num; i++)
		{
			if (value.get_Chars(i) == '<')
			{
				return false;
			}
		}
		int num2 = startIndex + 1;
		bool flag = num2 < num && value.get_Chars(num2) == '/';
		if (flag)
		{
			num2++;
		}
		int num3 = value.IndexOf('=', num2, num - num2);
		bool flag2 = num3 >= 0;
		int length = (flag2 ? num3 : num) - num2;
		bool num4 = MatchesName(value, num2, length, "b") || MatchesName(value, num2, length, "i");
		bool flag3 = MatchesName(value, num2, length, "size") || MatchesName(value, num2, length, "color") || MatchesName(value, num2, length, "material");
		bool num5;
		if (!num4)
		{
			if (!flag3)
			{
				goto IL_0105;
			}
			num5 = flag2 != flag;
		}
		else
		{
			num5 = !flag2;
		}
		if (num5)
		{
			endIndex = num;
			return true;
		}
		goto IL_0105;
		IL_0105:
		return false;
	}

	private static bool MatchesName(string value, int startIndex, int length, string name)
	{
		if (length == name.Length)
		{
			return string.Compare(value, startIndex, name, 0, length, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}
}
