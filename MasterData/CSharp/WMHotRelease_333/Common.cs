using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Common
{
	private static StringBuilder sharedBuilder = new StringBuilder();

	public static float Tick => Time.realtimeSinceStartup;

	public static List<MapGridItemCtrl> GetGrid9(GridVector center)
	{
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i != 0 || j != 0)
				{
					GridVector pos = center + new GridVector(i, j);
					MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
					if (byPos != null)
					{
						list.Add(byPos);
					}
				}
			}
		}
		return list;
	}

	public static void Assert(object obj, string errmsg = null)
	{
		if (obj == null || (obj is bool && !(bool)obj))
		{
			if (errmsg == null)
			{
				errmsg = "Assert Failed";
			}
			throw new Exception(errmsg);
		}
	}

	public static T GetOrAddComponent<T>(GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (val == null)
		{
			val = go.AddComponent<T>();
		}
		return val;
	}

	public static Transform AddChild(Transform parent, string childPath)
	{
		GameObject gameObject = CreateObj<GameObject>(childPath);
		SetParent(gameObject.transform, parent);
		return gameObject.transform;
	}

	public static void SetParent(Transform child, Transform parent)
	{
		child.SetParent(parent);
		RectTransform component = child.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition3D = Vector3.zero;
			component.sizeDelta = Vector3.zero;
			component.localRotation = Quaternion.Euler(Vector3.zero);
			component.localScale = Vector3.one;
		}
		else
		{
			child.localPosition = Vector3.zero;
			child.localRotation = Quaternion.Euler(Vector3.zero);
			child.localScale = Vector3.one;
		}
	}

	public static void InitFullRect(Transform trans)
	{
		RectTransform component = trans.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0f);
		component.anchorMax = new Vector2(1f, 1f);
		component.sizeDelta = Vector2.zero;
	}

	public static void ClearChilds(Transform parent)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
		}
	}

	public static T CreateObj<T>(string path) where T : UnityEngine.Object
	{
		UnityEngine.Object obj = WMResources.Load<T>(path);
		if (WMUtilPlatform.IsEditor)
		{
			Assert(obj != null, "load error path: " + path);
		}
		else
		{
			Assert(obj != null, path);
		}
		T val = UnityEngine.Object.Instantiate(obj) as T;
		if (WMUtilPlatform.IsEditor)
		{
			Assert(val != null, "instantiate error: " + path);
		}
		else
		{
			Assert(val != null, path);
		}
		return val;
	}

	public static string Vector3ToString(Vector3 v3, int remainDigits = 2)
	{
		return Math.Round((decimal)v3.x, remainDigits, MidpointRounding.AwayFromZero) + ";" + Math.Round((decimal)v3.y, remainDigits, MidpointRounding.AwayFromZero) + ";" + Math.Round((decimal)v3.z, remainDigits, MidpointRounding.AwayFromZero);
	}

	public static Vector3 StringToVector3(string sVector3, char seperator = ';')
	{
		if (string.IsNullOrEmpty(sVector3))
		{
			Debug.LogError("err!");
			return Vector3.zero;
		}
		sVector3 = sVector3.Trim();
		string[] array = sVector3.Split(seperator);
		if (array.Length != 3)
		{
			Debug.LogError("ERROR! 坐标错误！需要用英文分号分隔为3个部分，当前坐标:" + sVector3);
			return Vector3.zero;
		}
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		return new Vector3(x, y, z);
	}

	public static List<int> StringToListInt(string str, char seperator = ';')
	{
		List<int> list = new List<int>();
		string[] array = str.Split(seperator);
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			if (!int.TryParse(array[i], out result))
			{
				Debug.LogError("转换为int错误，完整str:" + str);
			}
			list.Add(result);
		}
		return list;
	}

	public static List<string> ListIntToListString(List<int> lst)
	{
		List<string> list = new List<string>();
		if (lst == null)
		{
			return list;
		}
		for (int i = 0; i < lst.Count; i++)
		{
			list.Add(lst.get_Item(i).ToString());
		}
		return list;
	}

	public static int[] stringArrToIntArr(string[] arr)
	{
		if (arr == null)
		{
			return null;
		}
		int[] array = new int[arr.Length];
		for (int i = 0; i < arr.Length; i++)
		{
			array[i] = int.Parse(arr[i]);
		}
		return array;
	}

	public static List<VALUE> DicValues<KEY, VALUE>(Dictionary<KEY, VALUE> dic)
	{
		List<VALUE> list = new List<VALUE>();
		foreach (KeyValuePair<KEY, VALUE> item in dic)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static List<KEY> DicKeys<KEY, VALUE>(Dictionary<KEY, VALUE> dic)
	{
		List<KEY> list = new List<KEY>();
		foreach (KeyValuePair<KEY, VALUE> item in dic)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public static void SetLayer(Transform obj, int layer)
	{
		Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
	}

	public static void DebugDrawCircle(Vector3 center, float radius, Color color)
	{
		if (HotApp.inst.IsEditor)
		{
			Vector3 start = center + new Vector3(radius, 0f, 0f);
			for (int i = 0; i < 30; i++)
			{
				float f = (float)(i + 1) / 30f * (float)Math.PI * 2f;
				Vector3 vector = center + new Vector3(Mathf.Cos(f) * radius, 0f, Mathf.Sin(f) * radius);
				Debug.DrawLine(start, vector, color);
				start = vector;
			}
		}
	}

	public static void DebugDrawPosition(Vector3 pos, Color color)
	{
		if (HotApp.inst.IsEditor)
		{
			Debug.DrawRay(pos, Vector3.up, color);
		}
	}

	public static string ReplaceJsonSpecialChars(string str)
	{
		char[] array = new char[3] { '\'', '\\', '/' };
		char[] array2 = new char[3] { '_', '_', '_' };
		if (array2.Length != array.Length)
		{
			throw new ArgumentException("length of oldValues and newVaules are not same");
		}
		StringBuilder stringBuilder = RequireBuilder(str);
		for (int i = 0; i < stringBuilder.Length; i++)
		{
			char c = stringBuilder.get_Chars(i);
			for (int j = 0; j < array.Length; j++)
			{
				if (c == array[j])
				{
					stringBuilder.set_Chars(i, array2[j]);
					break;
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static StringBuilder RequireBuilder(string content)
	{
		sharedBuilder.Length = 0;
		if (!string.IsNullOrEmpty(content))
		{
			sharedBuilder.Append(content);
		}
		return sharedBuilder;
	}

	public static string GetStringWithColor(string str, Color color)
	{
		return $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>" + str + "</color>";
	}

	public static List<int> ExplodeStringToInt(string path, string seperator)
	{
		List<int> list = new List<int>();
		string[] array = path.Split(seperator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i] != string.Empty)
			{
				int item = int.Parse(array[i]);
				list.Add(item);
			}
		}
		return list;
	}

	public static string[] ExplodeRemoveEmpty(string path, string seperator)
	{
		return path.Split(seperator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
	}

	public static float DistanceSq(Vector3 a, Vector3 b)
	{
		Vector3 vector = a - b;
		return Vector3.Dot(vector, vector);
	}

	public static bool IsReachedPosition(Vector3 checkPosition, Vector3 targetPosition, float moveDist)
	{
		if (moveDist > 0f)
		{
			float num = DistanceSq(checkPosition, targetPosition);
			if (num < moveDist * moveDist || num <= 0.01f)
			{
				return true;
			}
		}
		return false;
	}

	public static float GetParameterByIndex(string parameter, int index)
	{
		if (parameter == string.Empty)
		{
			return 0f;
		}
		string[] array = parameter.Split(';');
		if (index >= array.Length)
		{
			return 0f;
		}
		return float.Parse(array[index]);
	}

	public static T DestroyOldScriptsAndAddNew<T>(GameObject go) where T : HotBehaviour
	{
		HotBehaviour[] hotComponents = go.GetHotComponents<HotBehaviour>();
		for (int i = 0; i < hotComponents.Length; i++)
		{
			HotBehaviour.Destroy(hotComponents[i].hotRef);
		}
		return go.AddHotComponent<T>();
	}

	public static void ChangeLayer(Transform ts, int layer)
	{
		for (int i = 0; i < ts.childCount; i++)
		{
			Transform child = ts.GetChild(i);
			child.gameObject.layer = layer;
			ChangeLayer(child, layer);
		}
	}
}
