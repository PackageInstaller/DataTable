using System.Collections.Generic;
using System.Text;

namespace BlackJack.UtilityTools;

public class CombineStringTools
{
	public static string ReplaceHasParamContent(string _1, string _1)
	{
		string[] array = _1.Split('|');
		return ReplaceHasParamContent(_1, array);
	}

	public static string ReplaceHasParamContent(string _1, IEnumerable<string> _1)
	{
		if (_1 == null)
		{
			return _1;
		}
		string text = _1;
		int num = 0;
		foreach (string item in _1)
		{
			text = text.Replace($"[{num}]", item);
			num++;
		}
		return text;
	}

	public static string BuildParam(params object[] _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = _1.Length;
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append(_1[i]);
			if (i != num - 1)
			{
				stringBuilder.Append("|");
			}
		}
		return stringBuilder.ToString();
	}
}
