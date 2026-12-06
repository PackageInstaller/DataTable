using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Framework.Resource;
using GameLogic;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace Framework.Helper;

public static class Misc
{
	public class LogText
	{
		private StringBuilder _logText;

		public void Init()
		{
			_logText = new StringBuilder();
		}

		public StringBuilder Read()
		{
			return _logText;
		}
	}

	public static long Clamp(long value, long min, long max)
	{
		if (value < min)
		{
			value = min;
		}
		if (value > max)
		{
			value = max;
		}
		return value;
	}

	public static T[] Shuffle<T>(T[] array)
	{
		T[] array2 = new T[array.Length];
		System.Random random = new System.Random();
		int num = array.Length;
		int num2 = 0;
		while (num > 0)
		{
			int num3 = random.Next(num);
			array2[num2++] = array[num3];
			array[num3] = array[num-- - 1];
		}
		return array2;
	}

	public static void Swap<T>(ref T a, ref T b) where T : class
	{
		T val = a;
		a = b;
		b = val;
	}

	public static void ArrayInit<T>(ref T[] src, int count)
	{
		T[] array = new T[count];
		if (src != null)
		{
			int num = ((src.Length < count) ? src.Length : count);
			if (num != 0)
			{
				Array.Copy(src, array, num);
			}
		}
		src = array;
	}

	public static void ArrayAdd<T>(ref T[] src, T elem)
	{
		int num = src?.Length ?? 0;
		ArrayInit(ref src, num + 1);
		src[num] = elem;
	}

	public static bool ArrayContains<T>(this T[] src, T elem)
	{
		return Array.IndexOf(src, elem) != -1;
	}

