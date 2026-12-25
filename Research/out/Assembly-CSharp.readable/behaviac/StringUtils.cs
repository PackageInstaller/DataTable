using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace behaviac;

public static class StringUtils
{
	private static bool _0024vC(string p1, int p2, ref int p3)
	{
		bool flag = false;
		int length = p1.Length;
		while (p2 < length)
		{
			char c = p1.get_Chars(p2++);
			if (char.IsDigit(c))
			{
				flag = true;
				continue;
			}
			if (!((c == ':') & flag))
			{
				break;
			}
			int num = 0;
			for (int i = p2; i < length; i++)
			{
				char c2 = p1.get_Chars(i);
				if (c2 == ';' && num == 0)
				{
					p3 = i;
					break;
				}
				switch (c2)
				{
				case '{':
					num++;
					break;
				case '}':
					num--;
					break;
				}
			}
			return true;
		}
		return false;
	}

	private static int _0024VC(string p1, int p2)
	{
		if (!string.IsNullOrEmpty(p1) && p1.get_Chars(p2) == '{')
		{
			int num = 0;
			for (int i = p2; i < p1.Length; i++)
			{
				if (p1.get_Chars(i) == '{')
				{
					num++;
				}
				else if (p1.get_Chars(i) == '}' && --num == 0)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public static List<string> _0024wC(string p1)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(p1))
		{
			return list;
		}
		int num = _0024VC(p1, 0);
		int num2 = 1;
		int p2 = p1.IndexOf(';', num2);
		while (p2 != -1)
		{
			if (p2 > num2)
			{
				int num3 = p1.IndexOf('=', num2);
				int length = num3 - num2;
				p1.Substring(num2, length);
				string item;
				if (p1.get_Chars(num3 + 1) != '{')
				{
					length = p2 - num3 - 1;
					_0024vC(p1, num3 + 1, ref p2);
					length = p2 - num3 - 1;
					item = p1.Substring(num3 + 1, length);
				}
				else
				{
					int num4 = 0;
					num4 += num3 + 1;
					length = _0024VC(p1, num4) - num4 + 1;
					item = p1.Substring(num3 + 1, length);
					p2 = num3 + 1 + length;
				}
				list.Add(item);
			}
			num2 = p2 + 1;
			p2 = p1.IndexOf(';', num2);
			if (p2 > num)
			{
				break;
			}
		}
		return list;
	}

	private static object _0024WC(Type p1, string p2)
	{
		object obj = Activator.CreateInstance(p1);
		Dictionary<string, FieldInfo> dictionary = new Dictionary<string, FieldInfo>();
		FieldInfo[] fields = p1.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.IsLiteral)
			{
				dictionary.Add(fieldInfo.Name, fieldInfo);
			}
		}
		if (string.IsNullOrEmpty(p2))
		{
			return obj;
		}
		int num = _0024VC(p2, 0);
		int num2 = 1;
		int p3 = p2.IndexOf(';', num2);
		while (p3 != -1)
		{
			if (p3 > num2)
			{
				int num3 = p2.IndexOf('=', num2);
				int length = num3 - num2;
				string key = p2.Substring(num2, length);
				string p4;
				if (p2.get_Chars(num3 + 1) != '{')
				{
					length = p3 - num3 - 1;
					_0024vC(p2, num3 + 1, ref p3);
					length = p3 - num3 - 1;
					p4 = p2.Substring(num3 + 1, length);
				}
				else
				{
					int num4 = 0;
					num4 += num3 + 1;
					length = _0024VC(p2, num4) - num4 + 1;
					p4 = p2.Substring(num3 + 1, length);
					p3 = num3 + 1 + length;
				}
				if (dictionary.ContainsKey(key))
				{
					FieldInfo fieldInfo2 = dictionary.get_Item(key);
					if (fieldInfo2 != null)
					{
						object value = _0024yC(fieldInfo2.FieldType, p4, p3: false);
						fieldInfo2.SetValue(obj, value);
					}
				}
			}
			num2 = p3 + 1;
			p3 = p2.IndexOf(';', num2);
			if (p3 > num)
			{
				break;
			}
		}
		return obj;
	}

	private static object _0024xC(Type p1, string p2)
	{
		IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(p1));
		if (string.IsNullOrEmpty(p2))
		{
			return list;
		}
		int num = p2.IndexOf(':');
		int.Parse(p2.Substring(0, num));
		int num2 = num + 1;
		int startIndex = num2;
		if (num2 < p2.Length && p2.get_Chars(num2) == '{')
		{
			startIndex = _0024VC(p2, num2);
		}
		for (startIndex = p2.IndexOf('|', startIndex); startIndex != -1; startIndex = p2.IndexOf('|', startIndex))
		{
			int length = startIndex - num2;
			string p3 = p2.Substring(num2, length);
			object value = _0024yC(p1, p3, p3: false);
			list.Add(value);
			num2 = startIndex + 1;
			startIndex = ((num2 >= p2.Length || p2.get_Chars(num2) != '{') ? num2 : _0024VC(p2, num2));
		}
		if (num2 < p2.Length)
		{
			int length2 = p2.Length - num2;
			string p4 = p2.Substring(num2, length2);
			object value2 = _0024yC(p1, p4, p3: false);
			list.Add(value2);
		}
		return list;
	}

	public static bool _0024XC(string p1)
	{
		if (string.IsNullOrEmpty(p1) || (p1.get_Chars(0) == '"' && p1.get_Chars(1) == '"'))
		{
			return false;
		}
		return true;
	}

	public static object _0024yC(Type p1, string p2, bool p3)
	{
		if (!string.IsNullOrEmpty(p2) && p2 == "null")
		{
			return null;
		}
		if (p1.IsByRef)
		{
			p1 = p1.GetElementType();
		}
		bool flag = Utils._0024MC(p1);
		object obj = null;
		if (p3 | flag)
		{
			if (flag)
			{
				return _0024xC(p1.GetGenericArguments()[0], p2);
			}
			return _0024xC(p1, p2);
		}
		if (p1 == typeof(IProperty))
		{
			return AgentMeta._0024vB(p2);
		}
		if (Utils._0024nC(p1))
		{
			return _0024WC(p1, p2);
		}
		return Utils._0024iC(p1, p2);
	}

	public static string _0024YC(object p1)
	{
		string text = "";
		if (p1 != null)
		{
			Type type = p1.GetType();
			if (Utils._0024MC(type))
			{
				IList list = p1 as IList;
				text = $"{list.Count}:";
				if (list.Count > 0)
				{
					for (int i = 0; i < list.Count - 1; i++)
					{
						string arg = _0024YC(list.get_Item(i));
						text += $"{arg}|";
					}
					string arg2 = _0024YC(list.get_Item(list.Count - 1));
					text += $"{arg2}";
				}
			}
			else if (Utils._0024nC(type))
			{
				if (Utils._0024pC(type))
				{
					text = $"{p1.GetHashCode():x08}";
				}
				else
				{
					text = "{";
					FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (FieldInfo fieldInfo in fields)
					{
						if (!fieldInfo.IsLiteral && !fieldInfo.IsInitOnly)
						{
							string arg3 = _0024YC(fieldInfo.GetValue(p1));
							text += $"{fieldInfo.Name}={arg3};";
						}
					}
					text += "}";
				}
			}
			else
			{
				text = p1.ToString();
			}
		}
		else
		{
			text = "null";
		}
		return text;
	}

	public static string _0024zC(string p1)
	{
		return Path.GetExtension(p1);
	}

	public static int _0024ZC(string p1, char p2, ref string p3)
	{
		int num = p1.IndexOf(p2);
		if (num != -1)
		{
			p3 = p1.Substring(0, num);
			return num;
		}
		return -1;
	}

	public static string _0024ad(string p1)
	{
		string text = p1;
		if (text.StartsWith("&quot;"))
		{
			text = text.Replace("&quot;", "\"");
		}
		return text;
	}

	public static List<string> _0024Ad(ref string p1)
	{
		List<string> list = new List<string>();
		p1 = _0024ad(p1);
		if (p1.StartsWith("\"") && p1.EndsWith("\""))
		{
			list.Add(p1);
			return list;
		}
		if (p1.StartsWith("const string "))
		{
			list.Add("const");
			list.Add("string");
			string p2 = p1.Substring(13);
			p2 = _0024ad(p2);
			list.Add(p2);
			p1 = "const string " + p2;
			return list;
		}
		int p3 = 0;
		int i = 0;
		bool flag = false;
		for (; i < p1.Length; i++)
		{
			bool flag2 = false;
			char c = p1.get_Chars(i);
			if (c == ' ' && !flag)
			{
				flag2 = true;
			}
			else
			{
				switch (c)
				{
				case '[':
					flag = true;
					flag2 = true;
					break;
				case ']':
					flag = false;
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				string item = _0024bd(p1, p3, i);
				list.Add(item);
				p3 = i + 1;
			}
		}
		string text = _0024bd(p1, p3, i);
		if (text.Length > 0)
		{
			list.Add(text);
		}
		return list;
	}

	private static string _0024bd(string p1, int p2, int p3)
	{
		string text = "";
		int num = p2;
		while (num < p3)
		{
			text += p1.get_Chars(num++);
		}
		return text;
	}

	public static bool _0024Bd(Type p1, string p2, ref string p3, Dictionary<string, IInstanceMember> p4)
	{
		int num = 0;
		for (int i = 0; i < p2.Length; i++)
		{
			switch (p2.get_Chars(i))
			{
			case ';':
			case '{':
			case '}':
			{
				int num3 = num;
				while (num3 <= i)
				{
					p3 += p2.get_Chars(num3++);
				}
				num = i + 1;
				break;
			}
			case ' ':
			{
				string text = "";
				int num2 = num;
				while (p2.get_Chars(num2) != '=')
				{
					text += p2.get_Chars(num2++);
				}
				num2++;
				string p5 = p2.Substring(num2);
				string text2 = "";
				while (p2.get_Chars(num2) != ' ')
				{
					text2 += p2.get_Chars(num2++);
				}
				if (text2 == "static")
				{
					num2++;
					while (p2.get_Chars(num2) != ' ')
					{
						text2 += p2.get_Chars(num2++);
					}
				}
				string text3 = "";
				i++;
				while (p2.get_Chars(i) != ';')
				{
					text3 += p2.get_Chars(i++);
				}
				p4.set_Item(text, AgentMeta._0024vB(p5));
				num = i + 1;
				break;
			}
			}
		}
		return true;
	}
}
