using System.Collections.Generic;
using UnityEngine;

namespace XCharts;

public static class ChartCached
{
	private static Dictionary<float, string> s_ValueToF1Str = new Dictionary<float, string>(1000);

	private static Dictionary<float, string> s_ValueToE1Str = new Dictionary<float, string>(1000);

	private static Dictionary<float, string> s_ValueToF2Str = new Dictionary<float, string>(1000);

	private static Dictionary<float, string> s_ValueToE2Str = new Dictionary<float, string>(1000);

	private static Dictionary<float, string> s_ValueToFnStr = new Dictionary<float, string>(1000);

	private static Dictionary<float, string> s_ValueToEnStr = new Dictionary<float, string>(1000);

	private static Dictionary<float, string> s_ValueToFStr = new Dictionary<float, string>(1000);

	private static Dictionary<float, string> s_ValueToEStr = new Dictionary<float, string>(1000);

	private static Dictionary<int, string> s_IntToStr = new Dictionary<int, string>(1000);

	private static Dictionary<int, string> s_IntToFn = new Dictionary<int, string>(20);

	private static Dictionary<Color, string> s_ColorToStr = new Dictionary<Color, string>(1000);

	private static Dictionary<int, string> s_SerieLabelName = new Dictionary<int, string>(1000);

	private static Dictionary<int, string> s_AxisLabelName = new Dictionary<int, string>(1000);

	public static string FloatToStr(float value, int f = 0, bool forceE = false)
	{
		Dictionary<float, string> dictionary;
		if (f == 0)
		{
			dictionary = (forceE ? s_ValueToEStr : s_ValueToFStr);
		}
		dictionary = f switch
		{
			1 => forceE ? s_ValueToE1Str : s_ValueToF1Str, 
			2 => forceE ? s_ValueToE2Str : s_ValueToF2Str, 
			_ => forceE ? s_ValueToEnStr : s_ValueToFnStr, 
		};
		if (dictionary.ContainsKey(value))
		{
			return dictionary.get_Item(value);
		}
		switch (f)
		{
		case 0:
			dictionary.set_Item(value, forceE ? value.ToString("E0") : value.ToString());
			break;
		case 1:
			dictionary.set_Item(value, forceE ? value.ToString("E1") : value.ToString("f1"));
			break;
		case 2:
			dictionary.set_Item(value, forceE ? value.ToString("E2") : value.ToString("f2"));
			break;
		default:
			dictionary.set_Item(value, ((f > 3) | forceE) ? value.ToString("E0") : value.ToString(GetFn(f)));
			break;
		}
		return dictionary.get_Item(value);
	}

	private static string GetFn(int f)
	{
		if (s_IntToFn.ContainsKey(f))
		{
			return s_IntToFn.get_Item(f);
		}
		s_IntToFn.set_Item(f, "f" + f);
		return s_IntToFn.get_Item(f);
	}

	public static string IntToStr(int value)
	{
		if (s_IntToStr.ContainsKey(value))
		{
			return s_IntToStr.get_Item(value);
		}
		s_IntToStr.set_Item(value, value.ToString());
		return s_IntToStr.get_Item(value);
	}

	public static string ColorToStr(Color color)
	{
		if (s_ColorToStr.ContainsKey(color))
		{
			return s_ColorToStr.get_Item(color);
		}
		s_ColorToStr.set_Item(color, ColorUtility.ToHtmlStringRGBA(color));
		return s_ColorToStr.get_Item(color);
	}

	internal static string GetSerieLabelName(string prefix, int i, int j)
	{
		int key = i * 10000000 + j;
		if (s_SerieLabelName.ContainsKey(key))
		{
			return s_SerieLabelName.get_Item(key);
		}
		string text = prefix + "_" + i + "_" + j;
		s_SerieLabelName.set_Item(key, text);
		return text;
	}

	internal static string GetAxisLabelName(string prefix, bool isYAxis, int axisIndex, int i)
	{
		int key = ((!isYAxis) ? 1 : 2) * 1000000 + (axisIndex + 1) * 100000 + i;
		if (s_AxisLabelName.ContainsKey(key))
		{
			return s_AxisLabelName.get_Item(key);
		}
		string text = prefix + "_" + axisIndex + "_" + i;
		s_AxisLabelName.set_Item(key, text);
		return text;
	}
}