	public static bool ContainsList<T>(this List<T> list1, List<T> list2, int count = 0)
	{
		if (list1 == null || list2 == null || list1.Count == 0 || list2.Count == 0)
		{
			return false;
		}
		if (count == 0)
		{
			count = list2.Count;
		}
		foreach (T item in list2)
		{
			if (list1.Contains(item))
			{
				count--;
			}
			if (count == 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool EndWith(this string in_strMe, string in_str)
	{
		if (in_strMe != null && in_str != null && in_str.Length <= in_strMe.Length)
		{
			for (int num = in_str.Length - 1; num >= 0; num--)
			{
				if (in_str.get_Chars(num) != in_strMe.get_Chars(num))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static TAttrib GetAttributeRefl<T, TAttrib>(string fieldName) where TAttrib : Attribute
	{
		return typeof(T).GetField(fieldName).GetCustomAttributes<TAttrib>().FirstOrDefault();
	}

	public static T GetFieldRefl<T>(string field, object instance)
	{
		return (T)instance.GetType().GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(instance);
	}

	public static void SetFieldRefl(string field, object instance, object value)
	{
		instance.GetType().GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).SetValue(instance, value);
	}

	public static void InvokeMemberRefl(string funcName, object instance, object[] args)
	{
		instance.GetType().InvokeMember(funcName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, instance, args);
	}

	public static Color StringToColor(string color)
	{
		Color result = default;
		List<string> list = color.ParseCommonStrFromStr_noCache('#');
		if (list.Count == 4)
		{
			if (int.TryParse(list.get_Item(0), out var result2))
			{
				result.r = (float)result2 / 255f;
			}
			if (int.TryParse(list.get_Item(1), out result2))
			{
				result.g = (float)result2 / 255f;
			}
			if (int.TryParse(list.get_Item(2), out result2))
			{
				result.b = (float)result2 / 255f;
			}
			if (int.TryParse(list.get_Item(3), out result2))
			{
				result.a = (float)result2 / 255f;
			}
		}
		return result;
	}

	public static float UintToFloat(uint data)
	{
		return BitConverter.ToSingle(BitConverter.GetBytes(data), 0);
	}

	public static uint FloatToUint(float data)
	{
		return BitConverter.ToUInt32(BitConverter.GetBytes(data), 0);
	}

	public static string BytesToString(byte[] bytes)
	{
		string result = null;
		if (bytes != null)
		{
			result = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
		}
		return result;
	}

	public static byte[] StringToBytes(string str)
	{
		byte[] result = null;
		if (!string.IsNullOrEmpty(str))
		{
			result = Encoding.UTF8.GetBytes(str);
		}
		return result;
	}

	public static DateTime LocalDateTime()
	{
		return DateTime.Now;
	}

	public static DateTime LocalDateTime197011()
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).ToLocalTime();
	}

	public static DateTime Timestamp2DateTime(long timestamp)
	{
		TimeSpan value = new TimeSpan(timestamp * 10000000);
		return LocalDateTime197011().Add(value);
	}

	public static DateTime TimeStringDataTime(string time)
	{
		if (!DateTime.TryParseExact(time, "yyyy-M-d-H:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return default;
		}
		int timezone = MonoSingleton<VGMain>.Get().Timezone;
		DateTime dateTime = result.AddMinutes(timezone);
		return Timestamp2DateTime(GetTimestamp(GetTimeOffset(new DateTimeOffset(dateTime, TimeSpan.Zero).ToUnixTimeMilliseconds())));
	}

	public static DateTime TimeString2DataTime(string time)
	{
		DateTime.TryParse(LocalDateTime().Date.ToString("yyyy/MM/dd ") + time, out var result);
		return DateTime.SpecifyKind(result, DateTimeKind.Local);
	}

	public static string Timestamp2FormattedString(long timestamp, string format = "yyyy/MM/dd")
	{
		return Timestamp2DateTime(timestamp).ToString(format);
	}

	public static string TimeString2FormartedString(string time, string format = "yyyy/MM/dd")
	{
		return TimeString2DataTime(time).ToString(format);
	}

	public static string SecondsFormattedHourString(long seconds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = (int)(seconds / 3600);
		int num2 = (int)((seconds - num * 3600) / 60);
		int num3 = (int)(seconds % 60);
		stringBuilder.Append(num.ToString("00"));
		stringBuilder.Append(":");
		stringBuilder.Append(num2.ToString("00"));
		stringBuilder.Append(":");
		stringBuilder.Append(num3.ToString("00"));
		return stringBuilder.ToString();
	}

	public static string HoursFormattedHourString(int hours)
	{
		return hours.ToString("00") + ":00";
	}

	public static string SecondsFormattedString(long seconds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = (int)(seconds / 3600);
		int num2 = (int)((seconds - num * 3600) / 60);
		int num3 = (int)(seconds % 60);
		stringBuilder.Append(num2.ToString("00"));
		stringBuilder.Append(":");
		stringBuilder.Append(num3.ToString("00"));
		return stringBuilder.ToString();
	}

	public static string TickFormattedString(long seconds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (seconds > 6000)
		{
			stringBuilder.Append("99'60''");
		}
		else
		{
			int num = (int)(seconds / 60);
			int num2 = (int)(seconds % 60);
			stringBuilder.Append(num.ToString());
			stringBuilder.Append("'");
			stringBuilder.Append(num2.ToString());
			stringBuilder.Append("''");
		}
		return stringBuilder.ToString();
	}

	public static long GetTimestamp()
	{
		return (long)(LocalDateTime() - LocalDateTime197011()).TotalSeconds;
	}

	public static long GetTimestamp_ms()
	{
		return (long)(LocalDateTime() - LocalDateTime197011()).TotalMilliseconds;
	}

	public static long GetTimestamp(long offset)
	{
		DateTime dateTime = LocalDateTime().AddMilliseconds(offset);
		return (long)(dateTime - LocalDateTime197011()).TotalSeconds;
	}

	public static long GetTimestamp(DateTime dateTime)
	{
		return (long)(dateTime - LocalDateTime197011()).TotalSeconds;
	}

	public static DateTime GetRealDayZero(DateTime time)
	{
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		if (time.Hour < num)
		{
			return time.Date.AddHours(num);
		}
		return time.Date.AddDays(0.0).AddHours(num);
	}

	public static DateTime GetNextDayZero()
	{
		DateTime serverTime_dt = GetServerTime_dt();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		if (serverTime_dt.Hour < num)
		{
			return serverTime_dt.Date.AddHours(num);
		}
		return serverTime_dt.Date.AddDays(1.0).AddHours(num);
	}

	public static DateTime GetNextWeekZero()
	{
		DateTime serverTime_dt = GetServerTime_dt();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		int num2 = (int)(1 - serverTime_dt.DayOfWeek + 7) % 7;
		if (num2 == 0)
		{
			num2 = 7;
		}
		return serverTime_dt.AddDays(num2).Date.AddHours(num);
	}

	public static DateTime GetNextMonthZero()
	{
		DateTime serverTime_dt = GetServerTime_dt();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		int year = ((serverTime_dt.Month == 12) ? (serverTime_dt.Year + 1) : serverTime_dt.Year);
		int month = ((serverTime_dt.Month == 12) ? 1 : (serverTime_dt.Month + 1));
		return new DateTime(year, month, 1).AddHours(num);
	}

	public static bool CheckIsNextDay(long time)
	{
		DateTime serverTime_dt = GetServerTime_dt();
		DateTime dateTime = Timestamp2DateTime(time / 1000);
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		if (dateTime.Hour < num)
		{
			dateTime = dateTime.AddHours(-num);
		}
		dateTime = dateTime.Date.AddHours(23.0).AddMinutes(59.0).AddSeconds(59.0)
			.AddHours(num);
		return dateTime < serverTime_dt;
	}

	public static int Mask(params CustomLayer[] in_masks)
	{
		int num = 0;
		if (in_masks != null)
		{
			for (int i = 0; i < in_masks.Length; i++)
			{
				num |= 1 << (int)in_masks[i];
			}
		}
		return num;
	}

	public static int Mask(params int[] in_masks)
	{
		int num = 0;
		if (in_masks != null)
		{
			for (int i = 0; i < in_masks.Length; i++)
			{
				num |= 1 << in_masks[i];
			}
		}
		return num;
	}

	public static bool CheckTimeBetween(DateTime dt, DateTime time0, DateTime time1)
	{
		if (DateTime.Compare(dt, time0) >= 0)
		{
			return DateTime.Compare(time1, dt) >= 0;
		}
		return false;
	}

	public static bool CheckTimeSpanBetween(TimeSpan ts, TimeSpan time0, TimeSpan time1)
	{
		if (TimeSpan.Compare(ts, time0) >= 0)
		{
			return TimeSpan.Compare(time1, ts) >= 0;
		}
		return false;
	}

	public static bool CheckTimeBetween(DateTime dt, long startTimeStamp, long endTimeStamp)
	{
		return CheckTimeBetween(dt, Timestamp2DateTime(startTimeStamp), Timestamp2DateTime(endTimeStamp));
	}

	public static long GetTimeOffset(long ms)
	{
		return (long)(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(ms) - DateTime.UtcNow).TotalMilliseconds;
	}

	public static int GetStringCharLen(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return 0;
		}
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		int num = 0;
		byte[] bytes = aSCIIEncoding.GetBytes(str);
		for (int i = 0; i < bytes.Length; i++)
		{
			num = ((bytes[i] != 63) ? (num + 1) : (num + 2));
		}
		return num;
	}

	public static string Md5Sum(byte[] bytes)
	{
		byte[] array = new MD5Managed().ComputeHash(bytes);
		string text = "";
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}

	public static string Md5Sum(string strToEncrypt)
	{
		byte[] array = StringToBytes(strToEncrypt);
		if (array != null)
		{
			return Md5Sum(array);
		}
		return string.Empty;
	}

	public static int Md5SumInt(string strToEncrypt)
	{
		byte[] array = StringToBytes(strToEncrypt);
		if (array == null)
		{
			return 0;
		}
		return BitConverter.ToInt32(new MD5Managed().ComputeHash(array), 0);
	}

	public static int GenerateChecksum(string value, string salt)
	{
		if (!value.IsNullOrEmpty() && !salt.IsNullOrEmpty())
		{
			SHA256 sHA = SHA256.Create();
			byte[] bytes = Encoding.UTF8.GetBytes(value + salt);
			return Math.Abs(BitConverter.ToInt32(sHA.ComputeHash(bytes), 0)) % 100000;
		}
		return 0;
	}

	public static byte[] XorBuf(byte[] data, int len, string str)
	{
		int num = 0;
		byte[] array = new byte[len];
		for (int i = 0; i < len; i++)
		{
			if (num >= str.Length)
			{
				num = 0;
			}
			array[i] = (byte)(data[i] ^ (byte)str.get_Chars(num++));
		}
		return array;
	}

	public static bool IsNumber(string str)
	{
		int num = 0;
		if (str.get_Chars(0) == '-' && str.Length > 1)
		{
			num = 1;
		}
		for (int i = num; i < str.Length; i++)
		{
			if (str.get_Chars(i) < '0' || str.get_Chars(i) > '9')
			{
				return false;
			}
		}
		return true;
	}

	public static void SetLayer(GameObject obj, int layer)
	{
		SetLayer(obj, layer, changeChild: true);
	}

	public static void SetLayer(GameObject obj, int layer, bool changeChild)
	{
		if (obj == null)
		{
			Debug.LogError("try set null layer: " + layer);
		}
		else
		{
			if (layer == -1)
			{
				return;
			}
			obj.layer = layer;
			if (!changeChild)
			{
				return;
			}
			Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.gameObject.layer != layer)
				{
					transform.gameObject.layer = layer;
				}
			}
		}
	}

	public static void SetLayer(List<GameObject> listObj, int layer)
	{
		if (listObj == null)
		{
			Debug.LogError("try set null list layer: " + layer);
		}
		else
		{
			if (layer == -1)
			{
				return;
			}
			for (int i = 0; i < listObj.Count; i++)
			{
				if (listObj.get_Item(i) != null && listObj.get_Item(i).layer != layer)
				{
					listObj.get_Item(i).layer = layer;
				}
			}
		}
	}

	public static void SetLayer(Transform[] arrObj, int layer)
	{
		if (arrObj == null || layer == -1)
		{
			return;
		}
		for (int i = 0; i < arrObj.Length; i++)
		{
			if (arrObj[i] != null && arrObj[i].gameObject.layer != layer)
			{
				arrObj[i].gameObject.layer = layer;
			}
		}
	}

	public static void SetParent(Transform self, Transform parent, bool keepLayer = false, bool resetScale = true, bool resetLocalRotation = true)
	{
		if (parent != null && !keepLayer)
		{
			SetLayer(self.gameObject, parent.gameObject.layer);
		}
		self.parent = parent;
		self.localPosition = Vector3.zero;
		if (resetLocalRotation)
		{
			self.localRotation = Quaternion.identity;
		}
		if (resetScale)
		{
			self.localScale = Vector3.one;
		}
	}

	public static string FindTransformPath(Transform ancestor, Transform descendant)
	{
		if (ancestor == descendant)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(descendant.name);
		Transform parent = descendant.parent;
		while (true)
		{
			if (parent == ancestor)
			{
				return stringBuilder.ToString();
			}
			if (parent == null)
			{
				break;
			}
			stringBuilder.Insert(0, '/');
			stringBuilder.Insert(0, parent.name);
			parent = parent.parent;
		}
		return null;
	}

	public static string FindTransformPathFromSceneRoot(Transform thisTrans)
	{
		return thisTrans.gameObject.scene.name + "/" + FindTransformPath(null, thisTrans);
	}

	public static GameObject LoadPrefab(GameObject prefab, Transform parent)
	{
		GameObject gameObject = null;
		if (prefab != null)
		{
			gameObject = UnityEngine.Object.Instantiate(prefab);
			if (gameObject != null)
			{
				SetParent(gameObject.transform, parent);
			}
		}
		return gameObject;
	}

	public static T LoadPrefab<T>(string path, Transform parent) where T : Component
	{
		GameObject gameObject = LoadPrefab(Singleton<AssetsManager>.Get().Load<GameObject>(path), parent);
		if (!(gameObject != null))
		{
			return null;
		}
		return gameObject.GetComponent<T>();
	}

	public static T LoadPrefab<T>(GameObject prefab, Transform parent) where T : Component
	{
		GameObject gameObject = LoadPrefab(prefab, parent);
		if (!(gameObject != null))
		{
			return null;
		}
		return gameObject.GetComponent<T>();
	}

	public static void ClearAllChildren(Transform root, bool immediate = false)
	{
		List<Transform> list = new List<Transform>();
		foreach (Transform item in root)
		{
			list.Add(item);
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (immediate)
			{
				UnityEngine.Object.DestroyImmediate(list.get_Item(num).gameObject);
			}
			else
			{
				list.get_Item(num).parent = null;
				UnityEngine.Object.Destroy(list.get_Item(num).gameObject);
			}
		}
	}

	public static Transform GetChildRecursively(Transform root, string name)
	{
		Transform transform = null;
		if (root.gameObject.name == name)
		{
			transform = root;
		}
		else
		{
			foreach (Transform item in root)
			{
				transform = GetChildRecursively(item, name);
				if (transform != null)
				{
					break;
				}
			}
		}
		return transform;
	}

	public static Color ChangeAlpha(Color in_color, float in_alpha)
	{
		return new Color(in_color.r, in_color.g, in_color.b, Mathf.Clamp01(in_alpha));
	}

	public static bool IsAncestorOf(Transform ancestor, Transform trans)
	{
		if (trans == null || ancestor == null)
		{
			return false;
		}
		while (trans != null && trans != ancestor)
		{
			trans = trans.parent;
		}
		return trans == ancestor;
	}

	public static long GetServerTime_tsSec()
	{
		return Singleton<GameOnlineManager>.Get().ApiServerTimeSec;
	}

	public static long GetServerTime_tsMs()
	{
		return Singleton<GameOnlineManager>.Get().ApiServerTimeMs;
	}

	public static DateTime GetServerTime_dt()
	{
		return Timestamp2DateTime(Singleton<GameOnlineManager>.Get().ApiServerTimeSec);
	}

	public static LogText CreateLogText()
	{
		LogText logText = new LogText();
		logText.Init();
		return logText;
	}

	public static void Record(LogText logText, string format, params object[] text)
	{
		logText.Read().AppendFormat(format, text);
	}

	public static void Record(LogText logText, string text)
	{
		logText.Read().AppendFormat(text);
	}

	public static void Print(LogText logText, string name, string path = null)
	{
		if (logText != null)
		{
			if (path == null)
			{
				path = Application.dataPath;
			}
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			FileInfo fileInfo = new FileInfo(path + "/" + name);
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
			FileStream fileStream = fileInfo.Open(FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			fileStream.Write(uTF8Encoding.GetBytes(logText.Read().ToString()), 0, uTF8Encoding.GetByteCount(logText.Read().ToString()));
			fileStream.Flush();
			fileStream.Close();
		}
	}

	public static string GetNowShortTime()
	{
		return DateTime.Now.ToShortTimeString();
	}

	public static int GetNowMonth()
	{
		return DateTime.Now.Month;
	}

	public static DayOfWeek GetNowWeek()
	{
		return DateTime.Now.DayOfWeek;
	}

	public static int GetNowDay()
	{
		return DateTime.Now.Day;
	}

	public static int GetNowSecond()
	{
		return DateTime.Now.Second;
	}

	public static List<int> GetCountDown(bool isDay)
	{
		List<int> list = new List<int>();
		DateTime dateTime = Timestamp2DateTime(GetServerTime_tsMs() / 1000);
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		int num2 = 0;
		int num3 = 0;
		if (dateTime.Hour == num)
		{
			num2 = 24;
			num3 = -1 * dateTime.Minute;
		}
		else
		{
			num2 = num - dateTime.Hour;
			if (num2 < 0)
			{
				num2 += 24;
			}
			num3 = -1 * dateTime.Minute;
		}
		list.Add(num2);
		list.Add(num3);
		return list;
	}

	public static string GetTimeLine(long time)
	{
		string empty = string.Empty;
		TimeSpan timeSpan = new TimeSpan(time * 10000000);
		if (timeSpan.Days >= 1)
		{
			return GLMisc.StringText("Code_UI_OfflineText2", timeSpan.Days.ToString());
		}
		if (timeSpan.Hours >= 1)
		{
			return GLMisc.StringText("Code_UI_OfflineText", timeSpan.Hours.ToString());
		}
		if (timeSpan.Minutes >= 5)
		{
			return GLMisc.StringText("UI_ChatText13", timeSpan.Minutes.ToString());
		}
		return Localization.Get("UI_JustNow");
	}

	public static bool IntCompare(string op, int in_v1, int in_v2)
	{
		return LongCompare(op, in_v1, in_v2);
	}

	public static bool LongCompare(string op, long in_v1, long in_v2)
	{
		if (!op.IsNullOrEmpty())
		{
			switch (op)
			{
			case ">":
				return in_v1 > in_v2;
			case "<":
				return in_v1 < in_v2;
			case "=":
				return in_v1 == in_v2;
			case "<=":
				return in_v1 <= in_v2;
			case ">=":
				return in_v1 >= in_v2;
			case "!=":
				return in_v1 != in_v2;
			}
		}
		return false;
	}

	public static bool FloatCompare(string op, float in_v1, float in_v2)
	{
		if (!op.IsNullOrEmpty())
		{
			switch (op)
			{
			case ">":
				return in_v1 > in_v2;
			case "<":
				return in_v1 < in_v2;
			case "=":
				return in_v1 == in_v2;
			case "<=":
				return in_v1 <= in_v2;
			case ">=":
				return in_v1 >= in_v2;
			case "!=":
				return in_v1 != in_v2;
			}
		}
		return false;
	}

	public static float FloatCalc(string op, float in_v1, float in_v2)
	{
		if (!op.IsNullOrEmpty())
		{
			switch (op)
			{
			case "+":
				return in_v1 + in_v2;
			case "-":
				return in_v1 - in_v2;
			case "*":
				return in_v1 * in_v2;
			case "/":
				return in_v1 / in_v2;
			case "^":
				return (float)Math.Pow(in_v1, in_v2);
			}
		}
		return 0f;
	}

	public static Color GetHsvColor(int h, int s, int v)
	{
		return Color.HSVToRGB((float)h / 360f, (float)s / 100f, (float)v / 100f);
	}

	public static Transform FindRecursive(Transform trs, string name)
	{
		if (trs.childCount == 0)
		{
			return null;
		}
		Transform transform = null;
		for (int i = 0; i < trs.childCount; i++)
		{
			Transform child = trs.GetChild(i);
			if (child.name == name)
			{
				return child;
			}
			transform = FindRecursive(child, name);
			if (transform != null)
			{
				return transform;
			}
		}
		return transform;
	}

	public static string StripToAssetPath(string in_path)
	{
		if (!string.IsNullOrEmpty(in_path))
		{
			return in_path.Substring(in_path.IndexOf("Assets"));
		}
		return string.Empty;
	}

	public static bool IsNullOrEmpty(this string in_str, bool containUnderLine = false)
	{
		bool flag = string.IsNullOrEmpty(in_str);
		if (!flag & containUnderLine)
		{
			flag = in_str == "_";
		}
		return flag;
	}

	public static void NormalizeEuler(ref Vector3 euler)
	{
		euler.x %= 360f;
		euler.y %= 360f;
		euler.z %= 360f;
		if (euler.x > 180f)
		{
			euler.x -= 360f;
		}
		else if (euler.x < -180f)
		{
			euler.x += 360f;
		}
		if (euler.y > 180f)
		{
			euler.y -= 360f;
		}
		else if (euler.y < -180f)
		{
			euler.y += 360f;
		}
		if (euler.z > 180f)
		{
			euler.z -= 360f;
		}
		else if (euler.z < -180f)
		{
			euler.z += 360f;
		}
	}

	public static T CopyComponentValue<T>(T original, GameObject destination) where T : Component
	{
		Type type = original.GetType();
		T val = destination.GetComponent(type) as T;
		if (!val)
		{
			val = destination.AddComponent(type) as T;
		}
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.IsStatic)
			{
				fieldInfo.SetValue(val, fieldInfo.GetValue(original));
			}
		}
		PropertyInfo[] properties = type.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.CanWrite && propertyInfo.CanWrite && !(propertyInfo.Name == "name"))
			{
				propertyInfo.SetValue(val, propertyInfo.GetValue(original, null), null);
			}
		}
		return val;
	}

	public static int AbsMax(int in_p1, int in_p2)
	{
		if (Mathf.Abs(in_p1) > in_p2)
		{
			return in_p1;
		}
		return in_p2;
	}

	public static int AbsMin(int in_p1, int in_p2)
	{
		if (Mathf.Abs(in_p1) < in_p2)
		{
			return in_p1;
		}
		return in_p2;
	}

	public static float AbsMax(float in_p1, float in_p2)
	{
		if (Mathf.Abs(in_p1) > in_p2)
		{
			return in_p1;
		}
		return in_p2;
	}

	public static float AbsMin(float in_p1, float in_p2)
	{
		if (Mathf.Abs(in_p1) < in_p2)
		{
			return in_p1;
		}
		return in_p2;
	}

	public static Vector3 InverseTransformPoint(Vector3 transformPosition, Quaternion transformRotation, Vector3 transformScale, Vector3 pos)
	{
		return Matrix4x4.TRS(transformPosition, transformRotation, transformScale).inverse.MultiplyPoint3x4(pos);
	}

	public unsafe static Texture2D RawData2Texture2D(byte[] buffer, bool linear)
	{
		Texture2D texture2D = null;
		if (buffer.Length > 12)
		{
			TextureFormat textureFormat = (TextureFormat)GetValue(buffer, 0);
			int width = GetValue(buffer, 4);
			int height = GetValue(buffer, 8);
			texture2D = new Texture2D(width, height, textureFormat, mipChain: false, linear);
			try
			{
				fixed (byte* ptr = &buffer[12])
				{
					texture2D.LoadRawTextureData((IntPtr)ptr, buffer.Length - 12);
				}
				texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			}
			catch
			{
				UnityEngine.Object.Destroy(texture2D);
				texture2D = null;
			}
		}
		return texture2D;
		unsafe static int GetValue(byte[] array, int offset)
		{
			fixed (byte* ptr2 = &array[offset])
			{
				return *(int*)ptr2;
			}
		}
	}

	public static byte[] Texture2D2RawData(Texture2D tex)
	{
		byte[] array = null;
		if (tex != null)
		{
			byte[] rawTextureData = tex.GetRawTextureData();
			array = new byte[rawTextureData.Length + 12];
			SetValue(array, 0, (int)tex.format);
			SetValue(array, 4, tex.width);
			SetValue(array, 8, tex.height);
			Buffer.BlockCopy(rawTextureData, 0, array, 12, rawTextureData.Length);
		}
		return array;
		unsafe static void SetValue(byte[] buffer, int offset, int value)
		{
			fixed (byte* ptr = &buffer[offset])
			{
				*(int*)ptr = value;
			}
		}
	}
}
