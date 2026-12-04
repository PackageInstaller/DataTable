using System.Collections;
using UnityEngine;

namespace LogicTimeLineTools;

public static class StringTool
{
	public static string LogStr(this string str, string title = "Log")
	{
		return str;
	}

	public static string IELogListStr(this IList IEStrs, string title = "", bool isLog = true)
	{
		string text = "";
		int num = 0;
		foreach (object IEStr in IEStrs)
		{
			text = text + IEStr.ToString() + ",";
			num++;
			if (num % 10 == 0)
			{
				text += "\n";
			}
		}
		title = title + " (len = " + num + ")\n";
		return $"{title}{text}";
	}

	public static void IELogStr(this IEnumerable IEStrs, string title = "Log")
	{
		if (IEStrs == null)
		{
			return;
		}
		string text = "";
		int num = 0;
		foreach (object IEStr in IEStrs)
		{
			text = ((IEStr == null) ? (text + "null\n") : (text + IEStr.ToString() + "\n"));
			num++;
		}
		title = title + ": " + num + "\n";
	}

	public static bool IsEmpty(this string str)
	{
		return string.IsNullOrEmpty(str);
	}

	public static int ToAnimtorHash(this string name)
	{
		return Animator.StringToHash(name);
	}
}
