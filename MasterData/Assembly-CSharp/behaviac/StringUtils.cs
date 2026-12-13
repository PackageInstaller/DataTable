using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace behaviac;

public static class StringUtils
{
	private static bool _0024vC(string _1, int _1, ref int _1)
	{
		bool flag = false;
		int length = _1.Length;
		while (_1 < length)
		{
			char c = _1.get_Chars(_1++);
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
			for (int i = _1; i < length; i++)
			{
				char c2 = _1.get_Chars(i);
				if (c2 == ';' && num == 0)
				{
					_1 = i;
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

	private static int _0024VC(string _1, int _1)
	{
		if (!string.IsNullOrEmpty(_1) && _1.get_Chars(_1) == '{')
		{
			int num = 0;
			for (int i = _1; i < _1.Length; i++)
			{
				if (_1.get_Chars(i) == '{')
				{
					num++;
				}
				else if (_1.get_Chars(i) == '}' && --num == 0)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public static List<string> _0024wC(string _1)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(_1))
		{
			return list;
		}
		int num = _0024VC(_1, 0);
		int num2 = 1;
		int _2 = _1.IndexOf(';', num2);
		while (_2 != -1)
		{
			if (_2 > num2)
			{
				int num3 = _1.IndexOf('=', num2);
				int length = num3 - num2;
				_1.Substring(num2, length);
				string item;
				if (_1.get_Chars(num3 + 1) != '{')
				{
					length = _2 - num3 - 1;
					_0024vC(_1, num3 + 1, ref _2);
					length = _2 - num3 - 1;
					item = _1.Substring(num3 + 1, length);
				}
				else
				{
					int num4 = 0;
					num4 += num3 + 1;
					length = _0024VC(_1, num4) - num4 + 1;
					item = _1.Substring(num3 + 1, length);
					_2 = num3 + 1 + length;
				}
				list.Add(item);
			}
			num2 = _2 + 1;
			_2 = _1.IndexOf(';', num2);
			if (_2 > num)
			{
				break;
			}
		}
		return list;
	}

	private static object _0024WC(Type _1, string _1)
	{
		object obj = Activator.CreateInstance(_1);
		Dictionary<string, FieldInfo> dictionary = new Dictionary<string, FieldInfo>();
		FieldInfo[] fields = _1.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.IsLiteral)
			{
				dictionary.Add(fieldInfo.Name, fieldInfo);
			}
		}
		if (string.IsNullOrEmpty(_1))
		{
			return obj;
		}
		int num = _0024VC(_1, 0);
		int num2 = 1;
		int _2 = _1.IndexOf(';', num2);
		while (_2 != -1)
		{
			if (_2 > num2)
			{
				int num3 = _1.IndexOf('=', num2);
				int length = num3 - num2;
				string key = _1.Substring(num2, length);
				string text;
				if (_1.get_Chars(num3 + 1) != '{')
				{
					length = _2 - num3 - 1;
					_0024vC(_1, num3 + 1, ref _2);
					length = _2 - num3 - 1;
					text = _1.Substring(num3 + 1, length);
				}
				else
				{
					int num4 = 0;
					num4 += num3 + 1;
					length = _0024VC(_1, num4) - num4 + 1;
					text = _1.Substring(num3 + 1, length);
					_2 = num3 + 1 + length;
				}
				if (dictionary.ContainsKey(key))
				{
					FieldInfo fieldInfo2 = dictionary.get_Item(key);
					if (fieldInfo2 != null)
					{
						object value = _0024yC(fieldInfo2.FieldType, text, _1: false);
						fieldInfo2.SetValue(obj, value);
					}
				}
			}
			num2 = _2 + 1;
			_2 = _1.IndexOf(';', num2);
			if (_2 > num)
			{
				break;
			}
		}
		return obj;
	}

	private static object _0024xC(Type _1, string _1)
	{
		IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(_1));
		if (string.IsNullOrEmpty(_1))
		{
			return list;
		}
		int num = _1.IndexOf(':');
		int.Parse(_1.Substring(0, num));
		int num2 = num + 1;
		int startIndex = num2;
		if (num2 < _1.Length && _1.get_Chars(num2) == '{')
		{
			startIndex = _0024VC(_1, num2);
		}
		for (startIndex = _1.IndexOf('|', startIndex); startIndex != -1; startIndex = _1.IndexOf('|', startIndex))
		{
			int length = startIndex - num2;
			string text = _1.Substring(num2, length);
			object value = _0024yC(_1, text, _1: false);
			list.Add(value);
			num2 = startIndex + 1;
			startIndex = ((num2 >= _1.Length || _1.get_Chars(num2) != '{') ? num2 : _0024VC(_1, num2));
		}
		if (num2 < _1.Length)
		{
			int length2 = _1.Length - num2;
			string text2 = _1.Substring(num2, length2);
			object value2 = _0024yC(_1, text2, _1: false);
			list.Add(value2);
		}
		return list;
	}

	public static bool _0024XC(string _1)
	{
		if (string.IsNullOrEmpty(_1) || (_1.get_Chars(0) == '"' && _1.get_Chars(1) == '"'))
		{
			return false;
		}
		return true;
	}

	public static object _0024yC(Type _1, string _1, bool _1)
	{
		if (!string.IsNullOrEmpty(_1) && _1 == "null")
		{
			return null;
		}
		if (_1.IsByRef)
		{
			_1 = _1.GetElementType();
		}
		bool flag = Utils._0024MC(_1);
		object obj = null;
		if (_1 | flag)
		{
			if (flag)
			{
				return _0024xC(_1.GetGenericArguments()[0], _1);
			}
			return _0024xC(_1, _1);
		}
		if (_1 == typeof(IProperty))
		{
			return AgentMeta._0024vB(_1);
		}
		if (Utils._0024nC(_1))
		{
			return _0024WC(_1, _1);
		}
		return Utils._0024iC(_1, _1);
	}

	public static string _0024YC(object _1)
	{
		string text = "";
		if (_1 != null)
		{
			Type type = _1.GetType();
			if (Utils._0024MC(type))
			{
				IList list = _1 as IList;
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
					text = $"{_1.GetHashCode():x08}";
				}
				else
				{
					text = "{";
					FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (FieldInfo fieldInfo in fields)
					{
						if (!fieldInfo.IsLiteral && !fieldInfo.IsInitOnly)
						{
							string arg3 = _0024YC(fieldInfo.GetValue(_1));
							text += $"{fieldInfo.Name}={arg3};";
						}
					}
					text += "}";
				}
			}
			else
			{
				text = _1.ToString();
			}
		}
		else
		{
			text = "null";
		}
		return text;
	}

	public static string _0024zC(string _1)
	{
		return Path.GetExtension(_1);
	}

	public static int _0024ZC(string _1, char _1, ref string _1)
	{
		int num = _1.IndexOf(_1);
		if (num != -1)
		{
			_1 = _1.Substring(0, num);
			return num;
		}
		return -1;
	}

	public static string _0024ad(string _1)
	{
		string text = _1;
		if (text.StartsWith("&quot;"))
		{
			text = text.Replace("&quot;", "\"");
		}
		return text;
	}

	public static List<string> _0024Ad(ref string _1)
	{
		List<string> list = new List<string>();
		_1 = _0024ad(_1);
		if (_1.StartsWith("\"") && _1.EndsWith("\""))
		{
			list.Add(_1);
			return list;
		}
		if (_1.StartsWith("const string "))
		{
			list.Add("const");
			list.Add("string");
			string text = _1.Substring(13);
			text = _0024ad(text);
			list.Add(text);
			_1 = "const string " + text;
			return list;
		}
		int num = 0;
		int i = 0;
		bool flag = false;
		for (; i < _1.Length; i++)
		{
			bool flag2 = false;
			char c = _1.get_Chars(i);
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
				string item = _0024bd(_1, num, i);
				list.Add(item);
				num = i + 1;
			}
		}
		string text2 = _0024bd(_1, num, i);
		if (text2.Length > 0)
		{
			list.Add(text2);
		}
		return list;
	}

