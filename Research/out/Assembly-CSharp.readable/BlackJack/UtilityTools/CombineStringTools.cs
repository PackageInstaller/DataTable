using System.Collections.Generic;
using System.Text;

namespace BlackJack.UtilityTools;

public class CombineStringTools
{
	public static string ReplaceHasParamContent(string p1, string p2)
	{
		string[] p3 = p2.Split('|');
		return ReplaceHasParamContent(p1, p3);
	}

	public static string ReplaceHasParamContent(string p1, IEnumerable<string> p2)
	{
		if (p2 == null)
		{
			return p1;
		}
		string text = p1;
		int num = 0;
		foreach (string item in p2)
		{
			text = text.Replace($"[{num}]", item);
			num++;
		}
		return text;
	}

	public static string BuildParam(params object[] p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = p1.Length;
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append(p1[i]);
			if (i != num - 1)
			{
				stringBuilder.Append("|");
			}
		}
		return stringBuilder.ToString();
	}
}
