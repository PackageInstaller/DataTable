using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace behaviac;

public static class StringUtils
{
	private static bool IsArrayString(string str, int posStart, ref int posEnd)
	{
		bool flag = false;
		int length = str.Length;
		while (posStart < length)
		{
			char c = str.get_Chars(posStart++);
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
			for (int i = posStart; i < length; i++)
			{
				char c2 = str.get_Chars(i);
				if (c2 == ';' && num == 0)
				{
					posEnd = i;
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

	private static int SkipPairedBrackets(string src, int indexBracketBegin)
	{
		if (!string.IsNullOrEmpty(src) && src.get_Chars(indexBracketBegin) == '{')
		{
			int num = 0;
			for (int i = indexBracketBegin; i < src.Length; i++)
			{
				if (src.get_Chars(i) == '{')
				{
					num++;
				}
				else if (src.get_Chars(i) == '}' && --num == 0)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public static List<string> SplitTokensForStruct(string src)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(src))
		{
			return list;
		}
		int num = SkipPairedBrackets(src, 0);
		int num2 = 1;
		int posEnd = src.IndexOf(';', num2);
		while (posEnd != -1)
		{
			if (posEnd > num2)
			{
				int num3 = src.IndexOf('=', num2);
				int length = num3 - num2;
				src.Substring(num2, length);
				string item;
				if (src.get_Chars(num3 + 1) != '{')
				{
					length = posEnd - num3 - 1;
					IsArrayString(src, num3 + 1, ref posEnd);
					length = posEnd - num3 - 1;
					item = src.Substring(num3 + 1, length);
				}
				else
				{
					int num4 = 0;
					num4 += num3 + 1;
					length = SkipPairedBrackets(src, num4) - num4 + 1;
					item = src.Substring(num3 + 1, length);
					posEnd = num3 + 1 + length;
				}
				list.Add(item);
			}
			num2 = posEnd + 1;
			posEnd = src.IndexOf(';', num2);
			if (posEnd > num)
			{
				break;
			}
		}
		return list;
	}

	private static object FromStringStruct(Type type, string src)
	{
		object obj = Activator.CreateInstance(type);
		Dictionary<string, FieldInfo> dictionary = new Dictionary<string, FieldInfo>();
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.IsLiteral)
			{
				dictionary.Add(fieldInfo.Name, fieldInfo);
			}
		}
		if (string.IsNullOrEmpty(src))
		{
			return obj;
		}
		int num = SkipPairedBrackets(src, 0);
		int num2 = 1;
		int posEnd = src.IndexOf(';', num2);
		while (posEnd != -1)
		{
			if (posEnd > num2)
			{
				int num3 = src.IndexOf('=', num2);
				int length = num3 - num2;
				string key = src.Substring(num2, length);
				string valStr;
				if (src.get_Chars(num3 + 1) != '{')
				{
					length = posEnd - num3 - 1;
					IsArrayString(src, num3 + 1, ref posEnd);
					length = posEnd - num3 - 1;
					valStr = src.Substring(num3 + 1, length);
				}
				else
				{
					int num4 = 0;
					num4 += num3 + 1;
					length = SkipPairedBrackets(src, num4) - num4 + 1;
					valStr = src.Substring(num3 + 1, length);
					posEnd = num3 + 1 + length;
				}
				if (dictionary.ContainsKey(key))
				{
					FieldInfo fieldInfo2 = dictionary.get_Item(key);
					if (fieldInfo2 != null)
					{
						object value = FromString(fieldInfo2.FieldType, valStr, bStrIsArrayType: false);
						fieldInfo2.SetValue(obj, value);
					}
				}
			}
			num2 = posEnd + 1;
			posEnd = src.IndexOf(';', num2);
			if (posEnd > num)
			{
				break;
			}
		}
		return obj;
	}

	private static object FromStringVector(Type type, string src)
	{
		IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(type));
		if (string.IsNullOrEmpty(src))
		{
			return list;
		}
		int num = src.IndexOf(':');
		int.Parse(src.Substring(0, num));
		int num2 = num + 1;
		int startIndex = num2;
		if (num2 < src.Length && src.get_Chars(num2) == '{')
		{
			startIndex = SkipPairedBrackets(src, num2);
		}
		for (startIndex = src.IndexOf('|', startIndex); startIndex != -1; startIndex = src.IndexOf('|', startIndex))
		{
			int length = startIndex - num2;
			string valStr = src.Substring(num2, length);
			object value = FromString(type, valStr, bStrIsArrayType: false);
			list.Add(value);
			num2 = startIndex + 1;
			startIndex = ((num2 >= src.Length || src.get_Chars(num2) != '{') ? num2 : SkipPairedBrackets(src, num2));
		}
		if (num2 < src.Length)
		{
			int length2 = src.Length - num2;
			string valStr2 = src.Substring(num2, length2);
			object value2 = FromString(type, valStr2, bStrIsArrayType: false);
			list.Add(value2);
		}
		return list;
	}

	public static bool IsValidString(string str)
	{
		if (string.IsNullOrEmpty(str) || (str.get_Chars(0) == '"' && str.get_Chars(1) == '"'))
		{
			return false;
		}
		return true;
	}

	public static object FromString(Type type, string valStr, bool bStrIsArrayType)
	{
		if (!string.IsNullOrEmpty(valStr) && valStr == "null")
		{
			return null;
		}
		if (type.IsByRef)
		{
			type = type.GetElementType();
		}
		bool flag = Utils.IsArrayType(type);
		object obj = null;
		if (bStrIsArrayType | flag)
		{
			if (flag)
			{
				return FromStringVector(type.GetGenericArguments()[0], valStr);
			}
			return FromStringVector(type, valStr);
		}
		if (type == typeof(IProperty))
		{
			return AgentMeta.ParseProperty(valStr);
		}
		if (Utils.IsCustomClassType(type))
		{
			return FromStringStruct(type, valStr);
		}
		return Utils.FromStringPrimitive(type, valStr);
	}

	public static string ToString(object value)
	{
		string text = "";
		if (value != null)
		{
			Type type = value.GetType();
			if (Utils.IsArrayType(type))
			{
				IList list = value as IList;
				text = $"{list.Count}:";
				if (list.Count > 0)
				{
					for (int i = 0; i < list.Count - 1; i++)
					{
						string arg = ToString(list.get_Item(i));
						text += $"{arg}|";
					}
					string arg2 = ToString(list.get_Item(list.Count - 1));
					text += $"{arg2}";
				}
			}
			else if (Utils.IsCustomClassType(type))
			{
				if (Utils.IsRefNullType(type))
				{
					text = $"{value.GetHashCode():x08}";
				}
				else
				{
					text = "{";
					FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (FieldInfo fieldInfo in fields)
					{
						if (!fieldInfo.IsLiteral && !fieldInfo.IsInitOnly)
						{
							string arg3 = ToString(fieldInfo.GetValue(value));
							text += $"{fieldInfo.Name}={arg3};";
						}
					}
					text += "}";
				}
			}
			else
			{
				text = value.ToString();
			}
		}
		else
		{
			text = "null";
		}
		return text;
	}

	public static string FindExtension(string path)
	{
		return Path.GetExtension(path);
	}

	public static int FirstToken(string params_, char sep, ref string token)
	{
		int num = params_.IndexOf(sep);
		if (num != -1)
		{
			token = params_.Substring(0, num);
			return num;
		}
		return -1;
	}

	public static string RemoveQuot(string str)
	{
		string text = str;
		if (text.StartsWith("&quot;"))
		{
			text = text.Replace("&quot;", "\"");
		}
		return text;
	}

	public static List<string> SplitTokens(ref string str)
	{
		List<string> list = new List<string>();
		str = RemoveQuot(str);
		if (str.StartsWith("\"") && str.EndsWith("\""))
		{
			list.Add(str);
			return list;
		}
		if (str.StartsWith("const string "))
		{
			list.Add("const");
			list.Add("string");
			string str2 = str.Substring(13);
			str2 = RemoveQuot(str2);
			list.Add(str2);
			str = "const string " + str2;
			return list;
		}
		int pB = 0;
		int i = 0;
		bool flag = false;
		for (; i < str.Length; i++)
		{
			bool flag2 = false;
			char c = str.get_Chars(i);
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
				string item = ReadToken(str, pB, i);
				list.Add(item);
				pB = i + 1;
			}
		}
		string text = ReadToken(str, pB, i);
		if (text.Length > 0)
		{
			list.Add(text);
		}
		return list;
	}

	private static string ReadToken(string str, int pB, int end)
	{
		string text = "";
		int num = pB;
		while (num < end)
		{
			text += str.get_Chars(num++);
		}
		return text;
	}

	public static bool ParseForStruct(Type type, string str, ref string strT, Dictionary<string, IInstanceMember> props)
	{
		int num = 0;
		for (int i = 0; i < str.Length; i++)
		{
			switch (str.get_Chars(i))
			{
			case ';':
			case '{':
			case '}':
			{
				int num3 = num;
				while (num3 <= i)
				{
					strT += str.get_Chars(num3++);
				}
				num = i + 1;
				break;
			}
			case ' ':
			{
				string text = "";
				int num2 = num;
				while (str.get_Chars(num2) != '=')
				{
					text += str.get_Chars(num2++);
				}
				num2++;
				string value = str.Substring(num2);
				string text2 = "";
				while (str.get_Chars(num2) != ' ')
				{
					text2 += str.get_Chars(num2++);
				}
				if (text2 == "static")
				{
					num2++;
					while (str.get_Chars(num2) != ' ')
					{
						text2 += str.get_Chars(num2++);
					}
				}
				string text3 = "";
				i++;
				while (str.get_Chars(i) != ';')
				{
					text3 += str.get_Chars(i++);
				}
				props.set_Item(text, AgentMeta.ParseProperty(value));
				num = i + 1;
				break;
			}
			}
		}
		return true;
	}
}
