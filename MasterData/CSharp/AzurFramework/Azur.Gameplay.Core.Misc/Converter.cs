using System;
using System.Runtime.CompilerServices;
using System.Text;
using LitJson;
using UnityEngine;

namespace Azur.Gameplay.Core.Misc;

public static class Converter
{
	private static WeakReference<StringBuilder> _WeakBuilder = new WeakReference<StringBuilder>(null);

	public static bool TryParseBool(string value, out bool result)
	{
		result = false;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		if (value.MEquals("1") || value.MEquals("true", ignoreCase: true))
		{
			result = true;
			return true;
		}
		if (value.MEquals("0") || value.MEquals("false", ignoreCase: true))
		{
			result = false;
			return true;
		}
		return false;
	}

	public static bool ParseBool(int value)
	{
		return value != 0;
	}

	public static bool TryParseLong(string value, out long result)
	{
		result = 0L;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		value = value.Trim();
		return long.TryParse(value, out result);
	}

	public static bool TryParseInt(string value, out int result)
	{
		result = 0;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		value = value.Trim();
		return int.TryParse(value, out result);
	}

	public static bool TryParseFloat(string value, out float result)
	{
		result = 0f;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		value = value.Trim();
		return float.TryParse(value, out result);
	}

	public static bool TryParseDouble(string value, out double result)
	{
		result = 0.0;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		value = value.Trim();
		return double.TryParse(value, out result);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int ToInt(float x, float m = 1000f)
	{
		return (int)(x * m + 0.5f);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static float ToFloat(int x, float m = 0.001f)
	{
		return (float)x * m;
	}

	public static Color HexColor(string hex)
	{
		if (ColorUtility.TryParseHtmlString(hex, out var color))
		{
			return color;
		}
		return Color.white;
	}

	public static Color StrRGBA2Color(string values)
	{
		string[] array = values.Split(',');
		if (array.Length == 4)
		{
			TryParseFloat(array[0], out var result);
			TryParseFloat(array[1], out var result2);
			TryParseFloat(array[2], out var result3);
			TryParseFloat(array[3], out var result4);
			return new Color(result, result2, result3, result4);
		}
		return Color.black;
	}

	public static string ColorToRGBAStr(Color value)
	{
		return value.r + "," + value.g + "," + value.b + "," + value.a;
	}

	public static Vector3 Str2V3(string values, Vector3 defaultValue, char splitChar = ',')
	{
		if (string.IsNullOrEmpty(values))
		{
			return defaultValue;
		}
		string[] array = values.Split(splitChar);
		if (array.Length == 3)
		{
			TryParseFloat(array[0], out var result);
			TryParseFloat(array[1], out var result2);
			TryParseFloat(array[2], out var result3);
			return new Vector3(result, result2, result3);
		}
		return defaultValue;
	}

	public static string V3ToString(Vector3 value, char splitChar = ',')
	{
		return StringTool.Concat(value.x, splitChar, value.y, splitChar, value.z);
	}

	public static Vector2 Str2V2(string str, Vector2 defaultValue, char splitChar = ',')
	{
		if (string.IsNullOrEmpty(str))
		{
			return defaultValue;
		}
		string[] array = str.Split(splitChar);
		if (array.Length == 2)
		{
			TryParseFloat(array[0], out var result);
			TryParseFloat(array[1], out var result2);
			return new Vector2(result, result2);
		}
		return defaultValue;
	}

	public static string V2ToString(Vector2 value, char splitChar = ',')
	{
		return StringTool.Concat(value.x, splitChar, value.y);
	}

	public static string ToJson<T>(T obj, bool pretty = false)
	{
		if (!_WeakBuilder.TryGetTarget(out var target) || target == null)
		{
			target = new StringBuilder(1024);
			_WeakBuilder.SetTarget(target);
		}
		else
		{
			target.Clear();
		}
		target.Clear();
		JsonWriter jsonWriter = new JsonWriter(target);
		jsonWriter.PrettyPrint = pretty;
		JsonMapper.ToJson(obj, jsonWriter);
		string result = target.ToString();
		target.Clear();
		return result;
	}

	public static string ToPrettyJson<T>(T obj)
	{
		return ToJson(obj, pretty: true);
	}

	public static T FromJson<T>(string json)
	{
		return JsonMapper.ToObject<T>(json);
	}
}
