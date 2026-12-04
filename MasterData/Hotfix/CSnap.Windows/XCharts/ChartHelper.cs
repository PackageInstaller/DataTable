using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace XCharts;

public static class ChartHelper
{
	private static StringBuilder s_Builder = new StringBuilder();

	public static StringBuilder sb => s_Builder;

	public static string Cancat(string str1, string str2)
	{
		s_Builder.Length = 0;
		s_Builder.Append(str1).Append(str2);
		return s_Builder.ToString();
	}

	public static string Cancat(string str1, int i)
	{
		s_Builder.Length = 0;
		s_Builder.Append(str1).Append(ChartCached.IntToStr(i));
		return s_Builder.ToString();
	}

	public static void SetActive(GameObject gameObject, bool active)
	{
		SetActive(gameObject.transform, active);
	}

	public static void SetActive(Image image, bool active)
	{
		if (!(image == null))
		{
			SetActive(image.gameObject, active);
		}
	}

	public static void SetActive(Text text, bool active)
	{
		if (!(text == null))
		{
			SetActive(text.gameObject, active);
		}
	}

	public static void SetActive(Transform transform, bool active)
	{
		if (active)
		{
			transform.localScale = Vector3.one;
		}
		else
		{
			transform.localScale = Vector3.zero;
		}
	}

	public static void HideAllObject(GameObject obj, string match = null)
	{
		HideAllObject(obj.transform, match);
	}

