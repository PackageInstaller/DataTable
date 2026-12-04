using System;
using System.Collections.Generic;
using System.Text;

namespace CSnap.Client;

public static class CSVUtil
{
	private static char _csvSeparator = ',';

	private static bool _trimColumns = false;

	public static string GetCSVFormat(string str)
	{
		string text = str;
		if (str.Contains(","))
		{
			if (str.Contains("\""))
			{
				text = str.Replace("\"", "\"\"");
			}
			text = "\"" + text + "\"";
		}
		return text;
	}

	public static string GetCSVFormatLine(List<string> strList)
	{
		string text = "";
		for (int i = 0; i < strList.Count - 1; i++)
		{
			string str = strList.get_Item(i);
			text = text + GetCSVFormat(str) + ",";
		}
		if (strList.Count >= 1)
		{
			return text + GetCSVFormat(strList.get_Item(strList.Count - 1)) + "\r\n";
		}
		return "\r\n";
	}

	public static void ParseLine(string line, List<string> fieldList, int lineNumber)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		stringBuilder.Remove(0, stringBuilder.Length);
		int num = 0;
		if (line == "")
		{
			fieldList.Add("");
			num++;
		}
		for (int i = 0; i < line.Length; i++)
		{
			char c = line.get_Chars(i);
			if (!flag)
			{
				flag = true;
				num++;
				if (c == '"')
				{
					flag2 = true;
					continue;
				}
			}
			if (flag2)
			{
				if (i + 1 == line.Length)
				{
					if (c == '"')
					{
						flag2 = false;
						continue;
					}
					flag3 = true;
				}
				else if (c == '"' && line.get_Chars(i + 1) == _csvSeparator)
				{
					flag2 = false;
					flag = false;
					i++;
				}
				else if (c == '"' && line.get_Chars(i + 1) == '"')
				{
					i++;
				}
				else if (c == '"')
				{
					throw new Exception($"格式错误，错误的双引号转义。行: {lineNumber}, 列: {num}, 位置: {i}");
				}
			}
			else if (c == _csvSeparator)
			{
				flag = false;
			}
			if (!flag)
			{
				fieldList.Add(_trimColumns ? stringBuilder.ToString().Trim() : stringBuilder.ToString());
				stringBuilder.Remove(0, stringBuilder.Length);
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		if (flag)
		{
			if (flag3)
			{
				stringBuilder.Append("\r\n");
			}
			fieldList.Add(_trimColumns ? stringBuilder.ToString().Trim() : stringBuilder.ToString());
		}
		else
		{
			fieldList.Add("");
		}
	}
}
