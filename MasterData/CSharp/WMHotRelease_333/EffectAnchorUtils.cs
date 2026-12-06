using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class EffectAnchorUtils
{
	private const string GRID_ANCHOR = "grid";

	private static Dictionary<string, string> _effectAnchorsMap = new Dictionary<string, string>();

	private static Dictionary<string, bool> _effectAppendAttackerMap = new Dictionary<string, bool>();

	public static void Init()
	{
		TextAsset textAsset = WMResources.Load<TextAsset>("Battle/other/EffectAnchorsMap.json", showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			return;
		}
		object obj = WMJson.Deserialize(textAsset.text);
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		_effectAnchorsMap.Clear();
		_effectAppendAttackerMap.Clear();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			string[] array = item.Value.ToString().Split('_');
			_effectAnchorsMap.Add(item.Key, array[0]);
			if (array.Length > 1)
			{
				_effectAppendAttackerMap.Add(item.Key, array[1] == "1");
			}
			else
			{
				_effectAppendAttackerMap.Add(item.Key, value: false);
			}
		}
	}

	private static string GetEffectAnchorName(string effectName)
	{
		string result = "centre";
		if (_effectAnchorsMap.Count == 0)
		{
			return result;
		}
		if (_effectAnchorsMap.ContainsKey(effectName))
		{
			result = _effectAnchorsMap.get_Item(effectName);
		}
		return result;
	}

	public static bool IsDependAttacker(string effectName)
	{
		return false;
	}

	public static Transform GetEffectAnchor(string effectName, Transform spineTs)
	{
		string effectAnchorName = GetEffectAnchorName(effectName);
		Transform anchorByName = GetAnchorByName(effectAnchorName, spineTs);
		if (anchorByName == null)
		{
			if (WMUtilPlatform.IsEditor)
			{
				EditorDebug.LogWarning("未找到此特效的挂接点:", effectName, "  effectAnchorName:" + effectAnchorName);
			}
			return spineTs;
		}
		return anchorByName;
	}

	public static Transform GetAnchorByName(string anchorName, Transform spineTs, bool no2Null = false)
	{
		if (anchorName == string.Empty || spineTs == null)
		{
			return null;
		}
		if (anchorName == "grid")
		{
			return spineTs.parent;
		}
		Transform transform = spineTs.FindChildRecursive(anchorName);
		if (transform == null)
		{
			if (WMUtilPlatform.IsEditor)
			{
				EditorDebug.LogWarning("未找到挂接点:", anchorName);
			}
			if (!no2Null)
			{
				transform = spineTs;
			}
		}
		return transform;
	}

	public static void SaveEffectAnchor(GameObject unitPrefab)
	{
		string text = unitPrefab.name.Replace("(Clone)", string.Empty);
		Transform transform = unitPrefab.transform.Find("content/Spine");
		List<string> allAnchors = GetAllAnchors();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < allAnchors.Count; i++)
		{
			Transform transform2 = transform.FindChildRecursive(allAnchors.get_Item(i));
			if (transform2 == null)
			{
				continue;
			}
			string text2 = string.Empty;
			Transform parent = transform2.parent;
			int num = 0;
			while (parent.name != "Spine")
			{
				text2 = parent.name + "/" + text2;
				parent = parent.parent;
				if (num++ == 100)
				{
					EditorDebug.LogError(allAnchors.get_Item(i), "节点必须挂在Spine节点下面!");
					return;
				}
			}
			text2.TrimEnd('/');
			string text3 = WMUtils.Vector3ToString(transform2.localPosition);
			string text4 = WMUtils.Vector3ToString(transform2.localEulerAngles);
			string text5 = WMUtils.Vector3ToString(transform2.localScale);
			string value = text2 + "_" + text3 + "_" + text4 + "_" + text5;
			dictionary.Add(allAnchors.get_Item(i), value);
		}
		string text6 = WMJson.Serialize(dictionary);
		string text7 = Path.Combine(Application.dataPath, "./ResourcesHot/Battle/other/EffectAnchorsInfo/" + text + "_anchors.json");
		EditorDebug.LogError("文件保存成功，请提交SVN即可。文件字符数：", text6.Length, "，文件路径：", text7);
		WMUtilFile.IOWriteUTF8(text7, text6);
		EditorHelper.RefreshDataBase();
	}

	public static void LoadAnchors(GameObject unitPrefab, bool quiet = false)
	{
		string text = unitPrefab.name.Replace("(Clone)", string.Empty);
		Transform transform = unitPrefab.transform.Find("content/Spine");
		if (transform == null)
		{
			transform = unitPrefab.transform.Find("Spine");
		}
		TextAsset textAsset = WMResources.Load<TextAsset>("Battle/other/EffectAnchorsInfo/" + text + "_anchors.json");
		if (textAsset == null)
		{
			if (!quiet)
			{
				EditorDebug.LogError("没有找到此角色的挂接点信息配置文件: Assets/ResourcesHot/Battle/other/EffectAnchorsInfo/", text, "_anchors.json");
			}
			return;
		}
		object obj = WMJson.Deserialize(textAsset.text);
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			string key = item.Key;
			string[] array = item.Value.ToString().Split('_');
			Transform transform2 = transform.Find(array[0]);
			if (transform2 == null)
			{
				if (!quiet)
				{
					EditorDebug.LogError("未找到", key, "的父节点,需要手动重新设置anchorName节点!");
				}
				continue;
			}
			if (transform2.Find(key) != null)
			{
				break;
			}
			Transform transform3 = new GameObject(key).transform;
			transform3.parent = transform2;
			transform3.localPosition = WMUtils.StringToVector3(array[1]);
			transform3.localEulerAngles = WMUtils.StringToVector3(array[2]);
			transform3.localScale = WMUtils.StringToVector3(array[3]);
		}
	}

	public static List<string> GetAllAnchors()
	{
		TextAsset textAsset = WMResources.Load<TextAsset>("Battle/other/EffecAnchors.json", showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		object obj = WMJson.Deserialize(textAsset.text);
		List<object> list2 = obj as List<object>;
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i).ToString());
		}
		return list;
	}

	public static void ClearBonesAndAnchors(GameObject unitGo)
	{
		Transform transform = unitGo.transform.Find("content/Spine");
		if (transform == null)
		{
			transform = unitGo.transform.Find("Spine");
		}
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate(transform.GetChild(num).gameObject);
		}
	}

	public static bool IsBoneAnchor(Transform anchor)
	{
		if (anchor == null || anchor.parent == null || anchor.parent.name == "Spine")
		{
			return false;
		}
		return true;
	}
}