	public static void HideAllObject(Transform parent, string match = null)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			if (match == null)
			{
				SetActive(parent.GetChild(i), active: false);
				continue;
			}
			Transform child = parent.GetChild(i);
			if (child.name.StartsWith(match))
			{
				SetActive(child, active: false);
			}
		}
	}

	public static void DestroyAllChildren(Transform parent)
	{
		if (parent == null)
		{
			return;
		}
		while (parent.childCount > 0)
		{
			Transform child = parent.GetChild(0);
			if (child != null)
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
	}

	public static string GetFullName(Transform transform)
	{
		string text = transform.name;
		Transform transform2 = transform;
		while ((bool)transform2.transform.parent)
		{
			text = text + "/" + transform2.transform.parent.name;
			transform2 = transform2.transform.parent;
		}
		return text;
	}

	public static T GetOrAddComponent<T>(Transform transform) where T : Component
	{
		return GetOrAddComponent<T>(transform.gameObject);
	}

	public static T GetOrAddComponent<T>(GameObject gameObject) where T : Component
	{
		if (gameObject.GetComponent<T>() == null)
		{
			gameObject.AddComponent<T>();
		}
		return gameObject.GetComponent<T>();
	}

	public static GameObject AddObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta)
	{
		GameObject gameObject;
		if ((bool)parent.Find(name))
		{
			gameObject = parent.Find(name).gameObject;
			gameObject.SetActive(value: true);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
		}
		else
		{
			gameObject = new GameObject();
			gameObject.name = name;
			gameObject.transform.SetParent(parent);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
		}
		RectTransform orAddComponent = GetOrAddComponent<RectTransform>(gameObject);
		orAddComponent.localPosition = Vector3.zero;
		orAddComponent.sizeDelta = sizeDelta;
		orAddComponent.anchorMin = anchorMin;
		orAddComponent.anchorMax = anchorMax;
		orAddComponent.pivot = pivot;
		return gameObject;
	}

	public static Text AddTextObject(string name, Transform parent, Font font, Color color, TextAnchor anchor, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta, int fontSize = 14, float rotate = 0f, FontStyle fontStyle = FontStyle.Normal)
	{
		GameObject gameObject = AddObject(name, parent, anchorMin, anchorMax, pivot, sizeDelta);
		Text orAddComponent = GetOrAddComponent<Text>(gameObject);
		orAddComponent.font = font;
		orAddComponent.fontSize = fontSize;
		orAddComponent.fontStyle = fontStyle;
		orAddComponent.text = "Text";
		orAddComponent.alignment = anchor;
		orAddComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
		orAddComponent.verticalOverflow = VerticalWrapMode.Overflow;
		orAddComponent.color = color;
		gameObject.transform.localEulerAngles = new Vector3(0f, 0f, rotate);
		RectTransform orAddComponent2 = GetOrAddComponent<RectTransform>(gameObject);
		orAddComponent2.localPosition = Vector3.zero;
		orAddComponent2.sizeDelta = sizeDelta;
		orAddComponent2.anchorMin = anchorMin;
		orAddComponent2.anchorMax = anchorMax;
		orAddComponent2.pivot = pivot;
		return gameObject.GetComponent<Text>();
	}

	public static Button AddButtonObject(string name, Transform parent, Font font, int fontSize, Color color, TextAnchor anchor, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta)
	{
		GameObject gameObject = AddObject(name, parent, anchorMin, anchorMax, pivot, sizeDelta);
		GetOrAddComponent<Image>(gameObject);
		GetOrAddComponent<Button>(gameObject);
		Text text = AddTextObject("Text", gameObject.transform, font, color, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), sizeDelta, fontSize);
		text.rectTransform.offsetMin = Vector2.zero;
		text.rectTransform.offsetMax = Vector2.zero;
		return gameObject.GetComponent<Button>();
	}

	internal static GameObject AddTooltipContent(string name, Transform parent, Font font, int fontSize, FontStyle fontStyle)
	{
		Vector2 anchorMax = new Vector2(0f, 1f);
		Vector2 anchorMin = new Vector2(0f, 1f);
		Vector2 pivot = new Vector2(0f, 1f);
		Vector2 sizeDelta = new Vector2(100f, 100f);
		GameObject gameObject = AddObject(name, parent, anchorMin, anchorMax, pivot, sizeDelta);
		GetOrAddComponent<Image>(gameObject).color = Color.black;
		Text text = AddTextObject("Text", gameObject.transform, font, Color.white, TextAnchor.UpperLeft, anchorMin, anchorMax, pivot, sizeDelta, fontSize, 0f, fontStyle);
		text.text = "Text";
		text.transform.localPosition = new Vector2(3f, -3f);
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	public static GameObject AddIcon(string name, Transform parent, float width, float height)
	{
		Vector2 anchorMax = new Vector2(0.5f, 0.5f);
		Vector2 anchorMin = new Vector2(0.5f, 0.5f);
		Vector2 pivot = new Vector2(0.5f, 0.5f);
		Vector2 sizeDelta = new Vector2(width, height);
		GameObject gameObject = AddObject(name, parent, anchorMin, anchorMax, pivot, sizeDelta);
		GetOrAddComponent<Image>(gameObject);
		return gameObject;
	}

	internal static GameObject AddSerieLabel(string name, Transform parent, Font font, Color textColor, Color backgroundColor, int fontSize, FontStyle fontStyle, float rotate, float width, float height)
	{
		Vector2 anchorMin = new Vector2(0.5f, 0.5f);
		Vector2 anchorMax = new Vector2(0.5f, 0.5f);
		Vector2 pivot = new Vector2(0.5f, 0.5f);
		Vector2 sizeDelta = ((width != 0f && height != 0f) ? new Vector2(width, height) : new Vector2(50f, fontSize + 2));
		GameObject gameObject = AddObject(name, parent, anchorMin, anchorMax, pivot, sizeDelta);
		gameObject.transform.localEulerAngles = new Vector3(0f, 0f, rotate);
		Text text = AddTextObject("Text", gameObject.transform, font, textColor, TextAnchor.MiddleCenter, anchorMin, anchorMax, pivot, sizeDelta, fontSize, 0f, fontStyle);
		text.text = "Text";
		text.transform.localPosition = new Vector2(0f, 0f);
		text.transform.localEulerAngles = Vector3.zero;
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	internal static GameObject AddTooltipLabel(string name, Transform parent, Font font, Vector2 pivot)
	{
		Vector2 anchorMax = new Vector2(0f, 0f);
		Vector2 anchorMin = new Vector2(0f, 0f);
		Vector2 sizeDelta = new Vector2(100f, 50f);
		GameObject gameObject = AddObject(name, parent, anchorMin, anchorMax, pivot, sizeDelta);
		gameObject.transform.localPosition = Vector3.zero;
		GetOrAddComponent<Image>(gameObject).color = Color.black;
		Text text = AddTextObject("Text", gameObject.transform, font, Color.white, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(1f, 1f), sizeDelta, 16);
		text.GetComponent<RectTransform>().offsetMin = Vector2.zero;
		text.GetComponent<RectTransform>().offsetMax = Vector2.zero;
		text.text = "Text";
		return gameObject;
	}

	public static void GetPointList(ref List<Vector3> posList, Vector3 sp, Vector3 ep, float k = 30f)
	{
		Vector3 normalized = (ep - sp).normalized;
		float num = Vector3.Distance(sp, ep);
		int num2 = (int)(num / k);
		posList.Clear();
		posList.Add(sp);
		for (int i = 1; i < num2; i++)
		{
			posList.Add(sp + normalized * num * i / num2);
		}
		posList.Add(ep);
	}

	public static void GetBezierList(ref List<Vector3> posList, Vector3 sp, Vector3 ep, Vector3 lsp, Vector3 nep, float smoothness = 2f, float k = 2f)
	{
		float num = Mathf.Abs(sp.x - ep.x);
		Vector3 normalized = (ep - sp).normalized;
		float num2 = num / k;
		Vector3 vector;
		if (lsp == sp)
		{
			vector = sp + num / k * normalized * 1f;
			vector.y = sp.y;
			vector = sp;
		}
		else
		{
			vector = sp + (ep - lsp).normalized * num2;
		}
		Vector3 cp = ((!(nep == ep)) ? (ep - (nep - sp).normalized * num2) : ep);
		num = Vector3.Distance(sp, ep);
		int num3 = (int)(num / ((smoothness <= 0f) ? 2f : smoothness));
		if (num3 < 1)
		{
			num3 = (int)(num / 0.5f);
		}
		if (num3 < 4)
		{
			num3 = 4;
		}
		GetBezierList2(ref posList, sp, ep, num3, vector, cp);
	}

	public static void GetBezierListVertical(ref List<Vector3> posList, Vector3 sp, Vector3 ep, float smoothness = 2f, float k = 2f)
	{
		Vector3 normalized = (ep - sp).normalized;
		float num = Vector3.Distance(sp, ep);
		Vector3 cp = sp + num / k * normalized * 1f;
		Vector3 cp2 = sp + num / k * normalized * (k - 1f);
		cp.x = sp.x;
		cp2.x = ep.x;
		int segment = (int)(num / ((smoothness <= 0f) ? 2f : smoothness));
		GetBezierList2(ref posList, sp, ep, segment, cp, cp2);
	}

	public static List<Vector3> GetBezierList(Vector3 sp, Vector3 ep, int segment, Vector3 cp)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < segment; i++)
		{
			list.Add(GetBezier((float)i / (float)segment, sp, cp, ep));
		}
		list.Add(ep);
		return list;
	}

	public static void GetBezierList2(ref List<Vector3> posList, Vector3 sp, Vector3 ep, int segment, Vector3 cp, Vector3 cp2)
	{
		posList.Clear();
		if (posList.Capacity < segment + 1)
		{
			posList.Capacity = segment + 1;
		}
		for (int i = 0; i < segment; i++)
		{
			posList.Add(GetBezier2((float)i / (float)segment, sp, cp, cp2, ep));
		}
		posList.Add(ep);
	}

	public static Vector3 GetBezier(float t, Vector3 sp, Vector3 cp, Vector3 ep)
	{
		Vector3 vector = sp + (cp - sp) * t;
		Vector3 vector2 = cp + (ep - cp) * t;
		return vector + (vector2 - vector) * t;
	}

	public static Vector3 GetBezier2(float t, Vector3 sp, Vector3 p1, Vector3 p2, Vector3 ep)
	{
		t = Mathf.Clamp01(t);
		float num = 1f - t;
		return num * num * num * sp + 3f * num * num * t * p1 + 3f * num * t * t * p2 + t * t * t * ep;
	}

	public static bool IsValueEqualsColor(Color32 color1, Color32 color2)
	{
		if (color1.a == color2.a && color1.b == color2.b && color1.g == color2.g)
		{
			return color1.r == color2.r;
		}
		return false;
	}

	public static bool IsValueEqualsVector2(Vector2 v1, Vector2 v2)
	{
		if (v1.x == v2.x)
		{
			return v1.y == v2.y;
		}
		return false;
	}

	public static bool IsValueEqualsVector3(Vector3 v1, Vector3 v2)
	{
		if (v1.x == v2.x && v1.y == v2.y)
		{
			return v1.z == v2.z;
		}
		return false;
	}

	public static bool IsValueEqualsList<T>(List<T> list1, List<T> list2)
	{
		if (list1 == null || list2 == null)
		{
			return false;
		}
		if (list1.Count != list2.Count)
		{
			return false;
		}
		for (int i = 0; i < list1.Count; i++)
		{
			if (!list1.get_Item(i).Equals(list2.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public static List<float> ParseFloatFromString(string jsonData)
	{
		List<float> list = new List<float>();
		if (string.IsNullOrEmpty(jsonData))
		{
			return list;
		}
		int num = jsonData.IndexOf("[");
		int num2 = jsonData.IndexOf("]");
		string text = jsonData.Substring(num + 1, num2 - num - 1);
		if (text.IndexOf("],") > -1 || text.IndexOf("] ,") > -1)
		{
			string[] array = text.Split(new string[2] { "],", "] ," }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				text = array[i];
			}
			return list;
		}
		string[] array2 = text.Split(',');
		for (int j = 0; j < array2.Length; j++)
		{
			list.Add(float.Parse(array2[j].Trim()));
		}
		return list;
	}

	public static List<string> ParseStringFromString(string jsonData)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(jsonData))
		{
			return list;
		}
		string pattern = "[\"'](.*?)[\"']";
		if (Regex.IsMatch(jsonData, pattern))
		{
			foreach (Match item in Regex.Matches(jsonData, pattern))
			{
				list.Add(item.Groups.get_Item(1).Value);
			}
		}
		return list;
	}

	public static Color32 GetColor(string hexColorStr)
	{
		ColorUtility.TryParseHtmlString(hexColorStr, out var color);
		return color;
	}

	public static float GetMaxDivisibleValue(float max)
	{
		if (max == 0f)
		{
			return 0f;
		}
		if (max > -1f && max < 1f)
		{
			int num = 1;
			int num2 = (int)(max * Mathf.Pow(10f, num));
			while (num2 == 0 && num < 12)
			{
				num++;
				num2 = (int)(max * Mathf.Pow(10f, num));
			}
			if (max > 0f)
			{
				return 1f / Mathf.Pow(10f, num - 1);
			}
			return -1f / Mathf.Pow(10f, num);
		}
		int num3 = Mathf.CeilToInt(Mathf.Abs(max));
		int i;
		for (i = 1; (float)num3 / Mathf.Pow(10f, i) > 10f; i++)
		{
		}
		float num4 = num3;
		if (num4 > 10f)
		{
			num4 = (float)num3 - (float)num3 % Mathf.Pow(10f, i);
			num4 += ((max > 0f) ? Mathf.Pow(10f, i) : (0f - Mathf.Pow(10f, i)));
		}
		if (max < 0f)
		{
			return -Mathf.CeilToInt(num4);
		}
		return Mathf.CeilToInt(num4);
	}

	public static float GetMinDivisibleValue(float min)
	{
		if (min == 0f)
		{
			return 0f;
		}
		if (min > -1f && min < 1f)
		{
			int num = 1;
			int num2 = (int)(min * Mathf.Pow(10f, num));
			while (num2 == 0 && num < 12)
			{
				num++;
				num2 = (int)(min * Mathf.Pow(10f, num));
			}
			if (min > 0f)
			{
				return 1f / Mathf.Pow(10f, num);
			}
			return -1f / Mathf.Pow(10f, num - 1);
		}
		int num3 = Mathf.FloorToInt(Mathf.Abs(min));
		int i;
		for (i = 1; (float)num3 / Mathf.Pow(10f, i) > 10f; i++)
		{
		}
		float num4 = num3;
		if (num4 > 10f)
		{
			num4 = (float)num3 - (float)num3 % Mathf.Pow(10f, i);
			num4 += ((min < 0f) ? Mathf.Pow(10f, i) : (0f - Mathf.Pow(10f, i)));
		}
		if (min < 0f)
		{
			return -Mathf.FloorToInt(num4);
		}
		return Mathf.FloorToInt(num4);
	}

	public static int GetFloatAccuracy(float value)
	{
		if (value > 1f || value < -1f)
		{
			return 0;
		}
		int num = 1;
		int num2 = (int)(value * Mathf.Pow(10f, num));
		while (num2 == 0 && num < 12)
		{
			num++;
			num2 = (int)(value * Mathf.Pow(10f, num));
		}
		if (num == 12 && (value == 0f || value == 1f))
		{
			return 1;
		}
		return num;
	}

	public static void AddEventListener(GameObject obj, EventTriggerType type, UnityAction<BaseEventData> call)
	{
		EventTrigger orAddComponent = GetOrAddComponent<EventTrigger>(obj.gameObject);
		EventTrigger.Entry entry = new EventTrigger.Entry();
		entry.eventID = type;
		entry.callback = new EventTrigger.TriggerEvent();
		entry.callback.AddListener(call);
		orAddComponent.triggers.Add(entry);
	}

	public static void ClearEventListener(GameObject obj)
	{
		EventTrigger component = obj.GetComponent<EventTrigger>();
		if (component != null)
		{
			component.triggers.Clear();
		}
	}

	public static Vector3 GetIntersection(Vector3 lineAStart, Vector3 lineAEnd, Vector3 lineBStart, Vector3 lineBEnd)
	{
		float x = lineAStart.x;
		float y = lineAStart.y;
		float x2 = lineAEnd.x;
		float y2 = lineAEnd.y;
		float x3 = lineBStart.x;
		float y3 = lineBStart.y;
		float x4 = lineBEnd.x;
		float y4 = lineBEnd.y;
		if (x == x2 && x3 == x4 && x == x3)
		{
			return Vector3.zero;
		}
		if (y == y2 && y3 == y4 && y == y3)
		{
			return Vector3.zero;
		}
		if (x == x2 && x3 == x4)
		{
			return Vector3.zero;
		}
		if (y == y2 && y3 == y4)
		{
			return Vector3.zero;
		}
		float num3;
		float y5;
		if (x == x2)
		{
			float num = (y4 - y3) / (x4 - x3);
			float num2 = (0f - num) * x3 + y3;
			num3 = x;
			y5 = num2 + num * x;
		}
		else if (x3 == x4)
		{
			float num4 = (y2 - y) / (x2 - x);
			float num5 = (0f - num4) * x + y;
			num3 = x3;
			y5 = num5 + num4 * x3;
		}
		else
		{
			float num6 = (y2 - y) / (x2 - x);
			float num7 = (0f - num6) * x + y;
			float num8 = (y4 - y3) / (x4 - x3);
			float num9 = (0f - num8) * x3 + y3;
			num3 = (num7 - num9) / (num8 - num6);
			y5 = num9 + num8 * num3;
		}
		if (IsInsideLine(lineAStart, lineAEnd, num3, y5) && IsInsideLine(lineBStart, lineBEnd, num3, y5))
		{
			return new Vector3(num3, y5, 0f);
		}
		return Vector3.zero;
	}

	private static bool IsInsideLine(Vector3 start, Vector3 end, float x, float y)
	{
		if ((x >= start.x && x <= end.x) || (x >= end.x && x <= start.x))
		{
			if (!(y >= start.y) || !(y <= end.y))
			{
				if (y >= end.y)
				{
					return y <= start.y;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static Vector3 RotateRound(Vector3 position, Vector3 center, Vector3 axis, float angle)
	{
		Vector3 vector = Quaternion.AngleAxis(angle, axis) * (position - center);
		return center + vector;
	}

	public static Vector3 GetPosition(Vector3 center, float angle, float radius)
	{
		float f = angle * (MathF.PI / 180f);
		float x = Mathf.Sin(f) * radius;
		float y = Mathf.Cos(f) * radius;
		return center + new Vector3(x, y);
	}
}
