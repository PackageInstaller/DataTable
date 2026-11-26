using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public abstract class CsvTypeConvertor
{
	public static int TYPE_V3 = typeof(Vector3).MetadataToken;

	public static int TYPE_INT = typeof(int).MetadataToken;

	public static int TYPE_FLOAT = typeof(float).MetadataToken;

	public static int TYPE_LONG = typeof(long).MetadataToken;

	public static int TYPE_BOOL = typeof(bool).MetadataToken;

	public static int TYPE_STRING = typeof(string).MetadataToken;

	public const char DEFAULT_SEPARATOR = ',';

	private const char ESCAPE_CHAR = '"';

	private const char CR = '\r';

	private const char LF = '\n';

	private const string CRLF = "\r\n";

	private static char s_Separator = ',';

	private static StringBuilder stringBuilder = new StringBuilder();

	public static string FixedToCsv(string str, char separator = ',')
	{
		int length = str.Length;
		stringBuilder.Clear();
		bool flag = false;
		for (int i = 0; i < length; i++)
		{
			char c = str.get_Chars(i);
			if (c == separator)
			{
				flag = true;
			}
			else
			{
				switch (c)
				{
				case '\n':
				case '\r':
					flag = true;
					break;
				case '"':
					stringBuilder.Append('"');
					flag = true;
					break;
				}
			}
			stringBuilder.Append(c);
		}
		if (flag)
		{
			stringBuilder.Insert(0, "\"");
			stringBuilder.Append("\"");
		}
		return stringBuilder.ToString();
	}

	public static string ConvertToString(object value)
	{
		if (value is Vector3 v)
		{
			return ToDot3String(v);
		}
		if (value is float x)
		{
			return ToDot3Float(x);
		}
		if (value is long value2)
		{
			stringBuilder.Clear();
			stringBuilder.Append(value2);
			return stringBuilder.ToString();
		}
		if (value is bool)
		{
			if (!(bool)value)
			{
				return "0";
			}
			return "1";
		}
		if (value is List<string> values)
		{
			return string.Join("|", values);
		}
		if (value is List<int> values2)
		{
			return string.Join("|", values2);
		}
		if (value is List<float> values3)
		{
			return string.Join("|", values3);
		}
		if (value != null)
		{
			return value.ToString();
		}
		return string.Empty;
	}

	public static object ConvertFromString(string str, Type type, out bool success)
	{
		success = false;
		if (string.IsNullOrEmpty(str))
		{
			success = true;
			return null;
		}
		int metadataToken = type.MetadataToken;
		if (metadataToken == TYPE_STRING)
		{
			success = true;
			return str;
		}
		if (metadataToken == TYPE_V3)
		{
			success = true;
			return ToVector3(str);
		}
		if (metadataToken == TYPE_LONG)
		{
			success = Converter.TryParseLong(str, out var result);
			if (!success)
			{
				MJLog.LogError(StringTool.Format("csv数据转化失败：{0}", str));
			}
			return result;
		}
		if (metadataToken == TYPE_INT)
		{
			success = Converter.TryParseInt(str, out var result2);
			if (!success)
			{
				MJLog.LogError(StringTool.Format("csv数据转化失败：{0}", str));
			}
			return result2;
		}
		if (metadataToken == TYPE_FLOAT)
		{
			success = Converter.TryParseFloat(str, out var result3);
			if (!success)
			{
				MJLog.LogError(StringTool.Format("csv数据转化失败：{0}", str));
			}
			return result3;
		}
		if (metadataToken == TYPE_BOOL)
		{
			success = Converter.TryParseBool(str, out var result4);
			if (!success)
			{
				MJLog.LogError(StringTool.Format("csv数据转化失败：{0}", str));
			}
			return result4;
		}
		if (type == typeof(List<string>))
		{
			try
			{
				success = true;
				return str.Split('|').ToList();
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
				throw;
			}
		}
		if (type == typeof(List<int>))
		{
			string[] array = str.Split('|');
			List<int> list = new List<int>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				Converter.TryParseInt(array[i], out var result5);
				list.Add(result5);
			}
			success = true;
			return list;
		}
		if (type == typeof(List<float>))
		{
			string[] array2 = str.Split('|');
			List<float> list2 = new List<float>(array2.Length);
			for (int j = 0; j < array2.Length; j++)
			{
				Converter.TryParseFloat(array2[j], out var result6);
				list2.Add(result6);
			}
			success = true;
			return list2;
		}
		return null;
	}

	public static string ToDot3String(Vector3 v3, char sign = '|')
	{
		float num = Mathf.Round(v3.x * 1000f) / 1000f;
		float num2 = Mathf.Round(v3.y * 1000f) / 1000f;
		float num3 = Mathf.Round(v3.z * 1000f) / 1000f;
		return $"{num}{sign}{num2}{sign}{num3}";
	}

	public static Vector3 ToVector3(string str, char splitSign = '|')
	{
		string[] array = str.Split(splitSign);
		return array.Length switch
		{
			3 => new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2])), 
			2 => (Vector3)new Vector2(float.Parse(array[0]), float.Parse(array[1])), 
			_ => Vector3.zero, 
		};
	}

	private static string ToDot3Float(float x, char sign = '|')
	{
		x = Mathf.Round(x * 1000f) / 1000f;
		return x.ToString();
	}
}