	private static string _0024bd(string _1, int _1, int _1)
	{
		string text = "";
		int num = _1;
		while (num < _1)
		{
			text += _1.get_Chars(num++);
		}
		return text;
	}

	public static bool _0024Bd(Type _1, string _1, ref string _1, Dictionary<string, IInstanceMember> _1)
	{
		int num = 0;
		for (int i = 0; i < _1.Length; i++)
		{
			switch (_1.get_Chars(i))
			{
			case ';':
			case '{':
			case '}':
			{
				int num3 = num;
				while (num3 <= i)
				{
					_1 += _1.get_Chars(num3++);
				}
				num = i + 1;
				break;
			}
			case ' ':
			{
				string text = "";
				int num2 = num;
				while (_1.get_Chars(num2) != '=')
				{
					text += _1.get_Chars(num2++);
				}
				num2++;
				string text2 = _1.Substring(num2);
				string text3 = "";
				while (_1.get_Chars(num2) != ' ')
				{
					text3 += _1.get_Chars(num2++);
				}
				if (text3 == "static")
				{
					num2++;
					while (_1.get_Chars(num2) != ' ')
					{
						text3 += _1.get_Chars(num2++);
					}
				}
				string text4 = "";
				i++;
				while (_1.get_Chars(i) != ';')
				{
					text4 += _1.get_Chars(i++);
				}
				_1.set_Item(text, AgentMeta._0024vB(text2));
				num = i + 1;
				break;
			}
			}
		}
		return true;
	}
}
