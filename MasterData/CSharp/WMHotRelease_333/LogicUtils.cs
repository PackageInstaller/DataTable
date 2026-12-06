using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class LogicUtils
{
	private static StringBuilder _timeStr = new StringBuilder();

	private static Material grayMat = new Material(WMResources.Load<Shader>("Others/Shaders/DefaultGray.shader"));

	private static StringBuilder _concatStringBuilder = new StringBuilder();

	public static readonly string Non_breaking_space = "\u00a0";

	public static bool isDebug => Startup.buildConfig.buildType == WMBuildType.Debug;

	public static T TryGetValue<T>(Dictionary<string, object> dic, string key, object defaultValue = null)
	{
		object value = null;
		if (dic == null)
		{
			value = defaultValue;
		}
		else if (!dic.TryGetValue(key, out value))
		{
			value = defaultValue;
		}
		if (typeof(T) == typeof(int))
		{
			if (value == null)
			{
				value = 0;
			}
			try
			{
				value = int.Parse(value.ToString());
			}
			catch (Exception ex)
			{
				Debug.LogError("类型转换失败，键：" + key + "，值：" + value.ToString() + "，错误堆栈：" + ex.ToString());
				value = 0;
			}
		}
		else if (typeof(T) == typeof(float))
		{
			if (value == null)
			{
				value = 0;
			}
			try
			{
				value = float.Parse(value.ToString());
			}
			catch (Exception ex2)
			{
				Debug.LogError("类型转换失败，键：" + key + "，值：" + value.ToString() + "，错误堆栈：" + ex2.ToString());
				value = 0;
			}
		}
		else if (typeof(T) == typeof(bool))
		{
			if (value == null)
			{
				value = false;
			}
			if (value == null)
			{
				value = 0;
			}
			try
			{
				value = bool.Parse(value.ToString());
			}
			catch (Exception ex3)
			{
				Debug.LogError("类型转换失败，键：" + key + "，值：" + value.ToString() + "，错误堆栈：" + ex3.ToString());
				value = 0;
			}
		}
		else if (typeof(T) == typeof(string))
		{
			if (value == null)
			{
				value = string.Empty;
			}
			value = value.ToString();
		}
		else if (typeof(T) == typeof(Dictionary<string, object>))
		{
			if (value == null)
			{
				value = new Dictionary<string, object>();
			}
			value = value as Dictionary<string, object>;
		}
		else if (typeof(T) == typeof(List<object>))
		{
			if (value == null)
			{
				value = new List<object>();
			}
			value = value as List<object>;
		}
		return (T)value;
	}

	public static string TryGetValue(IReadOnlyDictionary<string, string> dic, string key, string defaultValue = "")
	{
		string value = null;
		if (dic == null)
		{
			value = defaultValue;
		}
		else if (!dic.TryGetValue(key, out value))
		{
			value = defaultValue;
		}
		return value;
	}

	public static T AddChild<T>(Transform parent, string path, int siblingIndex = -1, string goName = "", bool isSetSizeZero = true) where T : HotBehaviour
	{
		GameObject go = AddGameObjectChild(parent, path, siblingIndex, goName, isSetSizeZero);
		return go.RequireHotComponent<T>();
	}

	public static GameObject AddGameObjectChild(Transform parent, string path, int siblingIndex = -1, string goName = "", bool isSetSizeZero = false)
	{
		if (!path.EndsWith(".prefab"))
		{
			path += ".prefab";
		}
		GameObject gameObject = WMResources.Load<GameObject>(path);
		if (gameObject == null)
		{
			Debug.LogError("没有找到此预置：" + path);
			return null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
		gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
		if (parent != null)
		{
			gameObject2.transform.SetParent(parent);
		}
		RectTransform component = gameObject2.GetComponent<RectTransform>();
		if (component != null)
		{
			component.localPosition = Vector3.zero;
			if (isSetSizeZero)
			{
				component.sizeDelta = Vector2.zero;
				component.offsetMin = Vector2.zero;
				component.offsetMax = Vector2.zero;
			}
			component.localScale = Vector3.one;
			component.transform.localRotation = Quaternion.Euler(Vector3.zero);
			if (siblingIndex != -1)
			{
				component.SetSiblingIndex(siblingIndex);
			}
		}
		else
		{
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.transform.eulerAngles = Vector3.zero;
		}
		if (!string.IsNullOrEmpty(goName))
		{
			gameObject2.name = goName;
		}
		return gameObject2;
	}

	public static void SetMatColor(GameObject go, Color color)
	{
		MeshRenderer[] componentsInChildren = go.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material.color = color;
		}
	}

	public static void AddDeviceInfosToDic(Dictionary<string, object> dic)
	{
		dic.set_Item("device_model", (object)SystemInfo.deviceModel.ReplaceJsonSpecialChars().Trunc(127));
		dic.set_Item("device_unique_id", (object)WMUtilDeviceId.Get());
		dic.set_Item("device_os", (object)SystemInfo.operatingSystem.ReplaceJsonSpecialChars().Trunc(127));
	}

	public static Vector3 InvalideVector3()
	{
		return new Vector3(2.1474836E+09f, 2.1474836E+09f, 2.1474836E+09f);
	}

	public static bool IsInvalidVector3(Vector3 v3)
	{
		return v3.x == 2.1474836E+09f && v3.y == 2.1474836E+09f && v3.z == 2.1474836E+09f;
	}

	public static Vector2 InvalideVector2()
	{
		return new Vector2(2.1474836E+09f, 2.1474836E+09f);
	}

	public static bool IsInvalidVector2(Vector2 v2)
	{
		return v2.x == 2.1474836E+09f && v2.y == 2.1474836E+09f;
	}

	public static string Vector2ToString(Vector2 v2)
	{
		return Mathf.RoundToInt(v2.x) + ";" + Mathf.RoundToInt(v2.y);
	}

	public static Vector2 StringToVector2(string sVector2, string seperator = ";")
	{
		if (string.IsNullOrEmpty(sVector2))
		{
			return Vector3.zero;
		}
		sVector2 = sVector2.Trim();
		string[] array = sVector2.Split(seperator.ToCharArray()[0]);
		if (array.Length != 2)
		{
			Debug.LogError("ERROR! 坐标错误！需要用英文分号分隔为2个部分，当前坐标:" + sVector2);
			return Vector3.zero;
		}
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		return new Vector2(x, y);
	}

	public static string Vector3ToString(Vector3 v3)
	{
		return Mathf.RoundToInt(v3.x) + ";" + Mathf.RoundToInt(v3.y) + ";" + Mathf.RoundToInt(v3.z);
	}

	public static Vector3 StringToVector3(string sVector3, string seperator = ";")
	{
		if (string.IsNullOrEmpty(sVector3))
		{
			Debug.LogError("err!");
			return Vector3.zero;
		}
		sVector3 = sVector3.Trim();
		string[] array = sVector3.Split(seperator.ToCharArray()[0]);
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

	public static Vector2 TryStringToVector2WithBrackets(string sVector2)
	{
		Vector2 result = Vector2.zero;
		try
		{
			string[] array = sVector2.TrimStart('(').TrimEnd(')').Split(',');
			if (array.Length == 2)
			{
				result = new Vector2(float.Parse(array[0]), float.Parse(array[1]));
			}
			return result;
		}
		catch
		{
			Debug.LogError("Vector2数值处理报错,请检查字符串: " + sVector2);
			return result;
		}
	}

	public static Vector4 TryStringToVector4WithBrackets(string sVector4)
	{
		Vector4 result = Vector4.zero;
		try
		{
			string[] array = sVector4.TrimStart('(').TrimEnd(')').Split(',');
			if (array.Length == 4)
			{
				result = new Vector4(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
			}
			return result;
		}
		catch
		{
			Debug.LogError("Vector4数值处理报错,请检查字符串: " + sVector4);
			return result;
		}
	}

	public static Color StringToColor(string sColor, string seperator = ";")
	{
		if (string.IsNullOrEmpty(sColor))
		{
			Debug.LogError("err!");
			return Color.white;
		}
		sColor = sColor.Trim();
		string[] array = sColor.Split(seperator.ToCharArray()[0]);
		if (array.Length != 4)
		{
			Debug.LogError("ERROR! Color错误！需要用英文分号分隔为4个部分，当前string:" + sColor);
			return Color.white;
		}
		float r = float.Parse(array[0]) / 255f;
		float g = float.Parse(array[1]) / 255f;
		float b = float.Parse(array[2]) / 255f;
		float a = float.Parse(array[3]) / 255f;
		return new Color(r, g, b, a);
	}

	public static string GetTextWithColor(string words, string rgb)
	{
		return "<color=" + rgb + ">" + words + "</color>";
	}

	public static string[] Explode(string path, string seperator)
	{
		return path.Split(seperator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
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

	public static void ChangeLayerTo(Transform trans, string layer)
	{
		if (!(trans == null))
		{
			trans.gameObject.layer = LayerMask.NameToLayer(layer);
			for (int i = 0; i < trans.childCount; i++)
			{
				ChangeLayerTo(trans.GetChild(i), layer);
			}
		}
	}

	public static void DisableAllColliders(GameObject go)
	{
		Collider[] componentsInChildren = go.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
	}

	public static string TimeTo_HHMMSS_Str(int seconds, bool showHours = false)
	{
		_timeStr.Clear();
		TimeSpan timeSpan = new TimeSpan(0, 0, seconds);
		if (timeSpan.Hours > 0 || showHours)
		{
			_timeStr.AppendFormat("{0:D2}", timeSpan.Hours);
			_timeStr.Append(":");
		}
		_timeStr.AppendFormat("{0:D2}", timeSpan.Minutes);
		_timeStr.Append(":");
		_timeStr.AppendFormat("{0:D2}", timeSpan.Seconds);
		return _timeStr.ToString();
	}

	public static GameObject CreatePrefab(Transform tran, string path)
	{
		GameObject gameObject = CreatePrefab(path);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetParent(tran);
		component.sizeDelta = Vector2.zero;
		component.localPosition = Vector3.zero;
		component.localScale = Vector3.one;
		return gameObject;
	}

	public static GameObject CreatePrefab(string path)
	{
		if (!path.EndsWith(".prefab"))
		{
			path += ".prefab";
		}
		GameObject gameObject = WMResources.Load<GameObject>(path);
		if (gameObject == null)
		{
			Debug.LogError("没有找到此预置：" + path);
			return null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
		gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
		RectTransform component = gameObject2.GetComponent<RectTransform>();
		component.sizeDelta = Vector2.zero;
		component.localPosition = Vector3.zero;
		component.localScale = Vector3.one;
		return gameObject2;
	}

	public static void ClearAllOldContents(Transform contentAnchor, bool clearImmedatia = false, params string[] exceptGoNames)
	{
		int childCount = contentAnchor.childCount;
		if (childCount == 0)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = contentAnchor.GetChild(i).gameObject;
			bool flag = true;
			for (int j = 0; j < exceptGoNames.Length; j++)
			{
				if (exceptGoNames[j] == gameObject.name)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(gameObject);
			}
		}
		int count = list.Count;
		for (int k = 0; k < count; k++)
		{
			if (clearImmedatia)
			{
				UnityEngine.Object.DestroyImmediate(list.get_Item(k));
			}
			else
			{
				UnityEngine.Object.Destroy(list.get_Item(k));
			}
		}
		list.Clear();
	}

	public static void SetCustEvent(int custEventNum)
	{
	}

	public static float GetParameterByIndex(string parameter, int index, char splitChar = ',')
	{
		string[] array = parameter.Split(splitChar);
		if (index >= array.Length)
		{
			return 0f;
		}
		return float.Parse(array[index]);
	}

	public static bool IsNull(Component com)
	{
		if (com == null)
		{
			return true;
		}
		if (com.gameObject == null)
		{
			return true;
		}
		return false;
	}

	public static void SetUI2Gray(GameObject go, bool isGray)
	{
		go.GetComponent<Graphic>().material = ((!isGray) ? null : grayMat);
	}

	public static bool CheckConfigStringIsValid(string str)
	{
		return !string.IsNullOrEmpty(str) && str != "0";
	}

	public static T DeepCopy<T>(T obj)
	{
		if (obj is string || obj.GetType().IsValueType)
		{
			return obj;
		}
		object obj2 = Activator.CreateInstance(obj.GetType());
		FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < fields.Length; i++)
		{
			try
			{
				fields[i].SetValue(obj2, DeepCopy(fields[i].GetValue(obj)));
			}
			catch
			{
			}
		}
		return (T)obj2;
	}

	public static string ConvertResNumToString(long num)
	{
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			return FormatCurrency(num);
		}
		if (num < 1000000)
		{
			return num.ToString();
		}
		if (num < 100000000)
		{
			return ((float)(int)((float)num / 1000f) / 10f).ToString("0.0") + WMClientLanguage.GetString("Key164");
		}
		if (num < 1000000000000L)
		{
			return ((float)(int)((float)num / 10000000f) / 10f).ToString("0.0") + WMClientLanguage.GetString("Key165");
		}
		return "1" + WMClientLanguage.GetString("Key166");
	}

	public static string FormatCurrency(long num)
	{
		if (num < 1000)
		{
			return num.ToString("F1");
		}
		if (num >= 1000 && num < 1000000)
		{
			return (num / 1000).ToString("F1") + "K";
		}
		if (num >= 1000000 && num < 1000000000)
		{
			return (num / 1000000).ToString("F1") + "M";
		}
		if (num >= 1000000000 && num < 1000000000000L)
		{
			return (num / 1000000000).ToString("F1") + "B";
		}
		return (num / 1000000000000L).ToString("F1") + "T";
	}

	public static void SetClickTrigger(GameObject go, bool isOverride, CallBackVoid onClick)
	{
		EventTrigger.Entry entry = new EventTrigger.Entry();
		entry.eventID = EventTriggerType.PointerClick;
		entry.callback.AddListener((BaseEventData eventData) =>
		{
			onClick();
		});
		EventTrigger component = go.GetComponent<EventTrigger>();
		List<EventTrigger.Entry> list = null;
		if (component != null)
		{
			list = component.triggers;
		}
		else
		{
			component = go.AddComponent<EventTrigger>();
			list = component.triggers;
		}
		if (isOverride)
		{
			list.Clear();
		}
		list.Add(entry);
	}

	public static string ConcatString(List<string> lst, char joint)
	{
		if (lst.Count == 0)
		{
			return string.Empty;
		}
		_concatStringBuilder.Clear();
		_concatStringBuilder.Append(lst.get_Item(0));
		for (int i = 1; i < lst.Count; i++)
		{
			_concatStringBuilder.Append(joint);
			_concatStringBuilder.Append(lst.get_Item(i));
		}
		return _concatStringBuilder.ToString();
	}

	public static string ConcatString(string[] lst, char joint)
	{
		if (lst.Length == 0)
		{
			return string.Empty;
		}
		_concatStringBuilder.Clear();
		_concatStringBuilder.Append(lst[0]);
		for (int i = 1; i < lst.Length; i++)
		{
			_concatStringBuilder.Append(joint);
			_concatStringBuilder.Append(lst[i]);
		}
		return _concatStringBuilder.ToString();
	}

	public static string ListJoin(List<string> lst, char joint)
	{
		string text = string.Empty;
		for (int i = 0; i < lst.Count; i++)
		{
			text = text + lst.get_Item(i) + joint;
		}
		return text;
	}

	public static string ListJoinForInt(List<int> lst, char joint)
	{
		string text = string.Empty;
		for (int i = 0; i < lst.Count; i++)
		{
			text += lst.get_Item(i) + joint;
		}
		return text;
	}

	public static List<string> ListSplit(string str, char joint, bool removeLast = true)
	{
		List<string> list = new List<string>();
		if (str == string.Empty)
		{
			return list;
		}
		string[] array = str.Split(joint);
		for (int i = 0; i < array.Length && (!removeLast || i != array.Length - 1); i++)
		{
			list.Add(array[i]);
		}
		return list;
	}

	public static List<int> ListSplitForInt(string str, char joint, bool removeLast = true)
	{
		List<int> list = new List<int>();
		if (str == string.Empty)
		{
			return list;
		}
		string[] array = str.Split(joint);
		for (int i = 0; i < array.Length && (!removeLast || i != array.Length - 1); i++)
		{
			list.Add(int.Parse(array[i]));
		}
		return list;
	}

	public static string JoinString(string a, string b, string para = "_")
	{
		return a + para + b;
	}

	public static void LoadTextureToRawImageSync(RawImage rawImage, string path)
	{
		if (!rawImage)
		{
			Debug.LogError("null RawImage");
			return;
		}
		rawImage.texture = WMResources.Load<Texture>(path);
		rawImage.gameObject.SetActive(value: true);
	}

	public static bool CheckIsTriggerByProbability(int percent)
	{
		return UnityEngine.Random.Range(1, 101) <= percent;
	}

	public static void GetRandomTargets(List<BaseUnitCtrl> baseTargets, List<BaseUnitCtrl> randomRst, int count)
	{
		if (baseTargets.Count <= count)
		{
			randomRst.AddRange(baseTargets);
			return;
		}
		for (int i = 0; i < count; i++)
		{
			int index = UnityEngine.Random.Range(0, baseTargets.Count);
			randomRst.Add(baseTargets.get_Item(index));
			baseTargets.RemoveAt(index);
		}
	}

	public static string SexSelect(string cardId, string SkinId = null)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardCommanderConfig = LogicCache.DicCardCommanderConfig;
		if (SkinId == null)
		{
			if (dicCardCommanderConfig.ContainsKey(int.Parse(cardId.Substring(0, 4))))
			{
				PlayerModel model = LocalPlayer.inst.model;
				if (model.sex == 1)
				{
					return cardId + "_f.png";
				}
				return cardId + ".png";
			}
			return cardId + ".png";
		}
		if (dicCardCommanderConfig.ContainsKey(int.Parse(cardId)))
		{
			PlayerModel model2 = LocalPlayer.inst.model;
			if (model2.sex == 1)
			{
				return cardId + "_" + SkinId + "_f.png";
			}
			return cardId + "_" + SkinId + ".png";
		}
		return cardId + "_" + SkinId + ".png";
	}

	public static string BattleModleSex(string cardId, string battleModle)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicCardCommanderConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			list.Add(value.get_Item("id"));
		}
		if (list.Contains(cardId))
		{
			PlayerModel model = LocalPlayer.inst.model;
			if (model.sex == 1)
			{
				return battleModle + "A";
			}
			return battleModle;
		}
		return battleModle;
	}

	public static void RefreshRarityLineColor(Image rarityLine, string rarity)
	{
		Color color = default;
		string colorStrByRarity = GetColorStrByRarity(rarity);
		ColorUtility.TryParseHtmlString(colorStrByRarity, out color);
		rarityLine.color = color;
	}

	public static string GetColorStrByRarity(string rarity)
	{
		return rarity switch
		{
			"1" => "#ea6d08", 
			"2" => "#7421dc", 
			"3" => "#59a4cb", 
			"4" => "#a8ba5f", 
			_ => "#888581", 
		};
	}

	public static void RefreshCardRarityLineColor(Image rarityLine, int star)
	{
		Color color = default;
		string cardColorStrByStar = GetCardColorStrByStar(star);
		ColorUtility.TryParseHtmlString(cardColorStrByStar, out color);
		rarityLine.color = color;
	}

	public static string GetCardColorStrByStar(int star)
	{
		return star switch
		{
			5 => "#ea6d08", 
			4 => "#7421dc", 
			3 => "#59a4cb", 
			2 => "#a8ba5f", 
			1 => "#888581", 
			_ => "#888581", 
		};
	}

	public static void RefreshCardImageLineColor(Image rarityLine, int star)
	{
		string cardImageStrByStar = GetCardImageStrByStar(star);
		WMResourcesHelper.LoadSpriteToImage(rarityLine, "SoldierType", cardImageStrByStar);
	}

	public static string GetCardImageStrByStar(int star)
	{
		return star switch
		{
			5 => "ui-pzx-c", 
			4 => "ui-pzx-z", 
			3 => "ui-pzx-l", 
			2 => "ui-pzx-lv", 
			1 => "ui-pzx-h", 
			_ => "ui-pzx-c", 
		};
	}

	public static string RepalceBreakingSpace(string str)
	{
		if (WMClientLanguage.CurrentLanguage != Language.en)
		{
			str = str.Replace(" ", Non_breaking_space);
		}
		return str;
	}

	public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(unixTimeStamp + (double)LocalPlayer.inst.model.serverTimeZoneOffset);
	}

	public static long DateTimeToUnixTimeStamp(string dateStr)
	{
		int serverTimeZoneOffset = LocalPlayer.inst.model.serverTimeZoneOffset;
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		string[] array = dateStr.Split('-', ' ', ':');
		int[] array2 = Array.ConvertAll(array, int.Parse);
		DateTime dateTime2 = default;
		if (array2.Length == 3)
		{
			dateTime2 = new DateTime(array2[0], array2[1], array2[2], 0, 0, 0, DateTimeKind.Utc).AddSeconds(-serverTimeZoneOffset);
		}
		else
		{
			if (array2.Length != 6)
			{
				Debug.LogError("检查传入日期格式有误：" + dateStr);
				return 0L;
			}
			dateTime2 = new DateTime(array2[0], array2[1], array2[2], array2[3], array2[4], array2[5], DateTimeKind.Utc).AddSeconds(-serverTimeZoneOffset);
		}
		return (long)(dateTime2 - dateTime).TotalSeconds;
	}

	public static long GetNextDayTime(int hour)
	{
		int serverTimeZoneOffset = LocalPlayer.inst.model.serverTimeZoneOffset;
		DateTime dateTime = UnixTimeStampToDateTime(RpcClient.inst.ServerTime);
		DateTime dateTime2 = dateTime.Date.AddHours(hour);
		if (dateTime > dateTime2)
		{
			dateTime2 = dateTime2.AddDays(1.0);
		}
		DateTime dateTime3 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return (long)(dateTime2.AddSeconds(-serverTimeZoneOffset) - dateTime3).TotalSeconds;
	}

	public static long GetNextMondayTime(int hour)
	{
		int serverTimeZoneOffset = LocalPlayer.inst.model.serverTimeZoneOffset;
		DateTime dateTime = UnixTimeStampToDateTime(RpcClient.inst.ServerTime);
		int num = (int)(1 - dateTime.DayOfWeek + 7) % 7;
		DateTime dateTime2 = dateTime.Date.AddDays(num).AddHours(hour);
		if (dateTime.DayOfWeek == DayOfWeek.Monday && dateTime.Hour >= hour)
		{
			dateTime2 = dateTime2.AddDays(7.0);
		}
		DateTime dateTime3 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return (long)(dateTime2.AddSeconds(-serverTimeZoneOffset) - dateTime3).TotalSeconds;
	}

	public static long GetNextMonthFirstDayTime(int hour)
	{
		int serverTimeZoneOffset = LocalPlayer.inst.model.serverTimeZoneOffset;
		DateTime dateTime = UnixTimeStampToDateTime(RpcClient.inst.ServerTime);
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, 1).AddMonths(1).AddHours(hour);
		if (dateTime.Day == 1 && dateTime.Hour < hour)
		{
			dateTime2 = dateTime2.AddMonths(-1);
		}
		DateTime dateTime3 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return (long)(dateTime2.AddSeconds(-serverTimeZoneOffset) - dateTime3).TotalSeconds;
	}

	public static void ShowGoodsPrice(ProductDetails productDetails)
	{
		if (LoginHelper.IsGoogle())
		{
			string formattedPrice = productDetails.formattedPrice;
			int num = FindFirstDigit(formattedPrice);
			if (num == -1)
			{
				Debug.LogError("找不到价格里的数字");
				return;
			}
			productDetails.realMoneySymbol = formattedPrice.Substring(0, num);
			productDetails.realMoneyPrice = formattedPrice.Substring(num);
		}
	}

	public static void ShowTempPrice()
	{
		string text = "HK$100";
		int num = FindFirstDigit(text);
		if (num == -1)
		{
			Debug.LogError("找不到价格里的数字");
			return;
		}
		Debug.LogError("index:" + num);
		Debug.LogError(text.Substring(0, num));
		Debug.LogError(text.Substring(num));
	}

	private static int FindFirstDigit(string input)
	{
		for (int i = 0; i < input.Length; i++)
		{
			if (char.IsDigit(input.get_Chars(i)))
			{
				return i;
			}
		}
		return -1;
	}

	public static void GetPurchaseToken()
	{
		string text = PlayerPrefs.GetString("purchaseToken", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			Debug.LogError("需要补单");
			Debug.LogError("purchaseToken:" + text);
			Dictionary<string, object> dictionary = WMJson.Deserialize(text) as Dictionary<string, object>;
			Debug.LogError("purchaseTokenList.count:" + dictionary.Count);
			PlayerPrefs.SetString("purchaseToken", string.Empty);
			{
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					Dictionary<string, object> dicReq = item.Value as Dictionary<string, object>;
					WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_google_play.notifyByClient", dicReq, (string err, object objRst) =>
					{
						if (LoginHelper.IsAppsFlyer())
						{
							AppsFlyerManager.Instance.SendPurchaseEvent(dicReq.get_Item("price").ToString());
						}
						Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
						string text2 = dictionary2.get_Item("code").ToString();
						if (text2 != "1")
						{
							Debug.LogError("notifyByClient.err:" + text2);
							AlertManager.ShowMini(err);
							IAPHelper.Instance.SavePurchaseToken(dicReq);
						}
					});
				}
				return;
			}
		}
		Debug.LogError("不需要补单");
	}

	public static void OnPurchasesRecordGet(string json)
	{
		Debug.LogError("OnPurchasesRecordGet:" + json);
		Debug.LogError(WMJson.Deserialize(json).ToString());
		if (WMJson.Deserialize(json) is List<object> { Count: not 0 } list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary = list.get_Item(i) as Dictionary<string, object>;
				string value = dictionary.get_Item("zzb").ToString();
				Dictionary<string, object> dictionary2 = dictionary.get_Item("zzc") as Dictionary<string, object>;
				Dictionary<string, object> dictionary3 = dictionary2.get_Item("nameValuePairs") as Dictionary<string, object>;
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
				Dictionary<string, object> dictionary6 = new Dictionary<string, object>();
				dictionary6.set_Item("orderId", (object)dictionary3.get_Item("orderId").ToString());
				dictionary6.set_Item("packageName", (object)dictionary3.get_Item("packageName").ToString());
				dictionary6.set_Item("productId", (object)dictionary3.get_Item("productId").ToString());
				dictionary6.set_Item("purchaseTime", (object)long.Parse(dictionary3.get_Item("purchaseTime").ToString()));
				dictionary6.set_Item("purchaseState", (object)int.Parse(dictionary3.get_Item("purchaseState").ToString()));
				dictionary6.set_Item("purchaseToken", (object)dictionary3.get_Item("purchaseToken").ToString());
				dictionary6.set_Item("acknowledged", (object)bool.Parse(dictionary3.get_Item("acknowledged").ToString()));
				dictionary5.set_Item("json", WMJson.Serialize(dictionary6));
				dictionary5.set_Item("signature", value);
				dictionary4.set_Item("Store", "GooglePlay");
				dictionary4.set_Item("TransactionID", dictionary3.get_Item("orderId").ToString());
				dictionary4.set_Item("Payload", WMJson.Serialize(dictionary5));
				string value2 = WMJson.Serialize(dictionary4);
				Purchase purchase = new Purchase(dictionary3.get_Item("orderId").ToString(), dictionary3.get_Item("packageName").ToString(), dictionary3.get_Item("productId").ToString(), dictionary3.get_Item("purchaseTime").ToString(), dictionary3.get_Item("purchaseState").ToString(), dictionary3.get_Item("purchaseToken").ToString(), dictionary3.get_Item("quantity").ToString(), dictionary3.get_Item("acknowledged").ToString());
				Dictionary<string, object> dictionary7 = new Dictionary<string, object>();
				string text = dictionary3.get_Item("orderId").ToString();
				string text2 = dictionary3.get_Item("productId").ToString();
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(text2);
				string text3 = readOnlyDictionary.get_Item("real_money_discount_price");
				dictionary7.set_Item("appId", (object)WMSDK.appId);
				string text4 = text + ";" + LoginBase.inst.lastLoginRst.areaId + ";" + LoginBase.inst.lastLoginRst.uid + ";" + LocalPlayer.inst.model.playerID + ";" + Startup.buildConfig.productId + ";" + text2;
				dictionary7.set_Item("customInfo", (object)(text2 + "`" + readOnlyDictionary.get_Item("name") + "`" + text3 + "``" + text4));
				dictionary7.set_Item("transactionID", (object)purchase.orderId);
				dictionary7.set_Item("receipt", (object)value2);
				dictionary7.set_Item("gameOrderId", (object)text);
				dictionary7.set_Item("purchaseToken", (object)purchase.purchaseToken);
				dictionary7.set_Item("price", (object)text3);
				IAPHelper.Instance.HandlePurchase(purchase.purchaseToken);
				IAPHelper.Instance.SavePurchaseToken(dictionary7);
				GetPurchaseToken();
			}
		}
	}

	public static void InitShowProduct()
	{
		List<string> list = new List<string>();
		List<Dictionary<string, string>> tableData = StaticJsonManager.GetTableData("t_goods");
		for (int i = 0; i < tableData.Count; i++)
		{
			if (!string.IsNullOrEmpty(tableData.get_Item(i).get_Item("real_money_discount_price")))
			{
				list.Add(tableData.get_Item(i).get_Item("goods_id"));
			}
		}
		IAPHelper.Instance.ShowProduct(list);
	}

	public static void AnalyseGoogleCb(string json)
	{
		List<object> list = WMJson.Deserialize(json) as List<object>;
		for (int i = 0; i < list.Count; i++)
		{
			Dictionary<string, object> dictionary = list.get_Item(i) as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = WMJson.Deserialize(dictionary.get_Item("zza").ToString()) as Dictionary<string, object>;
			ProductDetails productDetails = new ProductDetails();
			string key = dictionary2.get_Item("productId").ToString();
			List<object> list2 = dictionary2.get_Item("localizedIn") as List<object>;
			productDetails.countryCode = list2.get_Item(0).ToString();
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("oneTimePurchaseOfferDetails") as Dictionary<string, object>;
			productDetails.formattedPrice = dictionary3.get_Item("formattedPrice").ToString();
			IAPHelper.ProductDetailsDic.Add(key, productDetails);
		}
	}

	public static void AnalyseAppleCb(string json)
	{
		Dictionary<string, object> dictionary = WMJson.Deserialize(json) as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			string key = item.Key;
			string text = item.Value.ToString();
			string[] array = text.Split(';');
			ProductDetails productDetails = new ProductDetails();
			productDetails.realMoneySymbol = array[0];
			productDetails.realMoneyPrice = array[1];
			productDetails.countryCode = array[2];
			IAPHelper.ProductDetailsDic.Add(key, productDetails);
		}
	}

	public static void SavePurchaseToken(Dictionary<string, object> dicReq)
	{
		string text = dicReq.get_Item("purchaseToken").ToString();
		string text2 = PlayerPrefs.GetString("purchaseToken", string.Empty);
		Dictionary<string, Dictionary<string, object>> dictionary = new Dictionary<string, Dictionary<string, object>>();
		if (!string.IsNullOrEmpty(text2))
		{
			Dictionary<string, object> dictionary2 = WMJson.Deserialize(text2) as Dictionary<string, object>;
			if (dictionary2.ContainsKey(text))
			{
				Debug.LogError("存在重复token:" + text);
				return;
			}
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				Dictionary<string, object> value = item.Value as Dictionary<string, object>;
				dictionary.Add(item.Key, value);
			}
		}
		dictionary.Add(text, dicReq);
		PlayerPrefs.SetString("purchaseToken", WMJson.Serialize(dictionary));
	}

	public static void PurchaseCallBack(string resultJson, Purchase purchase, string purchaseCustomInfo)
	{
		string empty = string.Empty;
		Order order = IAPHelper.Instance.order;
		string value = order.purchaseId + "`" + order.title + "`" + order.price + "`" + empty + "`" + purchaseCustomInfo;
		Dictionary<string, object> dicReq = new Dictionary<string, object>();
		dicReq.set_Item("appId", (object)WMSDK.appId);
		dicReq.set_Item("customInfo", (object)value);
		dicReq.set_Item("transactionID", (object)purchase.orderId);
		dicReq.set_Item("receipt", (object)resultJson);
		dicReq.set_Item("gameOrderId", (object)order.gameOrderId);
		dicReq.set_Item("purchaseToken", (object)purchase.purchaseToken);
		dicReq.set_Item("price", (object)order.price);
		SavePurchaseToken(dicReq);
		IAPHelper.Instance.HandlePurchase(purchase.purchaseToken);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_google_play.notifyByClient", dicReq, (string err, object objRst) =>
		{
			if (LoginHelper.IsAppsFlyer())
			{
				AppsFlyerManager.Instance.SendPurchaseEvent(order.price);
			}
			Dictionary<string, object> dictionary = objRst as Dictionary<string, object>;
			string text = dictionary.get_Item("code").ToString();
			if (text != "1")
			{
				Debug.LogError("notifyByClient.err:" + text);
				AlertManager.ShowMini(err);
				IAPHelper.Instance.SavePurchaseToken(dicReq);
			}
			else
			{
				order = null;
			}
		});
	}

	public static void ProcessPurchase(string result)
	{
		if (LoginHelper.IsGoogle())
		{
			List<object> list = WMJson.Deserialize(result) as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary = list.get_Item(i) as Dictionary<string, object>;
				string text = dictionary.get_Item("zza") as string;
				string value = dictionary.get_Item("zzb").ToString();
				Dictionary<string, object> dictionary2 = dictionary.get_Item("zzc") as Dictionary<string, object>;
				Dictionary<string, object> dictionary3 = dictionary2.get_Item("nameValuePairs") as Dictionary<string, object>;
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
				Dictionary<string, object> dictionary6 = new Dictionary<string, object>();
				dictionary6.set_Item("orderId", (object)dictionary3.get_Item("orderId").ToString());
				dictionary6.set_Item("packageName", (object)dictionary3.get_Item("packageName").ToString());
				dictionary6.set_Item("productId", (object)dictionary3.get_Item("productId").ToString());
				dictionary6.set_Item("purchaseTime", (object)long.Parse(dictionary3.get_Item("purchaseTime").ToString()));
				dictionary6.set_Item("purchaseState", (object)int.Parse(dictionary3.get_Item("purchaseState").ToString()));
				dictionary6.set_Item("purchaseToken", (object)dictionary3.get_Item("purchaseToken").ToString());
				dictionary6.set_Item("acknowledged", (object)bool.Parse(dictionary3.get_Item("acknowledged").ToString()));
				dictionary5.set_Item("json", WMJson.Serialize(dictionary6));
				dictionary5.set_Item("signature", value);
				dictionary4.set_Item("Store", "GooglePlay");
				dictionary4.set_Item("TransactionID", dictionary3.get_Item("orderId").ToString());
				dictionary4.set_Item("Payload", WMJson.Serialize(dictionary5));
				string resultJson = WMJson.Serialize(dictionary4);
				Purchase purchase = new Purchase(dictionary3.get_Item("orderId").ToString(), dictionary3.get_Item("packageName").ToString(), dictionary3.get_Item("productId").ToString(), dictionary3.get_Item("purchaseTime").ToString(), dictionary3.get_Item("purchaseState").ToString(), dictionary3.get_Item("purchaseToken").ToString(), dictionary3.get_Item("quantity").ToString(), dictionary3.get_Item("acknowledged").ToString());
				PurchaseCallBack(resultJson, purchase, IAPHelper.Instance.customInfo);
			}
		}
	}

	public static int CalculateAge(DateTime birthDate)
	{
		DateTime today = DateTime.Today;
		int num = today.Year - birthDate.Year;
		if (today < birthDate.AddYears(num))
		{
			num--;
		}
		return num;
	}

	public static DateTime CalculateBirthdayFromAge(int age)
	{
		return DateTime.Today.AddYears(-age);
	}
}
