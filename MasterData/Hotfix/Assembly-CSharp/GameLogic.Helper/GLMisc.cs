using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using BProto.V.Combat;
using Cinemachine;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Model;
using GameLogic.UI;
using GameLogic.WorldModule;
using Google.Protobuf.Collections;
using HttpProto;
using InputWrapper;
using Naninovel;
using Pathfinding.RVO;
using UnityEngine;
using UnityEngine.AI;

namespace GameLogic.Helper;

public static class GLMisc
{
	private struct CacheStringKey(string string1, string string2, char spliteChar1, char spliteChar2)
	{
		private readonly string String1 = (string1.IsNullOrEmpty() ? "" : string1);

		private readonly string String2 = (string2.IsNullOrEmpty() ? "" : string2);

		private readonly char _spliteChar1 = spliteChar1;

		private readonly char _spliteChar2 = spliteChar2;

		public override int GetHashCode()
		{
			int num = String1.GetHashCode() ^ String2.GetHashCode();
			char spliteChar = _spliteChar1;
			int num2 = num ^ spliteChar.GetHashCode();
			spliteChar = _spliteChar2;
			return num2 ^ spliteChar.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj is CacheStringKey cacheStringKey)
			{
				if (String1 == cacheStringKey.String1 && String2 == cacheStringKey.String2 && _spliteChar1 == cacheStringKey._spliteChar1)
				{
					return _spliteChar2 == cacheStringKey._spliteChar2;
				}
				return false;
			}
			return false;
		}
	}

	public class LastLoginInfo
	{
		public string channel;

		public string platformUid;

		public string token;
	}

	public static readonly string LINE_SPLIT_CHAR_STRING = "^";

	public static readonly string NAME_CHANNEL_GOOGLE = "google";

	public static readonly string NAME_CHANNEL_FACEBOOK = "facebook";

	public static readonly string NAME_CHANNEL_GUEST = "guest";

	public static readonly string NAME_CHANNEL_QUICK = "quick";

	private static readonly string _NAME_LOGIN_INFO_CHANNEL = "pp_nli_channel";

	private static readonly string _NAME_LOGIN_INFO_PLATFORMUID = "pp_nli_id";

	private static readonly string _NAME_LOGIN_INFO_TOKEN = "pp_nli_token";

	private static StringBuilder _strBuilder = new StringBuilder();

	private static Dictionary<string, float> _dictInterval = new Dictionary<string, float>();

	private static readonly string[] LETTER_ARRAY = new string[26]
	{
		"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
		"K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
		"U", "V", "W", "X", "Y", "Z"
	};

	private static readonly Dictionary<int, string> RomanNumerals = new Dictionary<int, string>
	{
		{ 1000, "M" },
		{ 900, "CM" },
		{ 500, "D" },
		{ 400, "CD" },
		{ 100, "C" },
		{ 90, "XC" },
		{ 50, "L" },
		{ 40, "XL" },
		{ 10, "X" },
		{ 9, "IX" },
		{ 5, "V" },
		{ 4, "IV" },
		{ 1, "I" }
	};

	private static readonly string[] ChineseNumber = new string[10] { "零", "一", "二", "三", "四", "五", "六", "七", "八", "九" };

	private static readonly List<List<string>> _defaultCache2 = new List<List<string>>();

	private static Dictionary<CacheStringKey, List<List<string>>> _dictCacheParseCommonMultiStrFromStr = new Dictionary<CacheStringKey, List<List<string>>>();

	private static readonly List<string> _defaultCache = new List<string>();

	private static Dictionary<CacheStringKey, List<string>> _dictCacheParseCommonStrFromStr = new Dictionary<CacheStringKey, List<string>>();

	private static readonly List<int> _defaultCache4 = new List<int>();

	private static Dictionary<CacheStringKey, List<int>> _dictCacheParseIntFromStr = new Dictionary<CacheStringKey, List<int>>();

	private static readonly List<List<int>> _defaultCache3 = new List<List<int>>();

	private static Dictionary<CacheStringKey, List<List<int>>> _dictCacheParseMultiIntFromStr = new Dictionary<CacheStringKey, List<List<int>>>();

	private static bool _tryFound = false;

	private static Shader _charShader = null;

	private static Dictionary<CacheStringKey, bool> _dictCacheLineSpliteContain_and = new Dictionary<CacheStringKey, bool>();

	private static Dictionary<CacheStringKey, bool> _dictCacheLineSpliteContain_or = new Dictionary<CacheStringKey, bool>();

	private static List<DCombatBuff> _tempGetBulletParamAfterCombaterBuffEffect = new List<DCombatBuff>();

	private static readonly string _ELEMENT_REACTION_ALIAS = "ElementState";

	public static Shader CharShader
	{
		get
		{
			if (!_tryFound)
			{
				_tryFound = true;
				_charShader = Shader.Find(CommonModel.PATH_SHADER_MODEL_BATTLE_SHADER);
			}
			return _charShader;
		}
	}

	public static void Init()
	{
		_dictInterval.Clear();
	}

	public static string ConvertRomanNumber(int number)
	{
		string text = "";
		foreach (KeyValuePair<int, string> romanNumeral in RomanNumerals)
		{
			while (number >= romanNumeral.Key)
			{
				text += romanNumeral.Value;
				number -= romanNumeral.Key;
			}
		}
		return text;
	}

	public static string ShortenNumberString(uint number)
	{
		if (Localization.language == "Chinese")
		{
			if (number > 100000)
			{
				number /= 10000;
				return number + Localization.Get("ten_thousand");
			}
			return number.ToString();
		}
		if (number > 10000)
		{
			number /= 1000;
			return number + "K";
		}
		return number.ToString();
	}

	public static string ConvertChineseNumber(int number)
	{
		if (number >= 0 && number < 10)
		{
			return ChineseNumber[number];
		}
		return number.ToString();
	}

	public static void RectifyHeight(this CommonModel model)
	{
		if (!model.gameObject.activeSelf)
		{
			return;
		}
		Transform cachedTrans = model.CachedTrans;
		Vector3 position = cachedTrans.position;
		if (GetTerrainHeight(position, out var height))
		{
			position.y = height;
		}
		if (cachedTrans.position != position)
		{
			if (model.CC != null)
			{
				Vector3 motion = position - cachedTrans.position;
				model.CC.Move(motion);
			}
			else
			{
				cachedTrans.position = position;
			}
		}
		cachedTrans.RectifyRotation();
	}

	public static void RectifyRotation(this Transform self)
	{
		Vector3 forward = self.rotation * Vector3.forward;
		if (forward.y != 0f)
		{
			forward.y = 0f;
			self.rotation = Quaternion.LookRotation(forward);
		}
	}

	public static void AddImageEffect<T>(this Camera cam, Action<T> cb) where T : Component
	{
		if (cam != null)
		{
			T val = cam.GetComponent<T>();
			if (val == null)
			{
				val = cam.gameObject.AddComponent<T>();
			}
			cb?.Invoke(val);
		}
	}

	public static void RemoveImageEffect<T>(this Camera cam) where T : Component
	{
		if (cam != null)
		{
			T component = cam.GetComponent<T>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	public static void Snapshot(RenderTexture dst, Action beforeShot, Action afterShot, params Camera[] cams)
	{
		if (cams == null || cams.Length == 0)
		{
			return;
		}
		beforeShot?.Invoke();
		for (int i = 0; i < cams.Length; i++)
		{
			if (cams[i] != null)
			{
				RenderTexture targetTexture = cams[i].targetTexture;
				bool activeSelf = cams[i].gameObject.activeSelf;
				bool enabled = cams[i].enabled;
				cams[i].gameObject.SetActive(value: true);
				cams[i].enabled = false;
				cams[i].targetTexture = dst;
				cams[i].Render();
				cams[i].targetTexture = targetTexture;
				cams[i].enabled = enabled;
				cams[i].gameObject.SetActive(activeSelf);
			}
		}
		afterShot?.Invoke();
	}

	public static Vector3 CheckWithXOZBound(Vector4 bound, Vector3 pos)
	{
		if (pos.x < bound.x)
		{
			pos.x = bound.x;
		}
		else if (pos.x > bound.z)
		{
			pos.x = bound.z;
		}
		if (pos.z < bound.y)
		{
			pos.z = bound.y;
		}
		else if (pos.z > bound.w)
		{
			pos.z = bound.w;
		}
		return pos;
	}

	public static Vector3 FindApproximateCollisionPoint(Collider l, Collider r, bool isHitEffect = false)
	{
		Vector3 vector = l.ClosestPointOnBounds(r.bounds.center);
		Vector3 vector2 = r.ClosestPointOnBounds(l.bounds.center);
		float num = l.bounds.size.z / 2f;
		float num2 = r.bounds.size.z / 2f;
		Vector3 vector3 = (vector - vector2) * (num2 / (num + num2));
		Vector3 vector4 = vector2 + vector3;
		Vector3 center = r.bounds.center;
		center.y = vector4.y;
		if (isHitEffect)
		{
			vector4 = center + (vector4 - center).normalized * num2;
		}
		return vector4;
	}

	public static Vector3[] FindNavCorner(Vector3 src, Vector3 dest, Action<Vector3[], bool> cb = null)
	{
		bool arg = false;
		Vector3[] array = null;
		if (Vector3.Distance(src, dest) > 1E-05f)
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			int areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
			Vector3 neareast;
			if (NavMesh.CalculatePath(src, dest, areaMask, navMeshPath))
			{
				if (navMeshPath.corners.Length > 1)
				{
					array = new Vector3[navMeshPath.corners.Length - 1];
					Array.Copy(navMeshPath.corners, 1, array, 0, array.Length);
				}
			}
			else if (CheckNavValidPoint(src, 1f, 3, out neareast))
			{
				arg = true;
				if (NavMesh.CalculatePath(neareast, dest, areaMask, navMeshPath) && navMeshPath.corners.Length > 1)
				{
					array = navMeshPath.corners;
				}
			}
		}
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (GetTerrainHeight(array[i], out var height))
				{
					array[i].y = height;
				}
			}
			cb?.Invoke(array, arg);
		}
		return array;
	}

	public static bool FindNavCorner(Vector3 src, Vector3 dest, List<Vector3> out_list)
	{
		if (out_list == null)
		{
			return false;
		}
		out_list.Clear();
		if (Vector3.Distance(src, dest) > 0.5f)
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			int areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
			if (NavMesh.CalculatePath(src, dest, areaMask, navMeshPath) && navMeshPath.corners.Length > 1)
			{
				for (int i = 1; i < navMeshPath.corners.Length; i++)
				{
					out_list.Add(navMeshPath.corners[i]);
				}
				return true;
			}
		}
		return false;
	}

	public static bool CheckNavValidPoint(Vector3 point, float distance, int maxTry, out Vector3 neareast)
	{
		int areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
		if (maxTry < 1)
		{
			maxTry = 1;
		}
		neareast = Vector3.zero;
		int num = 0;
		while (num < maxTry)
		{
			if (NavMesh.SamplePosition(point, out var hit, distance, areaMask))
			{
				neareast = hit.position;
				return true;
			}
			num++;
			distance *= 2f;
		}
		return false;
	}

	public static Vector3 FindNavValidPoint(Vector3 src, Vector3 dest, float distance)
	{
		int areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
		if (NavMesh.SamplePosition(dest, out var hit, distance, areaMask))
		{
			dest = hit.position;
		}
		else if (NavMesh.Raycast(src, dest, out hit, areaMask))
		{
			dest = hit.position;
		}
		return dest;
	}

	public static bool GetTerrainHeight(Vector3 pos, out float height)
	{
		Vector3 origin = pos + Vector3.up * 3f;
		int layerMask = 8388608;
		bool flag = Physics.Raycast(origin, Vector3.down, out var hitInfo, 100f, layerMask);
		if (!flag)
		{
			flag = Physics.Raycast(origin, Vector3.up, out hitInfo, 100f, layerMask);
		}
		height = (flag ? hitInfo.point.y : 0f);
		return flag;
	}

	public static float GetSquareTerrainHeight(float x, float z, float xLength, float zLength)
	{
		Vector3 origin = new Vector3(x, 500f, z);
		Vector3 origin2 = new Vector3(x + xLength / 2f, 500f, z + zLength / 2f);
		Vector3 origin3 = new Vector3(x + xLength / 2f, 500f, z - zLength / 2f);
		Vector3 origin4 = new Vector3(x - xLength / 2f, 500f, z + zLength / 2f);
		Vector3 origin5 = new Vector3(x - xLength / 2f, 500f, z - zLength / 2f);
		int layerMask = 8388608;
		if (Physics.Raycast(origin, Vector3.down, out var hitInfo, 1000f, layerMask))
		{
			return hitInfo.point.y;
		}
		if (Physics.Raycast(origin2, Vector3.down, out hitInfo, 1000f, layerMask))
		{
			return hitInfo.point.y;
		}
		if (Physics.Raycast(origin3, Vector3.down, out hitInfo, 1000f, layerMask))
		{
			return hitInfo.point.y;
		}
		if (Physics.Raycast(origin4, Vector3.down, out hitInfo, 1000f, layerMask))
		{
			return hitInfo.point.y;
		}
		if (Physics.Raycast(origin5, Vector3.down, out hitInfo, 1000f, layerMask))
		{
			return hitInfo.point.y;
		}
		return 0f;
	}

	public static IAgent GetRVOAgent(this CommonModel model)
	{
		Vector3 position = model.CachedTrans.position;
		IAgent agent = RVOSimulator.active.GetSimulator().AddAgent(new Vector2(position.x, position.z), position.y);
		float b = 0.5f;
		float height = 2f;
		if (model.CC != null)
		{
			b = model.CC.radius;
			height = model.CC.height;
		}
		agent.Radius = Mathf.Max(0.001f, b);
		agent.Height = height;
		agent.Position = new Vector2(position.x, position.z);
		agent.ElevationCoordinate = position.y;
		return agent;
	}

	public static bool TestPointFanIntersection(ref Vector3 in_fanCenter, ref Vector2 in_fanAxis, float in_fanRadius, float in_fanAngle, ref Vector3 in_pointPos)
	{
		Vector2 normalized = in_fanAxis.normalized;
		if (Vector2.Distance(new Vector2(in_fanCenter.x, in_fanCenter.z), new Vector2(in_pointPos.x, in_pointPos.z)) >= in_fanRadius)
		{
			return false;
		}
		Vector2 lhs = default;
		lhs.x = in_pointPos.x - in_fanCenter.x;
		lhs.y = in_pointPos.z - in_fanCenter.z;
		lhs.Normalize();
		float f = Mathf.Acos(Mathf.Clamp(Vector2.Dot(lhs, normalized), -1f, 1f));
		in_fanAngle++;
		if (Mathf.Abs(f) <= in_fanAngle * (MathF.PI / 180f) * 0.5f)
		{
			return true;
		}
		return false;
	}

	public static List<float> ParseFloatFromStr_noCache(string in_str, char in_splitChar = '|', List<float> retList = null)
	{
		if (retList == null)
		{
			retList = new List<float>();
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(in_str))
		{
			return retList;
		}
		string[] array = in_str.Split(in_splitChar);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					float result = 0f;
					float.TryParse(array[i], out result);
					retList.Add(result);
				}
			}
		}
		return retList;
	}

	public static VecIntIntStr ParseVecIISFromStr_cache(string in_str)
	{
		VecIntIntStr zero = VecIntIntStr.zero;
		if (!string.IsNullOrEmpty(in_str))
		{
			List<string> list = in_str.ParseCommonStrFromStr_cache();
			if (list.Count == 3)
			{
				int result = 0;
				int.TryParse(list.get_Item(0), out result);
				zero.x = result;
				int.TryParse(list.get_Item(1), out result);
				zero.y = result;
				zero.z = list.get_Item(2);
			}
		}
		return zero;
	}

	public static Vector3 ParseVec3FromStr_noCache(string in_str, char in_splitChar = ';')
	{
		Vector3 zero = Vector3.zero;
		if (!string.IsNullOrEmpty(in_str))
		{
			List<string> list = in_str.ParseCommonStrFromStr_noCache(in_splitChar);
			if (list.Count == 3)
			{
				float result = 0f;
				float.TryParse(list.get_Item(0), out result);
				zero.x = result;
				float.TryParse(list.get_Item(1), out result);
				zero.y = result;
				float.TryParse(list.get_Item(2), out result);
				zero.z = result;
			}
		}
		return zero;
	}

	public static VecInt3 ParseVecInt3FromStr_noCache(string in_str, char in_splitChar = ';')
	{
		VecInt3 zero = VecInt3.zero;
		if (!string.IsNullOrEmpty(in_str))
		{
			List<string> list = in_str.ParseCommonStrFromStr_noCache(in_splitChar);
			if (list.Count == 3)
			{
				int result = 0;
				int.TryParse(list.get_Item(0), out result);
				zero.x = result;
				int.TryParse(list.get_Item(1), out result);
				zero.y = result;
				int.TryParse(list.get_Item(2), out result);
				zero.z = result;
			}
			else if (list.Count == 2)
			{
				int result2 = 0;
				int.TryParse(list.get_Item(0), out result2);
				zero.x = result2;
				int.TryParse(list.get_Item(1), out result2);
				zero.y = result2;
				zero.z = 0;
			}
		}
		return zero;
	}

	public static VecInt2 ParseVec2FromStr_noCache(string in_str)
	{
		VecInt2 zero = VecInt2.zero;
		if (!string.IsNullOrEmpty(in_str))
		{
			List<string> list = in_str.ParseCommonStrFromStr_noCache();
			if (list.Count >= 2)
			{
				int result = 0;
				int.TryParse(list.get_Item(0), out result);
				zero.x = result;
				int.TryParse(list.get_Item(1), out result);
				zero.y = result;
			}
		}
		return zero;
	}

	public static List<ItemData> ParseItemListFromStr_noCache(string in_str)
	{
		List<ItemData> list = new List<ItemData>();
		if (!string.IsNullOrEmpty(in_str))
		{
			List<List<string>> list2 = in_str.ParseCommonMultiStrFromStr_noCache();
			for (int i = 0; i < list2.Count; i++)
			{
				List<string> list3 = list2.get_Item(i);
				if (list3.Count >= 2)
				{
					list.Add(new ItemData
					{
						itemId = list3.get_Item(0).ToInt(),
						itemNum = list3.get_Item(1).ToInt()
					});
				}
			}
		}
		return list;
	}

	public static List<VecInt3> ParseMultiVec3FromStr_noCache(string in_str, char in_splitChar = ';')
	{
		List<VecInt3> list = new List<VecInt3>();
		string[] array = in_str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			VecInt3 item = ParseVecInt3FromStr_noCache(array[i], in_splitChar);
			list.Add(item);
		}
		return list;
	}

	public static List<VecInt2> ParseMultiVec2FromStr_noCache(string in_str)
	{
		List<VecInt2> list = new List<VecInt2>();
		string[] array = in_str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			VecInt2 item = ParseVec2FromStr_noCache(array[i]);
			list.Add(item);
		}
		return list;
	}

	public static List<List<string>> ParseCommonMultiStrFromStr_cache(this string in_str)
	{
		return in_str.ParseCommonMultiStrFromStr_cache('|', ';');
	}

	public static List<List<string>> ParseCommonMultiStrFromStr_cache(this string in_str, char in_splitChar, char in_splitChar2)
	{
		if (string.IsNullOrEmpty(in_str))
		{
			return _defaultCache2;
		}
		CacheStringKey key = new CacheStringKey(in_str, "", in_splitChar, in_splitChar2);
		if (!_dictCacheParseCommonMultiStrFromStr.ContainsKey(key))
		{
			List<List<string>> value = in_str.ParseCommonMultiStrFromStr_noCache(in_splitChar, in_splitChar2);
			_dictCacheParseCommonMultiStrFromStr.Add(key, value);
		}
		return _dictCacheParseCommonMultiStrFromStr.get_Item(key);
	}

	public static List<List<string>> ParseCommonMultiStrFromStr_noCache(this string in_str, char in_splitChar = '|', char in_splitChar2 = ';')
	{
		List<List<string>> list = new List<List<string>>();
		if (string.IsNullOrEmpty(in_str))
		{
			return list;
		}
		List<string> list2 = in_str.ParseCommonStrFromStr_noCache(in_splitChar);
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i).ParseCommonStrFromStr_noCache(in_splitChar2));
		}
		return list;
	}

	public static List<string> ParseCommonStrFromStr_cache(this string in_str)
	{
		return in_str.ParseCommonStrFromStr_cache(';');
	}

	public static List<string> ParseCommonStrFromStr_cache(this string in_str, char in_splitChar)
	{
		if (string.IsNullOrEmpty(in_str))
		{
			return _defaultCache;
		}
		CacheStringKey key = new CacheStringKey(in_str, "", in_splitChar, ' ');
		if (!_dictCacheParseCommonStrFromStr.ContainsKey(key))
		{
			List<string> value = in_str.ParseCommonStrFromStr_noCache(in_splitChar);
			_dictCacheParseCommonStrFromStr.Add(key, value);
		}
		return _dictCacheParseCommonStrFromStr.get_Item(key);
	}

	public static List<string> ParseCommonStrFromStr_noCache(this string in_str, char in_splitChar = ';')
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(in_str))
		{
			return list;
		}
		string[] array = in_str.Split(in_splitChar);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				list.Add(array[i]);
			}
		}
		return list;
	}

	public static List<int> ParseIntFromStr_cache(this string in_str)
	{
		return in_str.ParseIntFromStr_cache('|');
	}

	public static List<int> ParseIntFromStr_cache(this string in_str, char in_splitChar)
	{
		if (string.IsNullOrEmpty(in_str))
		{
			return _defaultCache4;
		}
		CacheStringKey key = new CacheStringKey(in_str, "", in_splitChar, ' ');
		if (!_dictCacheParseIntFromStr.ContainsKey(key))
		{
			List<int> value = in_str.ParseIntFromStr_noCache(in_splitChar);
			_dictCacheParseIntFromStr.Add(key, value);
		}
		return _dictCacheParseIntFromStr.get_Item(key);
	}

	public static List<int> ParseIntFromStr_noCache(this string in_str, char in_splitChar = '|')
	{
		List<int> list = new List<int>();
		if (string.IsNullOrEmpty(in_str))
		{
			return list;
		}
		string[] array = in_str.Split(in_splitChar);
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public static List<List<int>> ParseMultiIntFromStr_cache(this string in_str)
	{
		if (string.IsNullOrEmpty(in_str))
		{
			return _defaultCache3;
		}
		CacheStringKey key = new CacheStringKey(in_str, "", ' ', ' ');
		if (!_dictCacheParseMultiIntFromStr.ContainsKey(key))
		{
			List<List<int>> value = ParseMultiIntFromStr_noCache(in_str);
			_dictCacheParseMultiIntFromStr.Add(key, value);
		}
		return _dictCacheParseMultiIntFromStr.get_Item(key);
	}

	public static List<List<int>> ParseMultiIntFromStr_noCache(string in_str)
	{
		List<List<int>> list = new List<List<int>>();
		if (string.IsNullOrEmpty(in_str))
		{
			return list;
		}
		List<string> list2 = in_str.ParseCommonStrFromStr_noCache('|');
		for (int i = 0; i < list2.Count; i++)
		{
			List<int> item = list2.get_Item(i).ParseIntFromStr_noCache(';');
			list.Add(item);
		}
		return list;
	}

	public static string GetValueByKey(this string in_str, string key)
	{
		if (in_str.IsNullOrEmpty() || key.IsNullOrEmpty())
		{
			return null;
		}
		string[] array = in_str.Split(',');
		foreach (string text in array)
		{
			if (text.Contains(key))
			{
				string[] array2 = text.Split('=');
				if (array2.Length == 2)
				{
					return array2[1];
				}
			}
		}
		return null;
	}

	public static void ResetDraggablePanelPosition_vert(UIPanel io_panel, int in_Y = 0)
	{
		if (!(io_panel == null))
		{
			io_panel.clipOffset = new Vector2(0f, -1 * in_Y);
			Vector3 localPosition = io_panel.transform.localPosition;
			localPosition.y = in_Y;
			io_panel.transform.localPosition = localPosition;
			SpringPanel component = io_panel.GetComponent<SpringPanel>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	public static void ResetDraggablePanelPosition_hori(UIPanel io_panel, int in_X = 0)
	{
		if (!(io_panel == null))
		{
			io_panel.clipOffset = new Vector2(-1 * in_X, 0f);
			Vector3 localPosition = io_panel.transform.localPosition;
			localPosition.x = in_X;
			io_panel.transform.localPosition = localPosition;
			SpringPanel component = io_panel.GetComponent<SpringPanel>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	public static T GetUIComponent<T>(string in_name, Transform in_parent) where T : UIComponentBase
	{
		T val = null;
		if (in_parent == null)
		{
			return val;
		}
		GameObject gameObject = MonoSingleton<UIComponentPoolMgr>.Get().Alloc(in_name, in_parent);
		if (gameObject != null)
		{
			val = gameObject.GetComponent<T>();
			if (val != null)
			{
				val.SetPrefabName(in_name);
				Misc.SetLayer(val.gameObject, in_parent.gameObject.layer);
				SetActive(val.gameObject, in_enable: true);
				val.Reset();
			}
		}
		return val;
	}

	public static void ReleaseUIComponent(UIComponentBase in_component)
	{
		if (!(in_component == null) && !(in_component.transform.parent == MonoSingleton<UIComponentPoolMgr>.Get().SpawnPool))
		{
			SetActive(in_component.gameObject, in_enable: false);
			in_component.DoClear();
			in_component.Reset();
			MonoSingleton<UIComponentPoolMgr>.Get().Free(in_component.gameObject, in_component.PrefabName);
		}
	}

	public static Texture LoadUITexture(string in_name, string in_folder = "")
	{
		Dictionary<string, string> localizationTextures = Singleton<GameLogic.GameModules.PlayerModule.LocalizationManager>.Get().LocalizationTextures;
		string path = ((!localizationTextures.ContainsKey(in_name)) ? ("UI/texture/" + ((!string.IsNullOrEmpty(in_folder)) ? (in_folder + "/") : string.Empty) + in_name) : (Singleton<GameLogic.GameModules.PlayerModule.LocalizationManager>.Get().TexturePath + localizationTextures.get_Item(in_name)));
		return Singleton<AssetsManager>.Get().Load<Texture>(path);
	}

	public static Texture LoadUITexture_Comic(string in_name, string in_folder = "")
	{
		string path = "Naninovel/Backgrounds/ComicBG/" + ((!string.IsNullOrEmpty(in_folder)) ? (in_folder + "/") : string.Empty) + in_name;
		return Singleton<AssetsManager>.Get().Load<Texture>(path);
	}

	public static AnimationClip LoadUIAnimation(string in_name, string in_folder = "")
	{
		string path = "UI/anim/" + ((!string.IsNullOrEmpty(in_folder)) ? (in_folder + "/") : string.Empty) + in_name;
		return Singleton<AssetsManager>.Get().Load<AnimationClip>(path);
	}

	public static T SafeAddComponent<T>(this GameObject mo_obj) where T : Component
	{
		T val = mo_obj.GetComponent<T>();
		if (val == null)
		{
			val = mo_obj.AddComponent<T>();
		}
		return val;
	}

	public static string GetFormateDate(string in_cutoff, int in_type)
	{
		DateTime now = DateTime.Now;
		int year = now.Year;
		int month = now.Month;
		int day = now.Day;
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string text = ((!(in_cutoff == string.Empty)) ? in_cutoff : "-");
		if (in_type == 0)
		{
			empty = year.ToString();
			empty2 = month.ToString("00");
			empty3 = day.ToString("00");
			return empty3 + text + empty2 + text + empty;
		}
		empty = year.ToString();
		empty2 = month.ToString();
		empty3 = day.ToString();
		return empty + text + empty2 + text + empty3;
	}

	public static string FormTimeStringInHour(long in_seconds)
	{
		_strBuilder.Remove(0, _strBuilder.Length);
		long num = in_seconds / 60 / 60;
		long num2 = (in_seconds - num * 60 * 60) / 60;
		long value = in_seconds - num * 60 * 60 - num2 * 60;
		if (num > 0)
		{
			_strBuilder.Append("99'99\"");
		}
		else
		{
			if (num2 > 0)
			{
				_strBuilder.Append(num2);
				_strBuilder.Append("'");
			}
			else
			{
				_strBuilder.Append("00'");
			}
			_strBuilder.Append(value);
			_strBuilder.Append("\"");
		}
		return _strBuilder.ToString();
	}

	public static string FormTimeString(int in_seconds)
	{
		_strBuilder.Remove(0, _strBuilder.Length);
		int num = in_seconds / 60 / 60;
		int num2 = (in_seconds - num * 60 * 60) / 60;
		int num3 = in_seconds - num * 60 * 60 - num2 * 60;
		if (num > 0)
		{
			if (num < 10)
			{
				_strBuilder.Append("0");
			}
			_strBuilder.Append(num);
			_strBuilder.Append(":");
		}
		if (num2 > 0)
		{
			if (num2 < 10)
			{
				_strBuilder.Append("0");
			}
			_strBuilder.Append(num2);
			_strBuilder.Append(":");
		}
		else
		{
			_strBuilder.Append("00:");
		}
		if (num3 > 0)
		{
			if (num3 < 10)
			{
				_strBuilder.Append("0");
			}
			_strBuilder.Append(num3);
		}
		else
		{
			_strBuilder.Append("00");
		}
		return _strBuilder.ToString();
	}

	public static string FormDigitString(long in_number)
	{
		_strBuilder.Remove(0, _strBuilder.Length);
		string text = in_number.ToString();
		for (int i = 0; i < text.Length; i++)
		{
			_strBuilder.Append(text.get_Chars(i));
			if ((text.Length - 1 - i) % 3 == 0 && i != text.Length - 1)
			{
				_strBuilder.Append(",");
			}
		}
		return _strBuilder.ToString();
	}

	public static void SetButtonEnable(GameObject in_btn, bool in_enable)
	{
		if (!(in_btn == null))
		{
			BoxCollider componentInChildren = in_btn.GetComponentInChildren<BoxCollider>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = in_enable;
			}
			in_btn.GetComponent<VGButton>()?.SetEnable(in_enable);
		}
	}

	public static void SetTextureGray(GameObject in_topNode, bool in_gray)
	{
		if (in_topNode == null)
		{
			return;
		}
		UITexture[] componentsInChildren = in_topNode.GetComponentsInChildren<UITexture>();
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].shader = (in_gray ? Shader.Find("Unlit/Transparent Grayed") : Shader.Find("Unlit/Transparent Colored"));
			}
		}
	}

	public static void SetTextureGray(UITexture texture, bool in_gray)
	{
		if (!(texture == null))
		{
			texture.shader = (in_gray ? Shader.Find("Unlit/Transparent Grayed") : Shader.Find("Unlit/Transparent Colored"));
		}
	}

	public static void SetSpriteGray(GameObject in_topNode, bool in_gray)
	{
		if (in_topNode == null)
		{
			return;
		}
		UI2DSprite[] componentsInChildren = in_topNode.GetComponentsInChildren<UI2DSprite>();
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].shader = (in_gray ? Shader.Find("Unlit/Transparent Grayed") : Shader.Find("Unlit/Transparent Colored"));
			}
		}
	}

	public static void SetSpriteGray(UI2DSprite sprite, bool in_gray)
	{
		if (!(sprite == null))
		{
			sprite.shader = (in_gray ? Shader.Find("Unlit/Transparent Grayed") : Shader.Find("Unlit/Transparent Colored"));
		}
	}

	public static bool GetButtonEnable(GameObject in_btn)
	{
		if (in_btn == null)
		{
			return false;
		}
		BoxCollider componentInChildren = in_btn.GetComponentInChildren<BoxCollider>();
		if (componentInChildren != null)
		{
			return componentInChildren.enabled;
		}
		return false;
	}

	public static float Vector2Cross(Vector2 in_v1, Vector2 in_v2)
	{
		return in_v1.x * in_v2.y - in_v1.y * in_v2.x;
	}

	public static float Vector2Multiply(Vector2 in_v1, Vector2 in_v2)
	{
		return in_v1.x * in_v2.x + in_v1.y * in_v2.y;
	}

	public static bool LineSegementsIntersect(Vector2 in_p1, Vector2 in_p2, Vector2 in_q1, Vector2 in_q2, out Vector2 ot_intersection, bool in_considerCollinearOverlapAsIntersect = false)
	{
		ot_intersection = default;
		Vector2 vector = in_p2 - in_p1;
		Vector2 vector2 = in_q2 - in_q1;
		float num = Vector2Cross(vector, vector2);
		float f = Vector2Cross(in_q1 - in_p1, vector);
		if (Mathf.Abs(num) < float.Epsilon && Mathf.Abs(f) < float.Epsilon)
		{
			if (in_considerCollinearOverlapAsIntersect && ((0f <= Vector2Multiply(in_q1 - in_p1, vector) && Vector2Multiply(in_q1 - in_p1, vector) <= Vector2Multiply(vector, vector)) || (0f <= Vector2Multiply(in_p1 - in_q1, vector2) && Vector2Multiply(in_p1 - in_q1, vector2) <= Vector2Multiply(vector2, vector2))))
			{
				return true;
			}
			return false;
		}
		if (Mathf.Abs(num) < float.Epsilon && !(Mathf.Abs(f) < float.Epsilon))
		{
			return false;
		}
		float num2 = Vector2Cross(in_q1 - in_p1, vector2) / num;
		float num3 = Vector2Cross(in_q1 - in_p1, vector) / num;
		if (!(Mathf.Abs(num) < float.Epsilon) && 0f <= num2 && num2 <= 1f && 0f <= num3 && num3 <= 1f)
		{
			ot_intersection = in_p1 + num2 * vector;
			return true;
		}
		return false;
	}

	public static bool LineSegementRectIntersect(Vector2 in_p1, Vector2 in_p2, Vector2 in_rectCorner1, Vector2 in_rectCorner2, List<Vector2> ot_intersection)
	{
		bool result = false;
		if (ot_intersection == null)
		{
			ot_intersection = new List<Vector2>();
		}
		Vector2 ot_intersection2 = Vector2.zero;
		Vector2 vector = new Vector2(Mathf.Max(in_rectCorner1.x, in_rectCorner2.x), Mathf.Max(in_rectCorner1.y, in_rectCorner2.y));
		Vector2 vector2 = new Vector2(Mathf.Max(in_rectCorner1.x, in_rectCorner2.x), Mathf.Min(in_rectCorner1.y, in_rectCorner2.y));
		Vector2 vector3 = new Vector2(Mathf.Min(in_rectCorner1.x, in_rectCorner2.x), Mathf.Min(in_rectCorner1.y, in_rectCorner2.y));
		Vector2 vector4 = new Vector2(Mathf.Min(in_rectCorner1.x, in_rectCorner2.x), Mathf.Max(in_rectCorner1.y, in_rectCorner2.y));
		if (LineSegementsIntersect(in_p1, in_p2, vector, vector2, out ot_intersection2))
		{
			result = true;
			ot_intersection.Add(ot_intersection2);
		}
		if (LineSegementsIntersect(in_p1, in_p2, vector2, vector3, out ot_intersection2))
		{
			result = true;
			ot_intersection.Add(ot_intersection2);
		}
		if (LineSegementsIntersect(in_p1, in_p2, vector3, vector4, out ot_intersection2))
		{
			result = true;
			ot_intersection.Add(ot_intersection2);
		}
		if (LineSegementsIntersect(in_p1, in_p2, vector4, vector, out ot_intersection2))
		{
			result = true;
			ot_intersection.Add(ot_intersection2);
		}
		return result;
	}

	public static bool IsPointInRect(Vector2 in_p, Vector2 in_rectCorner1, Vector2 in_rectCorner2)
	{
		if (Mathf.Min(in_rectCorner1.x, in_rectCorner2.x) <= in_p.x && in_p.x <= Mathf.Max(in_rectCorner1.x, in_rectCorner2.x) && Mathf.Min(in_rectCorner1.y, in_rectCorner2.y) <= in_p.y && in_p.y <= Mathf.Max(in_rectCorner1.y, in_rectCorner2.y))
		{
			return true;
		}
		return false;
	}

	public static Vector3 GetScreenPositionFromWorldPosition(Camera in_cam, Vector3 in_worldPos)
	{
		Vector3 result = Vector3.zero;
		if (in_cam != null)
		{
			Vector3 forward = in_cam.transform.forward;
			Vector3 vector = in_worldPos - in_cam.transform.position;
			float num = Vector3.Dot(forward, vector);
			if (num <= 0f)
			{
				Vector3 vector2 = forward * num * 1.01f;
				in_worldPos = in_cam.transform.position + (vector - vector2);
				result = in_cam.WorldToScreenPoint(in_worldPos);
			}
			else
			{
				result = in_cam.WorldToScreenPoint(in_worldPos);
			}
		}
		return result;
	}

	public static Vector3 GetScreenPositionFromWorldPosition(Vector3 in_worldPosNow, Camera in_camNow, Vector3 in_camPositionCalculate, Quaternion in_camRotationCalculate)
	{
		Vector3 zero = Vector3.zero;
		if (in_camNow != null)
		{
			Vector3 position = Misc.InverseTransformPoint(in_camPositionCalculate, in_camRotationCalculate, Vector3.one, in_worldPosNow);
			Vector3 in_worldPos = in_camNow.transform.TransformPoint(position);
			return GetScreenPositionFromWorldPosition(in_camNow, in_worldPos);
		}
		return zero;
	}

	public static Vector3 GetViewPortPointFromWorldPosition(Camera in_camNow, Vector3 in_worldPosNow, Vector3 in_camPositionCalculate, Quaternion in_camRotationCalculate)
	{
		Vector3 zero = Vector3.zero;
		if (in_camNow != null)
		{
			Vector3 position = Misc.InverseTransformPoint(in_camPositionCalculate, in_camRotationCalculate, Vector3.one, in_worldPosNow);
			Vector3 position2 = in_camNow.transform.TransformPoint(position);
			return in_camNow.WorldToViewportPoint(position2);
		}
		return zero;
	}

	public static Vector2 IgnoreY(this Vector3 v)
	{
		return new Vector2(v.x, v.z);
	}

	public static float GetGeneralTimeLerpPrecent(float in_loopLengthSeconds)
	{
		if (in_loopLengthSeconds <= 0f)
		{
			in_loopLengthSeconds = 1f;
		}
		float num = Time.realtimeSinceStartup / in_loopLengthSeconds;
		return num - (float)(int)num;
	}

	public static bool GetActive(Transform in_trans)
	{
		if (in_trans == null)
		{
			return false;
		}
		return GetActive(in_trans.gameObject);
	}

	public static bool GetActive(MonoBehaviour in_monob)
	{
		return GetActive(in_monob.gameObject);
	}

	public static bool GetActive(GameObject in_obj)
	{
		if (in_obj == null)
		{
			return false;
		}
		return in_obj.activeSelf;
	}

	public static void SetActive(GameObject[] mo_obj, bool in_enable)
	{
		if (mo_obj != null)
		{
			for (int i = 0; i < mo_obj.Length; i++)
			{
				SetActive(mo_obj[i], in_enable);
			}
		}
	}

	public static void SetActive(MonoBehaviour[] mo_obj, bool in_enable)
	{
		if (mo_obj != null)
		{
			for (int i = 0; i < mo_obj.Length; i++)
			{
				SetActive(mo_obj[i], in_enable);
			}
		}
	}

	public static void SetActive(Transform[] mo_trans, bool in_enable)
	{
		if (mo_trans != null)
		{
			for (int i = 0; i < mo_trans.Length; i++)
			{
				SetActive(mo_trans[i], in_enable);
			}
		}
	}

	public static void SetActive(Transform mo_trans, bool in_enable)
	{
		if (mo_trans != null)
		{
			SetActive(mo_trans.gameObject, in_enable);
		}
	}

	public static void SetActive(Transform mo_trans, string path, bool in_enable)
	{
		if (mo_trans != null)
		{
			Transform child = GetChild(mo_trans, path);
			if (child != null)
			{
				SetActive(child.gameObject, in_enable);
			}
		}
	}

	public static void SetActive(MonoBehaviour mo_monob, bool in_enable)
	{
		if (mo_monob != null)
		{
			SetActive(mo_monob.gameObject, in_enable);
		}
	}

	public static void SetActive(GameObject mo_obj, bool in_enable)
	{
		if (!(mo_obj == null) && mo_obj.activeSelf != in_enable)
		{
			mo_obj.SetActive(in_enable);
		}
	}

	public static void HideAllChild(Transform mo_trans)
	{
		if (!(mo_trans == null))
		{
			for (int i = 0; i < mo_trans.childCount; i++)
			{
				SetActive(mo_trans.GetChild(i), in_enable: false);
			}
		}
	}

	public static void ShowEffect(this CommonEffect effect, bool value)
	{
		if (!(effect != null))
		{
			return;
		}
		if (value)
		{
			if (effect.Body.gameObject.layer != effect.Layer)
			{
				Misc.SetLayer(effect.ArrNodeNeedChangelayer, effect.Layer);
			}
		}
		else if (effect.Body.gameObject.layer != 31)
		{
			Misc.SetLayer(effect.ArrNodeNeedChangelayer, 31);
		}
	}

	public static CommonEffect PlayUIEffect(string name, Transform parent, bool in_fullPath = false)
	{
		if (!MonoSingleton<EffectMgr>.Valid())
		{
			return null;
		}
		string text = name;
		if (!in_fullPath)
		{
			text = "Prefab/Effect/UI/" + text;
		}
		return MonoSingleton<EffectMgr>.Get().PlayEffect(text, parent);
	}

	public static void PlayUIEffectDelay(string name, Transform parent, float delay, bool in_fullPath = false)
	{
		if (!MonoSingleton<EffectMgr>.Valid())
		{
			return;
		}
		string path = name;
		if (!in_fullPath)
		{
			path = "Prefab/Effect/UI/" + path;
		}
		GameTimer.Create(delay, null, () =>
		{
			if (parent != null)
			{
				MonoSingleton<EffectMgr>.Get().PlayEffect(path, parent, string.Empty, null, reply: true);
			}
		});
	}

	public static void ClearUIEffect(Transform in_top)
	{
		if (!(in_top == null))
		{
			CommonEffect[] componentsInChildren = in_top.GetComponentsInChildren<CommonEffect>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Term();
			}
		}
	}

	public static void GetSkillOfCharacter(Character in_buddyChar, List<Skill> ot_skillPool, bool in_clear = true)
	{
		if (ot_skillPool == null)
		{
			ot_skillPool = new List<Skill>();
		}
		if (in_clear)
		{
			ot_skillPool.Clear();
		}
		if (!(in_buddyChar != null) || in_buddyChar.SkillSystem == null || in_buddyChar.SkillSystem.Selected == null)
		{
			return;
		}
		for (int i = 0; i < in_buddyChar.SkillSystem.Selected.Length; i++)
		{
			Skill skill = in_buddyChar.SkillSystem.Selected[i];
			if (skill != null && skill.Data != null)
			{
				ot_skillPool.Add(skill);
			}
		}
	}

	public static void GetSkillOfBuddy(Buddy in_buddy, Dictionary<int, List<Skill>> ot_skills)
	{
		if (ot_skills == null)
		{
			ot_skills = new Dictionary<int, List<Skill>>();
		}
		ot_skills.Clear();
		if (in_buddy == null || in_buddy.UnlockedChars == null)
		{
			return;
		}
		for (int i = 0; i < in_buddy.UnlockedChars.Length; i++)
		{
			Character character = in_buddy.UnlockedChars[i];
			if (!(character != null) || character.Data == null || character.SkillSystem == null || character.SkillSystem.Selected == null)
			{
				continue;
			}
			int iD = character.Data.ID;
			for (int j = 0; j < character.SkillSystem.Selected.Length; j++)
			{
				Skill skill = character.SkillSystem.Selected[j];
				if (skill == null || skill.Data == null)
				{
					continue;
				}
				if (ot_skills.ContainsKey(iD))
				{
					List<Skill> list = ot_skills.get_Item(iD);
					if (!list.Contains(skill))
					{
						list.Add(skill);
					}
				}
				else
				{
					List<Skill> list2 = new List<Skill>();
					list2.Add(skill);
					ot_skills.Add(iD, list2);
				}
			}
		}
	}

	public static int GetCombatValue(Buddy in_buddy, GameData_CharacterPlayer in_buddyData)
	{
		if (in_buddyData != null)
		{
			return 1000 + in_buddyData.ID;
		}
		return 1000;
	}

	public static void BounceIcon(Transform in_icon)
	{
		if (in_icon == null)
		{
			return;
		}
		float generalTimeLerpPrecent = GetGeneralTimeLerpPrecent(2f);
		float y = 0f;
		if (generalTimeLerpPrecent >= 0.4f)
		{
			float num = 0f;
			_ = 0.5f;
			if (!(generalTimeLerpPrecent < 0.6f))
			{
				if (generalTimeLerpPrecent < 0.7f)
				{
					num = (generalTimeLerpPrecent - 0.6f) * 10f;
					y = num * 10f;
				}
				else if (generalTimeLerpPrecent < 0.8f)
				{
					num = (generalTimeLerpPrecent - 0.7f) * 10f;
					y = 10f - num * 10f;
				}
				else if (generalTimeLerpPrecent < 0.9f)
				{
					num = (generalTimeLerpPrecent - 0.8f) * 10f;
					y = num * 5f;
				}
				else
				{
					num = (generalTimeLerpPrecent - 0.9f) * 10f;
					y = 5f - num * 5f;
				}
			}
		}
		Vector3 localPosition = in_icon.transform.localPosition;
		in_icon.transform.localPosition = new Vector3(localPosition.x, y, localPosition.z);
	}

	public static int GetAttribute_hp(DCombater in_combater, Character in_char, Camp camp)
	{
		if (in_combater == null || in_char == null)
		{
			return 0;
		}
		int num = getAttribute_someStrangeBaseAttribute(in_char, CharacterAttribKey.HP, CharacterAttribKey.HpBonus);
		if (!in_combater.IsPlayer && camp == Camp.Blue)
		{
			num = (int)((float)num * MonoSingleton<DungeonSwitchMgr>.Get().DungeonMonsterBonus);
		}
		return num;
	}

	public static int GetAttribute_attack(DCombater in_combater, Character in_char, Camp camp)
	{
		if (in_combater == null || in_char == null)
		{
			return 0;
		}
		int num = getAttribute_someStrangeBaseAttribute(in_char, CharacterAttribKey.Attack, CharacterAttribKey.AttackBonus);
		if (!in_combater.IsPlayer && camp == Camp.Blue)
		{
			num = (int)((float)num * MonoSingleton<DungeonSwitchMgr>.Get().DungeonMonsterBonus);
		}
		var (min, max) = DCombatDefine.AttrRanges.get_Item(CharacterAttribKey.Attack);
		return num.Between(min, max);
	}

	public static int GetAttribute_defence(DCombater in_combater, Character in_char, Camp camp)
	{
		if (in_combater == null || in_char == null)
		{
			return 0;
		}
		int attribute_someStrangeBaseAttribute = getAttribute_someStrangeBaseAttribute(in_char, CharacterAttribKey.Defence, CharacterAttribKey.DefenceBonus);
		var (min, max) = DCombatDefine.AttrRanges.get_Item(CharacterAttribKey.Defence);
		return attribute_someStrangeBaseAttribute.Between(min, max);
	}

	public static int RealDamageType(this GameData_Bullet data, DCombater combater)
	{
		if (combater == null)
		{
			return data.damageType;
		}
		int elementChangeBuffType = combater.GetElementChangeBuffType();
		if (elementChangeBuffType > 0 && data.damageType == 0)
		{
			return elementChangeBuffType;
		}
		return data.damageType;
	}

	public static GameData_MonsterAttribute GetMonsterAttribute(GameData_Character characterData)
	{
		if (characterData == null)
		{
			return null;
		}
		GameData_MonsterAttribute monData = null;
		if (characterData.type > 1 && characterData.attributeId > 0)
		{
			monData = Singleton<DataHub>.Get().GetData<GameData_MonsterAttribute>(characterData.attributeId);
			int diffLevel = Singleton<DCombatManager>.Get().MonsterDiffLevel;
			if (monData != null && diffLevel > 0)
			{
				monData = Singleton<DataHub>.Get().FindData((GameData_MonsterAttribute x) => x.attributeId == monData.attributeId && x.level == diffLevel);
			}
		}
		return monData;
	}

	public static float GetTeamPowerAttributeBonus(float in_teamToDungeonRatio)
	{
		float num = Mathf.Clamp(in_teamToDungeonRatio, 0.5f, 2f);
		if (num == 0.5f)
		{
			return 2f;
		}
		if (num <= 0.55f)
		{
			return 1.8f;
		}
		if (num <= 0.6f)
		{
			return 1.7f;
		}
		if (num <= 0.65f)
		{
			return 1.6f;
		}
		if (num <= 0.7f)
		{
			return 1.5f;
		}
		if (num <= 0.75f)
		{
			return 1.4f;
		}
		if (num <= 0.8f)
		{
			return 1.3f;
		}
		if (num <= 0.85f)
		{
			return 1.2f;
		}
		if (num <= 0.9f)
		{
			return 1.1f;
		}
		if (num <= 1f)
		{
			return 1f;
		}
		if (num <= 1.1f)
		{
			return 0.95f;
		}
		if (num <= 1.2f)
		{
			return 0.9f;
		}
		if (num <= 1.3f)
		{
			return 0.85f;
		}
		if (num <= 1.4f)
		{
			return 0.8f;
		}
		if (num <= 1.5f)
		{
			return 0.7f;
		}
		if (num <= 1.8f)
		{
			return 0.6f;
		}
		if (num <= 2f)
		{
			return 0.5f;
		}
		return 1f;
	}

	private static int getAttribute_someStrangeBaseAttribute(Character in_char, CharacterAttribKey in_key, CharacterAttribKey in_bonusKey)
	{
		if (in_char != null && in_char.Data != null)
		{
			CharacterAttribute characterAttribute = new CharacterAttribute();
			characterAttribute.Refresh(in_char.Attributes);
			if (in_char.ExtraAttributes != null)
			{
				characterAttribute.Sum(in_char.ExtraAttributes);
			}
			CharacterAttribute characterAttribute2 = new CharacterAttribute();
			CharacterAttribute characterAttribute3 = new CharacterAttribute();
			CharacterAttribute characterAttribute4 = new CharacterAttribute();
			CharacterAttribute characterAttribute5 = new CharacterAttribute();
			float num = 1f;
			if (in_char.OwnerBuddy != null)
			{
				characterAttribute2 = Singleton<GameLogic.GameModules.CharacterModule.CharacterManager>.Get().GetCharLevelAttributes(in_char.Data.ID, in_char.OwnerBuddy.Level).Sum(Singleton<GameLogic.GameModules.CharacterModule.CharacterManager>.Get().GetBuddyLevelBreakAttributes(in_char.OwnerBuddy.ID, in_char.OwnerBuddy.LevelBreak));
				GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(in_char.OwnerBuddy.ID, in_char.OwnerBuddy.Awaken);
				if (awakenData != null)
				{
					switch (in_key)
					{
					case CharacterAttribKey.HP:
						num += awakenData.GetAttribute(0).ToFloat10000();
						break;
					case CharacterAttribKey.Attack:
						num += awakenData.GetAttribute(1).ToFloat10000();
						break;
					case CharacterAttribKey.Defence:
						num += awakenData.GetAttribute(2).ToFloat10000();
						break;
					}
				}
				if (in_char.OwnerBuddy.EquipWear != null)
				{
					characterAttribute3 = in_char.OwnerBuddy.EquipWear.GetWeaponAttributes();
					characterAttribute4 = in_char.OwnerBuddy.EquipWear.GetSuitsAttributes();
				}
				characterAttribute5 = in_char.OwnerBuddy.Talent.GetTalentAttrs();
			}
			float num2 = (float)(characterAttribute.Get(in_key) + characterAttribute2.Get(in_key)) * num;
			float num3 = 1f + characterAttribute5.Get(in_bonusKey).ToFloat10000() + characterAttribute3.Get(in_bonusKey).ToFloat10000() + characterAttribute4.Get(in_bonusKey).ToFloat10000();
			return (int)(num2 * num3);
		}
		return 0;
	}

	public static string GetAttributeTitle(int in_attributeType)
	{
		CharacterAttribKey characterAttribKey = (CharacterAttribKey)in_attributeType;
		return Localization.Get(GlobalConfig.UI_ATTRIBUTE_PREFIX + characterAttribKey);
	}

	public static bool CheckAttributeShowTips(int key)
	{
		return DataMisc.GetAttributeDescriptions(key).Count > 0;
	}

	public static ControlButton FromJSButtonText(string bs)
	{
		if (string.IsNullOrEmpty(bs))
		{
			return ControlButton.Void;
		}
		return (ControlButton)Enum.Parse(typeof(ControlButton), bs, ignoreCase: true);
	}

	public static float GetFrameTime()
	{
		if (InCity() || !MonoSingleton<DCombatFramePlayer>.Valid())
		{
			return Time.realtimeSinceStartup;
		}
		return MonoSingleton<DCombatFramePlayer>.Get().FrameTime;
	}

	public static bool InCity()
	{
		if (MonoSingleton<WorldSceneMgr>.Valid())
		{
			WorldType currentWorldType = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldType;
			if (currentWorldType == WorldType.City || currentWorldType == WorldType.Debut)
			{
				return true;
			}
		}
		return false;
	}

	public static string ParseSkillEffectText(int in_skillLevel, string in_descStr, bool isIncludeNext = false, bool isMax = false)
	{
		if (string.IsNullOrEmpty(in_descStr) || in_skillLevel < 0)
		{
			return string.Empty;
		}
		string text = in_descStr;
		List<string> list = new List<string>();
		string text2 = string.Empty;
		for (int i = 0; i < in_descStr.Length; i++)
		{
			if (text2 == string.Empty)
			{
				if (in_descStr.get_Chars(i) == '{')
				{
					text2 = "{";
				}
				continue;
			}
			text2 += in_descStr.get_Chars(i);
			if (in_descStr.get_Chars(i) == '}')
			{
				list.Add(text2);
				text2 = string.Empty;
			}
		}
		bool flag = false;
		for (int j = 0; j < list.Count; j++)
		{
			flag |= list.get_Item(j).IndexOf("ALL") >= 0;
		}
		for (int k = 0; k < list.Count; k++)
		{
			string text3 = string.Empty;
			if (!flag)
			{
				text3 = parseEffectTextBlock(list.get_Item(k), in_skillLevel);
			}
			if (isIncludeNext)
			{
				string text4 = parseEffectTextBlock(list.get_Item(k), in_skillLevel + 1);
				if (isMax)
				{
					text3 += "[ff8560](Max)[-]";
				}
				else if (!string.IsNullOrEmpty(text4))
				{
					text3 += StringText("SkillNextEffectText", text4);
				}
			}
			text = text.Replace(list.get_Item(k), text3);
		}
		return text.Replace(LINE_SPLIT_CHAR_STRING, "\n");
	}

	private static string parseEffectTextBlock(string in_str, int in_skillLevel)
	{
		int num = -1;
		string empty = string.Empty;
		string result = string.Empty;
		if (string.IsNullOrEmpty(in_str))
		{
			return result;
		}
		if (in_str.IndexOf("#bfl") >= 0)
		{
			num = in_str.IndexOf("#bfl");
			empty = "bfl";
		}
		else if (in_str.IndexOf("#bf") >= 0)
		{
			num = in_str.IndexOf("#bf");
			empty = "bf";
		}
		else if (in_str.IndexOf("#b") >= 0)
		{
			num = in_str.IndexOf("#b");
			empty = "b";
		}
		else
		{
			if (in_str.IndexOf("#m") < 0)
			{
				return result;
			}
			num = in_str.IndexOf("#m");
			empty = "m";
		}
		string text = string.Empty;
		for (int i = num + 1; i < in_str.Length; i++)
		{
			char c = in_str.get_Chars(i);
			if (!(c.ToString() != "#"))
			{
				break;
			}
			text += c;
			if (i == in_str.Length - 1)
			{
				text = string.Empty;
			}
		}
		if (text == string.Empty)
		{
			return result;
		}
		string[] array = text.Split('|');
		if (array == null || array.Length < 2)
		{
			return result;
		}
		string text2 = string.Empty;
		switch (empty)
		{
		case "bfl":
		{
			int result5 = 0;
			int.TryParse(array[0].Replace(empty, string.Empty), out result5);
			int id = result5 + in_skillLevel;
			GameData_Buff data3 = Singleton<DataHub>.Get().GetData<GameData_Buff>(id);
			if (data3 == null)
			{
				return result;
			}
			string in_key2 = array[1];
			text2 = getBuffCsvValueStr(data3, in_key2);
			break;
		}
		case "bf":
		{
			int result4 = 0;
			int.TryParse(array[0].Replace(empty, string.Empty), out result4);
			GameData_Buff data2 = Singleton<DataHub>.Get().GetData<GameData_Buff>(result4);
			if (data2 == null)
			{
				return result;
			}
			string in_key = array[1];
			text2 = getBuffCsvValueStr(data2, in_key);
			break;
		}
		case "b":
		{
			int result6 = 0;
			int.TryParse(array[0].Replace(empty, string.Empty), out result6);
			int id2 = result6 + in_skillLevel;
			GameData_Bullet data4 = Singleton<DataHub>.Get().GetData<GameData_Bullet>(id2);
			if (data4 == null)
			{
				return result;
			}
			string text3 = array[1];
			if (text3 == "attack_factor0" && data4.atkFactor[0] != 0)
			{
				text2 = ((data4.atkType[0] != -1) ? getIntPrecentString(data4.atkFactor[0]) : data4.atkFactor[0].ToString());
			}
			else if (text3 == "attack_factor1" && data4.atkFactor[1] != 0)
			{
				text2 = ((data4.atkType[1] != -1) ? getIntPrecentString(data4.atkFactor[1]) : data4.atkFactor[1].ToString());
			}
			else if (text3 == "hit_qp_inc" && data4.hitQpInc != 0)
			{
				text2 = data4.hitQpInc.ToString();
			}
			break;
		}
		case "m":
		{
			int result2 = 0;
			int.TryParse(array[0].Replace(empty, string.Empty), out result2);
			result2 += in_skillLevel;
			GameData_BulletMech data = Singleton<DataHub>.Get().GetData<GameData_BulletMech>(result2);
			if (data == null)
			{
				return result;
			}
			int.TryParse(data.effectMath, out var result3);
			text2 = getIntPrecentString(result3);
			break;
		}
		}
		if (text2 != string.Empty)
		{
			result = in_str.Replace("#" + text + "#", text2);
			result = result.Replace("{", string.Empty);
			result = result.Replace("}", string.Empty);
		}
		return result;
	}

	private static string getBuffCsvValueStr(GameData_Buff in_buffData, string in_key)
	{
		string result = string.Empty;
		if (in_buffData == null || string.IsNullOrEmpty(in_key))
		{
			return result;
		}
		bool isPercent = false;
		if (in_key.get_Chars(0) == '%')
		{
			in_key = in_key.Substring(1);
			isPercent = true;
		}
		if (in_key == "cycle" && in_buffData.cycle != 0f)
		{
			result = in_buffData.cycle.ToString();
		}
		switch (in_key)
		{
		case "life_time":
			if (in_buffData.life != 0f)
			{
				result = in_buffData.life.ToString();
			}
			break;
		case "type":
			if (in_buffData.type == 0)
			{
				result = Localization.Get("Code_GLMisc_stun");
			}
			else if (in_buffData.type == 4)
			{
				result = Localization.Get("Code_GLMisc_rock");
			}
			else if (in_buffData.type == 5)
			{
				result = Localization.Get("Code_GLMisc_god");
			}
			else if (in_buffData.type == 10)
			{
				result = Localization.Get("Code_GLMisc__normalDamage");
			}
			else if (in_buffData.type == 11)
			{
				result = Localization.Get("Code_GLMisc__lightDamage");
			}
			else if (in_buffData.type == 12)
			{
				result = Localization.Get("Code_GLMisc__darkDamage");
			}
			else if (in_buffData.type == 13)
			{
				result = Localization.Get("Code_GLMisc__waterDamage");
			}
			else if (in_buffData.type == 14)
			{
				result = Localization.Get("Code_GLMisc__poisonDamage");
			}
			else if (in_buffData.type == 31)
			{
				result = Localization.Get("Code_GLMisc_immu");
			}
			break;
		case "int_param0":
			if (in_buffData.type == 16)
			{
				if (in_buffData.intParam[0] == 1)
				{
					result = Localization.Get("UI_Character__attack");
				}
				else if (in_buffData.intParam[0] == 2)
				{
					result = Localization.Get("UI_Character__critical2");
				}
				else if (in_buffData.intParam[0] == 3)
				{
					result = Localization.Get("UI_Character__toughness2");
				}
				else if (in_buffData.intParam[0] == 4)
				{
					result = Localization.Get("UI_Character__dodge2");
				}
				else if (in_buffData.intParam[0] == 5)
				{
					result = Localization.Get("UI_Character__hit2");
				}
				else if (in_buffData.intParam[0] == 6)
				{
					result = Localization.Get("UI_Character__lightRst");
				}
				else if (in_buffData.intParam[0] == 7)
				{
					result = Localization.Get("UI_Character__darkRst");
				}
				else if (in_buffData.intParam[0] == 8)
				{
					result = Localization.Get("UI_Character__waterRst");
				}
			}
			else if (in_buffData.intParam[0] != 0)
			{
				result = GetString(in_buffData.intParam[0]);
			}
			break;
		case "int_param1":
			if (in_buffData.intParam[1] != 0)
			{
				result = GetString(in_buffData.intParam[1]);
			}
			break;
		case "int_param2":
			if (in_buffData.intParam[2] != 0)
			{
				result = GetString(in_buffData.intParam[2]);
			}
			break;
		case "int_param3":
			if (in_buffData.intParam[3] != 0)
			{
				result = GetString(in_buffData.intParam[3]);
			}
			break;
		case "float_param0":
			if (in_buffData.floatParam[0] != 0f)
			{
				result = GetString(in_buffData.floatParam[0]);
			}
			break;
		case "float_param1":
			if (in_buffData.floatParam[1] != 0f)
			{
				result = GetString(in_buffData.floatParam[1]);
			}
			break;
		case "float_param2":
			if (in_buffData.floatParam[2] != 0f)
			{
				result = GetString(in_buffData.floatParam[2]);
			}
			break;
		case "float_param3":
			if (in_buffData.floatParam[3] != 0f)
			{
				result = GetString(in_buffData.floatParam[3]);
			}
			break;
		}
		return result;
		string GetString(float val)
		{
			val = Math.Abs(val);
			if (isPercent)
			{
				return getIntPrecentString((int)val);
			}
			return val.ToString();
		}
	}

	private static string getIntPrecentString(int in_int)
	{
		_strBuilder.Remove(0, _strBuilder.Length);
		int num = in_int - in_int / 10 * 10;
		int num2 = in_int / 10;
		int num3 = num2 - num2 / 10 * 10;
		_strBuilder.Append(in_int / 100);
		if (num3 > 0 || num > 0)
		{
			_strBuilder.Append(".");
			_strBuilder.Append(num3);
		}
		if (num > 0)
		{
			_strBuilder.Append(num);
		}
		_strBuilder.Append("%");
		return _strBuilder.ToString();
	}

	public static string[] GetSuitGroupEffectText(GameData_EquipSuitGroup groupData)
	{
		string[] array = new string[GlobalConfig.SUIT_GROUP_MAX];
		if (groupData != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			if (groupData.type == 1)
			{
				string[] array2 = groupData.trait[0].Split('|');
				for (int i = 0; i < array2.Length; i++)
				{
					if (!string.IsNullOrEmpty(array2[i]))
					{
						string[] array3 = array2[i].Split(';');
						stringBuilder.Append(GetAttributeKeyText(Convert.ToInt32(array3[0])));
						stringBuilder.Append(GetAttributeValueText(Convert.ToInt32(array3[0]), Convert.ToInt32(array3[1])));
					}
				}
				array[0] = stringBuilder.ToString();
				array[1] = groupData.desc;
			}
			else
			{
				array[0] = groupData.desc;
			}
		}
		return array;
	}

	public static int GetMySkillOwnerCharacterId(int in_skillId)
	{
		int result = -1;
		if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection.Length; i++)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i];
				if (buddy == null || buddy.Characters == null)
				{
					continue;
				}
				for (int j = 0; j < buddy.Characters.Length; j++)
				{
					Character character = buddy.Characters[j];
					if (!(character != null) || character.SkillSystem == null || character.SkillSystem.Selected == null)
					{
						continue;
					}
					for (int k = 0; k < character.SkillSystem.Selected.Length; k++)
					{
						Skill skill = character.SkillSystem.Selected[k];
						if (skill != null && skill.Data != null && skill.Data.ID == in_skillId && character.Data != null)
						{
							return character.Data.ID;
						}
					}
				}
			}
		}
		return result;
	}

	public static int GetIdAddByLevelSource(string str, DCombater combater = null, Skill skill = null)
	{
		if (str.IsNullOrEmpty())
		{
			return 0;
		}
		List<int> param = str.ParseIntFromStr_cache(';');
		switch (param.get_Item(0))
		{
		case 1:
			TryGetSkillByCombater();
			if (skill != null)
			{
				return skill.RawLevel;
			}
			break;
		case 2:
			if (param.Count > 1)
			{
				int in_pluginId = param.get_Item(1);
				return Singleton<RogueManager>.Get().GetPluginLevel(in_pluginId);
			}
			break;
		case 3:
			TryGetSkillByCombater();
			if (skill != null)
			{
				return skill.BindEquipAwakeLevel + 1;
			}
			break;
		case 4:
			if (combater?.BindChar?.OwnerBuddy != null)
			{
				return Mathf.Max(combater.BindChar.OwnerBuddy.AwakenStageLv, 0);
			}
			break;
		}
		return 0;
		void TryGetSkillByCombater()
		{
			if (skill == null && param.Count == 2)
			{
				int skillId = param.get_Item(1);
				skill = combater?.GetSkill(skillId);
			}
		}
	}

	public static string StripOutColorString(string in_str)
	{
		if (string.IsNullOrEmpty(in_str))
		{
			return string.Empty;
		}
		string text = in_str.Replace("[-]", string.Empty);
		string text2 = text;
		List<string> list = new List<string>();
		int startIndex = 0;
		for (int num = text.IndexOf("[", startIndex); num >= 0; num = ((startIndex >= text.Length) ? (-1) : text.IndexOf("[", startIndex)))
		{
			startIndex = num + "[".Length;
			int num2 = -1;
			if (startIndex + 8 < text.Length && text.get_Chars(startIndex + 8) == ']')
			{
				num2 = 8;
			}
			else if (startIndex + 6 < text.Length && text.get_Chars(startIndex + 6) == ']')
			{
				num2 = 6;
			}
			if (num2 > 0)
			{
				bool flag = true;
				string text3 = string.Empty;
				for (int i = startIndex; i < startIndex + num2; i++)
				{
					if (('0' <= text.get_Chars(i) && text.get_Chars(i) <= '9') || ('a' <= text.get_Chars(i) && text.get_Chars(i) <= 'f') || ('A' <= text.get_Chars(i) && text.get_Chars(i) <= 'F'))
					{
						text3 += text.get_Chars(i);
						continue;
					}
					flag = false;
					break;
				}
				if (flag && !list.Contains(text3))
				{
					list.Add(text3);
				}
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			text2 = text2.Replace("[" + list.get_Item(j) + "]", string.Empty);
		}
		return text2;
	}

	public static Color Color(string colorCode)
	{
		if (!colorCode.StartsWith("#"))
		{
			colorCode = "#" + colorCode;
		}
		Color color = CommonColor.C_FFFFFF;
		ColorUtility.TryParseHtmlString(colorCode, out color);
		return color;
	}

	public static Color Color(int in_r, int in_g, int in_b)
	{
		return new Color((float)in_r / 255f, (float)in_g / 255f, (float)in_b / 255f);
	}

	public static Color Color(int in_r, int in_g, int in_b, int in_alpha)
	{
		return new Color((float)in_r / 255f, (float)in_g / 255f, (float)in_b / 255f, (float)in_alpha / 255f);
	}

	public static Color GetColorByConfig(string key)
	{
		Color color = UnityEngine.Color.white;
		string str = GlobalConfig.GetStr(key);
		if (str != string.Empty)
		{
			ColorUtility.TryParseHtmlString(str, out color);
		}
		return color;
	}

	public static int ParseStringToInt(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			return Convert.ToInt32(str);
		}
		return 0;
	}

	public static string GetAttributeKeyText(int in_attrKey)
	{
		CharacterAttribKey characterAttribKey = (CharacterAttribKey)in_attrKey;
		return Localization.Get(GlobalConfig.UI_ATTRIBUTE_PREFIX + characterAttribKey);
	}

	public static string GetAttributeValueText(int in_attrKey, int in_value)
	{
		string empty = string.Empty;
		switch (in_attrKey)
		{
		case 0:
		case 1:
		case 2:
		case 3:
			return in_value.ToString();
		case 36:
			return (in_value / 100).ToString();
		default:
			return ((float)in_value / 100f).ToString("f1") + "%";
		}
	}

	public static string Get10kPercentValueText(int in_value)
	{
		return ((float)in_value / 100f).ToString("f1") + "%";
	}

	public static string GetSkillAttributeKeyDesc(SkillAttribKey in_skillAttributeKey, int in_value)
	{
		string text = string.Empty;
		string text2 = "";
		if (in_value > 0)
		{
			text2 = "+";
		}
		switch (in_skillAttributeKey)
		{
		case SkillAttribKey.LevelAdd:
			text = text + " " + string.Format(Localization.Get("Code_GLMisc__skillAttriDescLevel"), text2 + in_value);
			break;
		case SkillAttribKey.CD:
			text = text + " " + string.Format(Localization.Get("Code_GLMisc__skillAttriDescCD"), text2 + (float)in_value / 1000f);
			break;
		case SkillAttribKey.RP:
			text = text + " " + string.Format(Localization.Get("Code_GLMisc__skillAttriDescRP"), text2 + in_value);
			break;
		}
		return text;
	}

	public static string GetLevelStarDesc(GameData_DungeonStar in_data)
	{
		string result = string.Empty;
		if (in_data != null)
		{
			if (in_data.type == 1)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType1"), in_data.parameter);
			}
			else if (in_data.type == 2)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType2"), in_data.parameter);
			}
			else if (in_data.type == 3)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType3"), in_data.parameter);
			}
			else if (in_data.type == 4)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType4"), in_data.parameter);
			}
			else if (in_data.type == 5)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType5"), in_data.parameter);
			}
			else if (in_data.type == 6)
			{
				string format = Localization.Get("Code_GLMisc__levelStarType6");
				EnumDungeonRank parameter = (EnumDungeonRank)in_data.parameter;
				result = string.Format(format, parameter.ToString());
			}
			else if (in_data.type == 7)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType7"), in_data.parameter, in_data.time);
			}
			else if (in_data.type == 8)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType8"), in_data.parameter);
			}
			else if (in_data.type == 9)
			{
				string arg = string.Empty;
				GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(in_data.parameter);
				if (data != null)
				{
					GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(data.ID);
					if (data2 != null)
					{
						arg = data2.nameSub;
					}
				}
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType9"), arg);
			}
			else if (in_data.type == 10)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType10"), in_data.parameter);
			}
			else if (in_data.type == 12)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType12"), in_data.parameter);
			}
			else if (in_data.type == 13)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType13"), in_data.parameter);
			}
			else if (in_data.type == 14)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType14"), in_data.parameter, in_data.time);
			}
			else if (in_data.type == 15)
			{
				string arg2 = string.Empty;
				GameData_Character data3 = Singleton<DataHub>.Get().GetData<GameData_Character>(in_data.parameter);
				if (data3 != null)
				{
					arg2 = data3.name;
				}
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType15"), arg2);
			}
			else if (in_data.type == 16)
			{
				result = string.Format(Localization.Get("Code_GLMisc__levelStarType16"), in_data.parameter);
			}
		}
		return result;
	}

	public static int GetUnityRandom(int in_v1, int in_v2)
	{
		int num = Mathf.Min(in_v1, in_v2);
		int result = num;
		if (in_v1 != in_v2)
		{
			int num2 = Mathf.Max(in_v1, in_v2);
			result = UnityEngine.Random.Range(num, num2 + 1);
		}
		return result;
	}

	public static bool IsTimeIntervalOk_careAboutKey(string in_key, float in_intervalSec = 1f)
	{
		if (!_dictInterval.ContainsKey(in_key))
		{
			_dictInterval.Add(in_key, Time.realtimeSinceStartup);
			return true;
		}
		if (Time.realtimeSinceStartup - _dictInterval.get_Item(in_key) > in_intervalSec)
		{
			_dictInterval.set_Item(in_key, Time.realtimeSinceStartup);
			return true;
		}
		return false;
	}

	public static string GetAwakenName(int in_awakenLv)
	{
		return in_awakenLv switch
		{
			1 => "A", 
			2 => "S", 
			3 => "SR", 
			4 => "UR", 
			_ => "ER", 
		};
	}

	public static string NumberToLetter(int num)
	{
		if (num >= 0 && num < LETTER_ARRAY.Length)
		{
			return LETTER_ARRAY[num];
		}
		return string.Empty;
	}

	public static int GetValue(this CharacterAttribute in_ca, CharacterAttribKey key)
	{
		int result = 0;
		if (in_ca != null)
		{
			result = in_ca.Get(key);
		}
		return result;
	}

	public static Sprite GetPortraitSprite(string in_spriteName)
	{
		string path = "UI/texture/EnemyPortrait/" + in_spriteName;
		return Singleton<AssetsManager>.Get().Load<Sprite>(path);
	}

	public static void SetLocalX(Transform mo_trans, float in_x)
	{
		if (!(mo_trans == null))
		{
			mo_trans.localPosition = new Vector3(in_x, mo_trans.localPosition.y, mo_trans.localPosition.z);
		}
	}

	public static void SetLocalY(Transform mo_trans, float in_y)
	{
		if (!(mo_trans == null))
		{
			mo_trans.localPosition = new Vector3(mo_trans.localPosition.x, in_y, mo_trans.localPosition.z);
		}
	}

	public static void SetLocalZ(Transform mo_trans, float in_z)
	{
		if (!(mo_trans == null))
		{
			mo_trans.localPosition = new Vector3(mo_trans.localPosition.x, mo_trans.localPosition.y, in_z);
		}
	}

	public static void SetLocalXY(Transform mo_trans, float in_x, float in_y)
	{
		if (!(mo_trans == null))
		{
			mo_trans.localPosition = new Vector3(in_x, in_y, mo_trans.localPosition.z);
		}
	}

	public static void SetLocalXZ(Transform mo_trans, float in_x, float in_z)
	{
		if (!(mo_trans == null))
		{
			mo_trans.localPosition = new Vector3(in_x, mo_trans.localPosition.y, in_z);
		}
	}

	public static Color LerpColor(Color in_from, Color in_to, float in_ratio)
	{
		float t = Mathf.Clamp01(in_ratio);
		return new Color(Mathf.Lerp(in_from.r, in_to.r, t), Mathf.Lerp(in_from.g, in_to.g, t), Mathf.Lerp(in_from.b, in_to.b, t), Mathf.Lerp(in_from.a, in_to.a, t));
	}

	public static Vector3 LerpVector3(Vector3 in_from, Vector3 in_to, float in_ratio)
	{
		float t = Mathf.Clamp01(in_ratio);
		return new Vector3(Mathf.Lerp(in_from.x, in_to.x, t), Mathf.Lerp(in_from.y, in_to.y, t), Mathf.Lerp(in_from.z, in_to.z, t));
	}

	public static string GetClearanceText(int in_clearanceLevel)
	{
		string empty = string.Empty;
		if (in_clearanceLevel < 0)
		{
			return Localization.Get("UI_TaleStory_v2__las");
		}
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(in_clearanceLevel);
		if (data != null)
		{
			return data.name;
		}
		return Localization.Get("UI_TaleStory_v2__las");
	}

	public static bool CheckTwoCollisionIntersection(Collider col1, Collider col2)
	{
		if (col1 != null && col2 != null)
		{
			return col1.bounds.Intersects(col2.bounds);
		}
		return false;
	}

	public static Vector2 GetUIRootSize()
	{
		float num = GUIRoot.BASE_PIXEL_Y / (float)Screen.height;
		float num2 = GUIRoot.BASE_PIXEL_X / (float)Screen.width;
		if (num >= num2)
		{
			return new Vector2(num * (float)Screen.width, GUIRoot.BASE_PIXEL_X);
		}
		return new Vector2(GUIRoot.BASE_PIXEL_Y, num2 * (float)Screen.height);
	}

	public static string GetRareText(CSV_GachaItem in_item)
	{
		if (in_item == null)
		{
			return "-";
		}
		if (in_item.itemType == 14 || in_item.itemType == 33)
		{
			return Localization.Get("Code_UI_Buddy_rare" + in_item.itemRare);
		}
		return Localization.Get("Code_UI_GachaItem_rare" + in_item.itemRare);
	}

	public static string GetLevelDiffText(int in_diff)
	{
		return Localization.Get("Code_UI_GVE__levelDiff" + in_diff);
	}

	public static List<List<int>> GetIntegralRewardList(string in_str)
	{
		List<List<int>> list = new List<List<int>>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		in_str = in_str.Substring(1, in_str.Length - 2);
		string[] array = in_str.Split(new string[1] { "},{" }, StringSplitOptions.None);
		if (array.Length == 1)
		{
			Parser.ParseJsonStr(array[0], dictionary);
			list.Add(GetIntegralRewardItem(dictionary));
		}
		else if (array.Length > 1)
		{
			array[0] = array[0] + "}";
			for (int i = 1; i < array.Length; i++)
			{
				array[i] = "{" + array[i];
			}
			for (int j = 0; j < array.Length; j++)
			{
				dictionary.Clear();
				Parser.ParseJsonStr(array[j], dictionary);
				list.Add(GetIntegralRewardItem(dictionary));
			}
		}
		return list;
	}

	public static List<int> GetIntegralRewardItem(Dictionary<string, int> in_dicItem)
	{
		List<int> list = new List<int>();
		if (in_dicItem.ContainsKey("type") && in_dicItem.ContainsKey("item_id") && in_dicItem.ContainsKey("item_num") && in_dicItem.ContainsKey("star") && in_dicItem.ContainsKey("level"))
		{
			list.Add(in_dicItem.get_Item("type"));
			list.Add(in_dicItem.get_Item("item_id"));
			list.Add(in_dicItem.get_Item("item_num"));
			list.Add(in_dicItem.get_Item("star"));
			list.Add(in_dicItem.get_Item("level"));
			return list;
		}
		return null;
	}

	public static Color GetRewardTypeColor(int in_type)
	{
		Color result = UnityEngine.Color.white;
		switch (in_type)
		{
		case 1:
			result = new Color(0f, 162f, 255f, 255f);
			break;
		case 2:
			result = new Color(182f, 78f, 255f, 255f);
			break;
		case 3:
			result = new Color(255f, 150f, 0f, 255f);
			break;
		}
		return result;
	}

	public static Player CreatePlayer(int in_userId, Proto_Buddy_getUserData_userData in_userData)
	{
		if (in_userData == null)
		{
			return null;
		}
		Player player = new Player();
		player.UserID = in_userId;
		player.ProtoParse_Buddy_getUserData(539, in_userData, null);
		return player;
	}

	public static List<FrameInfo> GetFrameInfos(RepeatedField<FrameChunk> frameChunks, long stepTimestamp)
	{
		int num = 0;
		List<FrameInfo> list = new List<FrameInfo>();
		List<FrameInfo> list2 = new List<FrameInfo>();
		for (int i = 0; i < frameChunks.Count; i++)
		{
			FrameChunk frameChunk = frameChunks.get_Item(i);
			for (int j = 0; j < frameChunk.Chunks.Count; j++)
			{
				FrameInfo item = frameChunk.Chunks.get_Item(j);
				list2.Add(item);
			}
		}
		uint frameId = list2.get_Item(list2.Count - 1).FrameId;
		for (uint num2 = 1u; num2 <= frameId; num2++)
		{
			FrameInfo frameInfo = null;
			if (num2 == list2.get_Item(num).FrameId)
			{
				if (num < list2.Count)
				{
					frameInfo = list2.get_Item(num);
					frameInfo.FrameTime = (num2 - 1) * stepTimestamp;
					num++;
				}
			}
			else
			{
				frameInfo = new FrameInfo();
				frameInfo.FrameId = num2;
				frameInfo.FrameTime = (num2 - 1) * stepTimestamp;
			}
			list.Add(frameInfo);
		}
		return list;
	}

	public static string GetModelPostfix(Enum_modelResPostFix fix)
	{
		return string.Empty;
	}

	public static int GetMyBuddyLevel(int in_buddyId)
	{
		int result = 0;
		if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			for (int i = 0; i < collection.Length; i++)
			{
				if (collection[i].ID == in_buddyId)
				{
					return collection[i].Level;
				}
			}
		}
		return result;
	}

	public static string DealItemNum(int inNum)
	{
		if (inNum >= 100000000)
		{
			return inNum / 1000000 + "m";
		}
		if (inNum < 1000000)
		{
			return inNum.ToString();
		}
		return inNum / 1000 + "k";
	}

	public static bool TryParseAttributeValue(string attributeText, out List<VecInt2> attrs)
	{
		bool flag = false;
		attrs = null;
		if (string.IsNullOrEmpty(attributeText))
		{
			return flag;
		}
		string[] array = attributeText.Split('|');
		if (array.Length == 0)
		{
			return flag;
		}
		attrs = new List<VecInt2>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			int result = 0;
			if (array2.Length >= 1)
			{
				int.TryParse(array2[0], out result);
			}
			int result2 = 0;
			if (array2.Length >= 2)
			{
				int.TryParse(array2[1], out result2);
			}
			if (result != 0 && result2 != 0)
			{
				attrs.Add(new VecInt2(result, result2));
				if (!flag)
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	public static Color GetGachaRarityColor(int rarity)
	{
		Color result = Color(35, 180, 255);
		switch (rarity)
		{
		case 3:
			result = Color(255, 158, 2);
			break;
		case 4:
			result = Color(145, 27, 255);
			break;
		case 5:
			result = Color(35, 180, 255);
			break;
		}
		return result;
	}

	public static Color GetItemRarityColor(int rarity, int type)
	{
		Color color = default;
		color = type switch
		{
			0 => new Color(196f / 255f, 196f / 255f, 196f / 255f), 
			1 => new Color(174f / 255f, 174f / 255f, 174f / 255f), 
			_ => new Color(90f / 255f, 90f / 255f, 90f / 255f), 
		};
		switch (rarity)
		{
		case 2:
			color = type switch
			{
				0 => new Color(114f / 255f, 216f / 255f, 109f / 255f), 
				1 => new Color(81f / 255f, 207f / 255f, 75f / 255f), 
				_ => new Color(29f / 255f, 121f / 255f, 67f / 255f), 
			};
			break;
		case 3:
			color = type switch
			{
				0 => new Color(103f / 255f, 189f / 255f, 1f), 
				1 => new Color(93f / 255f, 184f / 255f, 1f), 
				_ => new Color(35f / 255f, 59f / 255f, 146f / 255f), 
			};
			break;
		case 4:
			color = type switch
			{
				0 => new Color(175f / 255f, 131f / 255f, 245f / 255f), 
				1 => new Color(171f / 255f, 125f / 255f, 244f / 255f), 
				_ => new Color(108f / 255f, 53f / 255f, 200f / 255f), 
			};
			break;
		case 5:
			color = type switch
			{
				0 => new Color(1f, 172f / 255f, 83f / 255f), 
				1 => new Color(1f, 159f / 255f, 57f / 255f), 
				_ => new Color(150f / 255f, 86f / 255f, 18f / 255f), 
			};
			break;
		}
		return color;
	}

	public static string ConvertToPercent(int number, string format = "#0.00")
	{
		return ((float)number / 100f).ToString(format) + "%";
	}

	public static List<VecInt2> ParseConsumItemList(string consumText)
	{
		List<VecInt2> list = new List<VecInt2>();
		string[] array = consumText.Split('|');
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(';');
				if (array2 != null && array2[0] != string.Empty)
				{
					list.Add(new VecInt2(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1])));
				}
			}
		}
		return list;
	}

	public static List<VecStrInt> GetAttributeDiff(CharacterAttribute ca1, CharacterAttribute ca2)
	{
		return new List<VecStrInt>();
	}

	public static int GetEquipModel(int cItemId, int level, int awake)
	{
		int result = 0;
		GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(cItemId);
		if (equipDataOfItemCsvId != null)
		{
			int equipMaxLevel = DataMisc.GetEquipMaxLevel(cItemId);
			int equipMaxAwake = DataMisc.GetEquipMaxAwake(cItemId);
			if (awake >= equipMaxAwake)
			{
				result = equipDataOfItemCsvId.model4;
			}
			else if (awake > 0)
			{
				result = equipDataOfItemCsvId.model3;
			}
			else
			{
				result = ((level < equipMaxLevel) ? equipDataOfItemCsvId.model1 : equipDataOfItemCsvId.model2);
			}
		}
		return result;
	}

	public static bool AlmostSame(this Vector3 in_v1, Vector3 in_v2)
	{
		if (in_v1.x.AlmostSame(in_v2.x) && in_v1.y.AlmostSame(in_v2.y))
		{
			return in_v1.z.AlmostSame(in_v2.z);
		}
		return false;
	}

	public static bool AlmostSame(this Vector2 in_v1, Vector2 in_v2)
	{
		if (in_v1.x.AlmostSame(in_v2.x))
		{
			return in_v1.y.AlmostSame(in_v2.y);
		}
		return false;
	}

	public static bool AlmostSame(this float in_v1, float in_v2)
	{
		return Mathf.Abs(in_v1 - in_v2) < float.Epsilon;
	}

	public static bool AlmostZero(this float in_v1)
	{
		return Mathf.Abs(in_v1) < float.Epsilon;
	}

	public static List<VecStr2> GetAttributeDescList(List<VecInt2> attr)
	{
		List<VecStr2> list = new List<VecStr2>();
		if (attr == null)
		{
			return list;
		}
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_UP_LEVEL).Split('|');
		int num = 0;
		for (int i = 0; i < attr.Count; i++)
		{
			if (attr.get_Item(i).x != 0)
			{
				VecStr2 zero = VecStr2.zero;
				zero.x = GetAttributeTitle(attr.get_Item(i).x);
				if (attr.get_Item(i).y > 0)
				{
					zero.y = GetAttributeValueText(attr.get_Item(i).x, attr.get_Item(i).y);
				}
				else if (num < array.Length)
				{
					zero.y = string.Format(Localization.Get("UI_UnLockLevel"), Convert.ToInt32(array[num]));
				}
				num++;
				list.Add(zero);
			}
		}
		return list;
	}

	public static string GetLockSuitEntryText(int stageIndex)
	{
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_UP_LEVEL).Split('|');
		if (stageIndex < array.Length)
		{
			return string.Format(Localization.Get("UI_UnLockLevel"), Convert.ToInt32(array[stageIndex]));
		}
		return string.Empty;
	}

	public static string GetStaminaText(int current, int max)
	{
		return string.Format(Localization.Get("UI_StaminaText"), current, max);
	}

	public static string GetCoinText(int num)
	{
		return $"{num:N0}";
	}

	public static string GetPercentText(float ratio, int digit = 0)
	{
		float num = ratio * 100f;
		return string.Format("{0:F" + digit + "}%", num);
	}

	public static string GetWeekText(DayOfWeek week)
	{
		return Localization.Get("UI_" + week);
	}

	public static string GetDateText(EMonth month, int day)
	{
		return string.Format(Localization.Get("UI_" + month), day);
	}

	public static string GetSuitGroupTypeText(SuitGroupType type)
	{
		string result = string.Empty;
		switch (type)
		{
		case SuitGroupType.LifeBonus:
			result = Localization.Get("UI_LifeBonus");
			break;
		case SuitGroupType.AttackBonus:
			result = Localization.Get("UI_AttackBonus");
			break;
		}
		return result;
	}

	public static string GetTeamAdjustText(TeamAdjustCmd cmd)
	{
		string result = string.Empty;
		switch (cmd)
		{
		case TeamAdjustCmd.Join:
			result = Localization.Get("UI_JoinTeam");
			break;
		case TeamAdjustCmd.Leave:
			result = Localization.Get("UI_LeaveTeam");
			break;
		case TeamAdjustCmd.Replace:
			result = Localization.Get("UI_Replace");
			break;
		}
		return result;
	}

	public static T[] MergeArray<T>(T[] arr1, T[] arr2) where T : class
	{
		T[] array = new T[(arr1?.Length ?? 0) + (arr2?.Length ?? 0)];
		if (arr1 != null)
		{
			arr1.CopyTo(array, 0);
			arr2?.CopyTo(array, arr1.Length);
		}
		else
		{
			arr2?.CopyTo(array, 0);
		}
		return array;
	}

	public static void QuitGame()
	{
		Application.Quit();
	}

	public static float ToFloat10000(this int in_int)
	{
		return (float)in_int / 10000f;
	}

	public static float ToFloat10000(this float in_float)
	{
		return in_float / 10000f;
	}

	public static int ToInt(this string in_str)
	{
		if (!string.IsNullOrEmpty(in_str))
		{
			int.TryParse(in_str, out var result);
			return result;
		}
		return 0;
	}

	public static long ToLong(this string in_str)
	{
		if (!string.IsNullOrEmpty(in_str))
		{
			long.TryParse(in_str, out var result);
			return result;
		}
		return 0L;
	}

	public static float ToFloat(this string in_str)
	{
		if (!string.IsNullOrEmpty(in_str))
		{
			float.TryParse(in_str, out var result);
			return result;
		}
		return 0f;
	}

	public static bool ToBool(this string in_str)
	{
		if (!string.IsNullOrEmpty(in_str))
		{
			bool.TryParse(in_str, out var result);
			return result;
		}
		return false;
	}

	public static T Between<T>(this T x, T min, T max) where T : IComparable
	{
		if (x.CompareTo(min) < 0)
		{
			x = min;
		}
		else if (x.CompareTo(max) > 0)
		{
			x = max;
		}
		return x;
	}

	public static int Multi(this int x, float mul)
	{
		return (int)((float)x * mul);
	}

	public static long Multi(this long x, float mul)
	{
		return (long)((float)x * mul);
	}

	public static string GetVersion()
	{
		return Application.version;
	}

	public static string[] ParseCsvContent(string content, char splitChar = '|')
	{
		if (content == null)
		{
			Debug.LogError("传入content为空");
		}
		return content.Split(splitChar);
	}

	public static Texture GetNaniUIScreenShotTexture(int blurLevel = 2, Camera camera = null)
	{
		Texture texture = null;
		if (camera == null || !MonoSingleton<RenderMgr>.Valid())
		{
			return null;
		}
		VecInt2 vecInt = new VecInt2((int)GUIRoot.BASE_PIXEL_X, (int)GUIRoot.BASE_PIXEL_Y);
		if (MonoSingleton<UIMgr>.Valid())
		{
			vecInt = MonoSingleton<UIMgr>.Get().GetScreenSize();
		}
		int x = vecInt.x;
		int y = vecInt.y;
		RenderTexture rt = MonoSingleton<RenderMgr>.Get().CreateRenderTexture("Nani_UI_Blur", x, y, hdr: false);
		texture = rt;
		Snapshot(rt, () =>
		{
		}, () =>
		{
			if (blurLevel != 0)
			{
				new BlurFilter(blurLevel, downsample: true).BlurTexture(rt, 1f);
			}
		}, camera);
		return texture;
	}

	public static int GetChineseStringLength(string inText)
	{
		int num = 0;
		char[] array = inText.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] >= '一' && array[i] <= '龻')
			{
				num++;
			}
		}
		return num;
	}

	public static string GetVeryLegalString(string inText)
	{
		string result = "";
		if (!inText.IsNullOrEmpty())
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < inText.Length; i++)
			{
				char c = inText.get_Chars(i);
				if (('一' <= c && c <= '龻') || ('0' <= c && c <= '9') || ('a' <= c && c <= 'z') || ('A' <= c && c <= 'Z') || c == '_' || c == '-')
				{
					stringBuilder.Append(c);
				}
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	public static bool IsTwoCharacterHostile(Character in_char1, Character in_char2, bool in_neutralAsHostile)
	{
		if (in_char1 == null || in_char2 == null)
		{
			return false;
		}
		if (in_char1.Trait.Check(TagEnum.CampRed) && in_char2.Trait.Check(TagEnum.CampBlue))
		{
			return true;
		}
		if (in_char1.Trait.Check(TagEnum.CampBlue) && in_char2.Trait.Check(TagEnum.CampRed))
		{
			return true;
		}
		if (in_neutralAsHostile && (in_char1.Trait.Check(TagEnum.CampRed) || in_char1.Trait.Check(TagEnum.CampBlue)) && in_char2.Trait.Check(TagEnum.CampNeutral))
		{
			return true;
		}
		if (in_neutralAsHostile && (in_char2.Trait.Check(TagEnum.CampRed) || in_char2.Trait.Check(TagEnum.CampBlue)) && in_char1.Trait.Check(TagEnum.CampNeutral))
		{
			return true;
		}
		return false;
	}

	public static bool IsBulletIsRageBall(int in_bulletId)
	{
		for (int i = 0; i < GlobalConfig.RageBallId.Count; i++)
		{
			if (GlobalConfig.RageBallId.get_Item(i) == in_bulletId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool LineSpliteContain_and(this string str, string in_key, char in_keySplite = ';', char str_split = '|')
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(in_key))
		{
			CacheStringKey key = new CacheStringKey(str, in_key, in_keySplite, str_split);
			if (_dictCacheLineSpliteContain_and.ContainsKey(key))
			{
				return _dictCacheLineSpliteContain_and.get_Item(key);
			}
			string[] array = in_key.Split(in_keySplite);
			if (array.Length != 0)
			{
				flag = true;
				string[] src = str.Split(str_split);
				for (int i = 0; i < array.Length; i++)
				{
					if (!src.ArrayContains(array[i]))
					{
						flag = false;
						break;
					}
				}
			}
			_dictCacheLineSpliteContain_and.Add(key, flag);
		}
		return flag;
	}

	public static bool LineSpliteContain_or(this string str, string in_key, char in_keySplite = ';', char str_split = '|')
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(in_key))
		{
			CacheStringKey key = new CacheStringKey(str, in_key, in_keySplite, str_split);
			if (_dictCacheLineSpliteContain_or.ContainsKey(key))
			{
				return _dictCacheLineSpliteContain_or.get_Item(key);
			}
			string[] array = in_key.Split(in_keySplite);
			if (array.Length != 0)
			{
				string[] src = str.Split(str_split);
				for (int i = 0; i < array.Length; i++)
				{
					if (src.ArrayContains(array[i]))
					{
						flag = true;
						break;
					}
				}
			}
			_dictCacheLineSpliteContain_or.Add(key, flag);
		}
		return flag;
	}

	public static int GetBulletParamAfterCombaterBuffEffect(DCombater in_dc, BulletParam in_key, int in_oriValue, string in_bulletAlias, string in_skillAlias = "")
	{
		int result = in_oriValue;
		if (in_key == BulletParam.elementEndureValue && in_oriValue == 0)
		{
			return result;
		}
		if (in_dc != null)
		{
			_tempGetBulletParamAfterCombaterBuffEffect.Clear();
			in_dc.GetBuffOfType(53, _tempGetBulletParamAfterCombaterBuffEffect);
			if (_tempGetBulletParamAfterCombaterBuffEffect.Count > 0)
			{
				Vector2Int zero = Vector2Int.zero;
				for (int i = 0; i < _tempGetBulletParamAfterCombaterBuffEffect.Count; i++)
				{
					if (_tempGetBulletParamAfterCombaterBuffEffect.get_Item(i) is DCombatBuffBulletParamChangeByBulletAlias dCombatBuffBulletParamChangeByBulletAlias)
					{
						zero += dCombatBuffBulletParamChangeByBulletAlias.GetParamChange(in_bulletAlias, in_key, in_skillAlias);
					}
				}
				int num = zero.x + (int)((float)in_oriValue * zero.y.ToFloat10000());
				result = in_oriValue + num;
			}
			_tempGetBulletParamAfterCombaterBuffEffect.Clear();
		}
		return result;
	}

	public static Vector3 GetSignedAngle(Vector3 in_angle)
	{
		return new Vector3((in_angle.x <= 180f) ? in_angle.x : (in_angle.x - 360f), (in_angle.y <= 180f) ? in_angle.y : (in_angle.y - 360f), (in_angle.z <= 180f) ? in_angle.z : (in_angle.z - 360f));
	}

	public static bool IsTwoCombaterOverlap(DCombater in_dc1, DCombater in_dc2, Vector3? in_dc1Pos)
	{
		if (in_dc1 == in_dc2 || in_dc1 == null || in_dc1.BindChar == null || in_dc1.BindChar.ActiveModel == null || in_dc1.BindChar.ActiveModel.CC == null || in_dc2 == null || in_dc2.BindChar == null || in_dc2.BindChar.ActiveModel == null || in_dc2.BindChar.ActiveModel.CC == null)
		{
			return false;
		}
		Vector3 a = in_dc1.BindChar.Position;
		if (in_dc1Pos.HasValue)
		{
			a = in_dc1Pos.Value;
		}
		float num = Vector3.Distance(a, in_dc2.BindChar.Position);
		float num2 = in_dc1.BindChar.ActiveModel.CC.radius + in_dc2.BindChar.ActiveModel.CC.radius;
		return num < num2;
	}

	public static bool IsCombatInMovieSHow()
	{
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null && !MonoSingleton<GameMain>.Get().MainCamera.gameObject.activeInHierarchy)
		{
			return true;
		}
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null && MonoSingleton<WorldCameraCradle>.Valid() && MonoSingleton<GameMain>.Get().MainCamera.transform.parent != MonoSingleton<WorldCameraCradle>.Get().CameraCradle)
		{
			return true;
		}
		return false;
	}

	public static void EditorError(string in_content)
	{
	}

	public static int GetLevelOfSkillAction(DCombater in_dc, int in_actionId)
	{
		if (in_dc != null && in_dc.BindChar != null)
		{
			SkillAction skillAction = in_dc.BindChar.SkillSystem.GetSkillAction(in_actionId);
			if (skillAction != null && skillAction.Owner != null)
			{
				return skillAction.Owner.RawLevelWithAwake;
			}
		}
		return 0;
	}

	public static Transform FindChildOfName(this Transform in_trans, string in_childName, bool in_includeInactive = true)
	{
		if (in_trans != null && !in_childName.IsNullOrEmpty())
		{
			Transform[] componentsInChildren = in_trans.GetComponentsInChildren<Transform>(in_includeInactive);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject.name == in_childName)
				{
					return componentsInChildren[i];
				}
			}
		}
		return null;
	}

	public static string GetDungeonGainDesc(GameData_Buff buff)
	{
		string result = string.Empty;
		if (buff != null)
		{
			if (buff.type == 16)
			{
				result = GetAttrChangeDesc(buff);
			}
			else
			{
				result = ((buff.intParam[0] != 0) ? string.Format(Localization.Get("UI_DungeonGain_Buff" + buff.type), buff.intParam[0]) : string.Format(Localization.Get("UI_DungeonGain_Buff" + buff.type), buff.floatParam[0] / 100f + "%"));
			}
		}
		return result;
	}

	public static bool IsBuffIdElement(int in_id)
	{
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(in_id);
		if (data == null)
		{
			return false;
		}
		return IsBuffAliasElement(data.buffAlias);
	}

	public static bool IsBuffAliasElement(string in_alias)
	{
		return in_alias.LineSpliteContain_or(_ELEMENT_REACTION_ALIAS);
	}

	public static string GetAttrChangeDesc(GameData_Buff buff)
	{
		string result = string.Empty;
		if (buff != null && buff.type == 16)
		{
			CharacterAttribKey characterAttribKey = (CharacterAttribKey)buff.intParam[0];
			result = ((buff.intParam[1] != 0) ? string.Format(Localization.Get("UI_DungeonGain_AttrChange"), Localization.Get("UI_Attr_" + characterAttribKey), buff.intParam[1]) : string.Format(Localization.Get("UI_DungeonGain_AttrChange"), Localization.Get("UI_Attr_" + characterAttribKey), buff.floatParam[0] / 100f + "%"));
		}
		return result;
	}

	public static Transform GetChild(Transform parent, string path)
	{
		if (parent != null)
		{
			return parent.Find(path);
		}
		return null;
	}

	public static Transform GetChild(Transform parent, string path, bool isActive)
	{
		if (parent != null)
		{
			Transform transform = parent.Find(path);
			SetActive(transform, isActive);
			return transform;
		}
		return null;
	}

	public static T GetChildComponent<T>(Transform parent, string path) where T : MonoBehaviour
	{
		T result = null;
		Transform child = GetChild(parent, path);
		if (child != null)
		{
			return child.GetComponent<T>();
		}
		return result;
	}

	public static Transform GetChildWithClone(Transform parent, string path, Transform child)
	{
		Transform transform = GetChild(parent, path) ?? Clone(child, parent, path);
		SetActive(transform, in_enable: true);
		return transform;
	}

	public static T GetChildUIComponent<T>(string in_name, Transform in_parent) where T : UIComponentBase
	{
		T result = null;
		if (in_parent == null)
		{
			return result;
		}
		Transform child = GetChild(in_parent, in_name);
		if (child != null)
		{
			result = child.GetComponent<T>();
		}
		else
		{
			result = GetUIComponent<T>(in_name, in_parent);
			result.transform.name = in_name;
		}
		return result;
	}

	public static UILabel GetUILabel(Transform parent)
	{
		if (parent != null)
		{
			return parent.GetComponent<UILabel>();
		}
		return null;
	}

	public static UILabel GetUILabel(Transform parent, string path)
	{
		if (parent != null)
		{
			return GetUILabel(GetChild(parent, path));
		}
		return null;
	}

	public static void SetText(UILabel uiLabel, string _text)
	{
		if (uiLabel != null)
		{
			uiLabel.text = _text;
		}
	}

	public static void SetText(UILabel uiLabel, string _text, Color color)
	{
		if (uiLabel != null)
		{
			uiLabel.text = _text;
			uiLabel.color = color;
		}
	}

	public static void SetText(Transform parent, string _text)
	{
		if (parent != null)
		{
			SetText(GetUILabel(parent), _text);
		}
	}

	public static void SetText(Transform parent, string _text, Color color)
	{
		if (parent != null)
		{
			SetText(GetUILabel(parent), _text, color);
		}
	}

	public static void SetText(Transform parent, string path, string _text)
	{
		SetText(GetChild(parent, path), _text);
	}

	public static void SetText(Transform parent, string path, string _text, Color color)
	{
		SetText(GetChild(parent, path), _text, color);
	}

	public static void AddButtonListener(Transform parent, EventDelegate.Callback callback)
	{
		GameTimer.Create(0.1f, null, () =>
		{
			if (parent != null)
			{
				UIEventTrigger uIEventTrigger = parent.gameObject.SafeAddComponent<UIEventTrigger>();
				if (uIEventTrigger != null)
				{
					uIEventTrigger.onClick.Clear();
					uIEventTrigger.onClick.Add(new EventDelegate(callback));
				}
			}
		});
	}

	public static void AddButtonClickDelegate(Transform parent, EventDelegate eventDelegate)
	{
		if (parent != null)
		{
			UIEventTrigger uIEventTrigger = parent.gameObject.SafeAddComponent<UIEventTrigger>();
			if (uIEventTrigger != null)
			{
				uIEventTrigger.onClick.Clear();
				uIEventTrigger.onClick.Add(eventDelegate);
			}
		}
	}

	public static void AddButtonListener(Transform parent, string path, EventDelegate.Callback callback)
	{
		AddButtonListener(GetChild(parent, path), callback);
	}

	public static void SetPlayerPortrait(UI2DSprite spritePortrait, int portrait, UI2DSprite spriteBox, int box)
	{
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portrait);
		if (data != null && spritePortrait != null)
		{
			spritePortrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data.res);
		}
		GameData_Portrait data2 = Singleton<DataHub>.Get().GetData<GameData_Portrait>(box);
		if (data2 != null && spriteBox != null)
		{
			spriteBox.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data2.res);
		}
	}

	public static UITexture GetUITexture(Transform trans)
	{
		if (trans != null)
		{
			return trans.GetComponent<UITexture>();
		}
		return null;
	}

	public static UITexture GetUITexture(Transform trans, string path)
	{
		if (trans != null)
		{
			return GetUITexture(GetChild(trans, path));
		}
		return null;
	}

	public static UITexture GetUITexture(MonoBehaviour mono)
	{
		if (mono != null)
		{
			return mono.transform.GetComponent<UITexture>();
		}
		return null;
	}

	public static UITexture GetUITexture(MonoBehaviour mono, string path)
	{
		if (mono != null)
		{
			return GetUITexture(GetChild(mono.transform, path));
		}
		return null;
	}

	public static void SetUITexture(UITexture uITexture, Texture texture)
	{
		if (uITexture != null)
		{
			uITexture.mainTexture = texture;
		}
	}

	public static void SetUITexture_CharacterView(UITexture uITexture, string name)
	{
		if (uITexture != null)
		{
			uITexture.mainTexture = LoadUITexture(name, GlobalConfig.CHARACTER_VIEW);
		}
	}

	public static void SetUITexture_Core(UITexture uITexture, string name)
	{
		if (uITexture != null)
		{
			uITexture.mainTexture = LoadUITexture(name, "WeaponCard");
		}
	}

	public static UI2DSprite GetUI2DSprite(MonoBehaviour mono)
	{
		if (mono != null)
		{
			return mono.transform.GetComponent<UI2DSprite>();
		}
		return null;
	}

	public static UI2DSprite GetUI2DSprite(Transform trans)
	{
		if (trans != null)
		{
			return trans.GetComponent<UI2DSprite>();
		}
		return null;
	}

	public static UI2DSprite GetUI2DSprite(MonoBehaviour mono, string path)
	{
		if (mono != null)
		{
			return GetUI2DSprite(GetChild(mono.transform, path));
		}
		return null;
	}

	public static UI2DSprite GetUI2DSprite(Transform trans, string path)
	{
		if (trans != null)
		{
			return GetUI2DSprite(GetChild(trans, path));
		}
		return null;
	}

	public static void SetUI2DSprite(UI2DSprite uiSprite, Sprite sprite)
	{
		if (uiSprite != null)
		{
			uiSprite.sprite2D = sprite;
		}
	}

	public static void SetUI2DSprite(Transform trans, string path, Sprite sprite)
	{
		SetUI2DSprite(GetUI2DSprite(trans, path), sprite);
	}

	public static void SetTexture_Core(UITexture texture, string name)
	{
		if (texture != null)
		{
			texture.mainTexture = LoadUITexture(name, "WeaponCard");
		}
	}

	public static void SetUI2DSprite_CoreTrait(UI2DSprite uiSprite, int trait, bool isGreen = false)
	{
		if (isGreen)
		{
			SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Core.GetSprite("TraitBgGreen" + trait));
		}
		else
		{
			SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Core.GetSprite("Trait" + trait));
		}
	}

	public static void SetUI2DSprite_Common(UI2DSprite uiSprite, string sprite)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite(sprite));
	}

	public static void SetUI2DSprite_Element(UI2DSprite uiSprite, string element)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("element_" + element));
	}

	public static void SetUI2DSprite_Trait(UI2DSprite uiSprite, int trait)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("Trait" + trait));
	}

	public static void SetUI2DSprite_CharacterHead(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().CharacterHead.GetSprite(name));
	}

	public static void SetUI2DSprite_CompPortrait(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().CompPortrait.GetSprite(name));
	}

	public static void SetUI2DSprite_Coin(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(name));
	}

	public static void SetUI2DSprite_Item(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(name));
	}

	public static void SetUI2DSprite_Stamp(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(name));
	}

	public static void SetUI2DSprite_WeaponIcon(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(name));
	}

	public static void SetUI2DSprite_RotateActivity(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().RotateActivity.GetSprite(name));
	}

	public static void SetUI2DSprite_RotateChip(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().RotateChip.GetSprite(name));
	}

	public static void SetUI2DSprite_Circuit(UI2DSprite uiSprite, string name)
	{
		SetUI2DSprite(uiSprite, MonoSingleton<UIAtlasMgr>.Get().Circuit.GetSprite(name));
	}

	public static void SetTexture_CharacterCard(UITexture texture, string name)
	{
		if (texture != null)
		{
			texture.mainTexture = LoadUITexture(name, "Archive/Title");
		}
	}

	public static void SetColor(UILabel uiLabel, string colorCode)
	{
		if (uiLabel != null)
		{
			uiLabel.color = Color(colorCode);
		}
	}

	public static void SetColor(UI2DSprite uiSprite, string colorCode)
	{
		if (uiSprite != null)
		{
			uiSprite.color = Color(colorCode);
		}
	}

	public static void SetColor(UITexture texture, string colorCode)
	{
		if (texture != null)
		{
			texture.color = Color(colorCode);
		}
	}

	public static void SetColor(UI2DSprite uiSprite, Color color)
	{
		if (uiSprite != null)
		{
			uiSprite.color = color;
		}
	}

	public static void SetColor(UILabel uiLabel, Color color)
	{
		if (uiLabel != null)
		{
			uiLabel.color = color;
		}
	}

	public static void SetColor(UI2DSprite uiSprite, string colorCode, int alpha)
	{
		if (uiSprite != null)
		{
			Color color = Color(colorCode);
			color.a = (float)alpha / 255f;
			uiSprite.color = color;
		}
	}

	public static void SetColor(UI2DSprite uiSprite, Color color, int alpha)
	{
		if (uiSprite != null)
		{
			color.a = (float)alpha / 255f;
			uiSprite.color = color;
		}
	}

	public static Transform Clone(Transform child, Transform parent, string name = null)
	{
		if (child == null || parent == null)
		{
			return null;
		}
		Transform transform = UnityEngine.Object.Instantiate(child, parent);
		if (name != null)
		{
			transform.name = name;
		}
		SetActive(transform, in_enable: true);
		return transform;
	}

	public static string StringText(string str)
	{
		return Localization.Get(str);
	}

	public static string StringText(string str, string obj1)
	{
		return string.Format(Localization.Get(str) ?? string.Empty, obj1);
	}

	public static string StringText(string str, string obj1, string obj2)
	{
		return string.Format(Localization.Get(str) ?? string.Empty, obj1, obj2);
	}

	public static string StringText(string str, string obj1, string obj2, string obj3)
	{
		return string.Format(Localization.Get(str) ?? string.Empty, obj1, obj2, obj3);
	}

	public static string StringText(string str, string obj1, string obj2, string obj3, string obj4)
	{
		return string.Format(Localization.Get(str) ?? string.Empty, obj1, obj2, obj3, obj4);
	}

	public static string GetLevelText(string level)
	{
		return StringText("Code_Common_Level", level);
	}

	public static string CutString(string str, int limit)
	{
		if (Encoding.UTF8.GetByteCount(str) > limit)
		{
			string text = "";
			int num = 0;
			for (int i = 0; i < str.Length; i++)
			{
				char c = str.get_Chars(i);
				int byteCount = Encoding.Default.GetByteCount(c.ToString());
				num += ((byteCount != 3) ? 1 : 2);
				if (num > limit)
				{
					break;
				}
				text += c;
			}
			return text;
		}
		return str;
	}

	public static int GetStringByteCount(string str)
	{
		return new StringBuilder(str).Length;
	}

	public static float GetDistanceToCombater(this DCombater in_from, DCombater in_to, out Collider out_hitBody)
	{
		float result = float.MaxValue;
		out_hitBody = null;
		if (in_from != null && in_to != null)
		{
			result = in_from.BindChar.GetDistanceToCharacter(in_to.BindChar, out out_hitBody);
		}
		return result;
	}

	public static float GetDistanceToCharacter(this Character in_from, Character in_to, out Collider out_hitBody)
	{
		float num = float.MaxValue;
		out_hitBody = null;
		if (in_to != null && in_from != null && in_from != in_to && in_to.ActiveModel != null && in_to.ActiveModel.HitBodies != null)
		{
			Collider[] hitBodies = in_to.ActiveModel.HitBodies;
			for (int i = 0; i < hitBodies.Length; i++)
			{
				float distanceToCollider = in_from.GetDistanceToCollider(hitBodies[i]);
				if (distanceToCollider < num)
				{
					num = distanceToCollider;
					out_hitBody = hitBodies[i];
				}
			}
		}
		return num;
	}

	public static float GetDistanceToCollider(this DCombater in_combater, Collider in_collider)
	{
		return in_combater?.BindChar.GetDistanceToCollider(in_collider) ?? float.MaxValue;
	}

	public static float GetDistanceToCollider(this Character in_char, Collider in_collider)
	{
		if (in_char != null && in_collider != null)
		{
			return GetGroundDistance(in_char.Position, in_collider.ClosestPointOnBounds(in_char.Position));
		}
		return float.MaxValue;
	}

	public static float GetGroundDistance(Vector3 in_pos1, Vector3 in_pos2)
	{
		Vector3 vector = in_pos1 - in_pos2;
		vector.y = 0f;
		return vector.magnitude;
	}

	public static int GetStringWidthByFont(Font font, string str, int size)
	{
		int num = 0;
		if (str != null && font != null)
		{
			font.RequestCharactersInTexture(str, size, FontStyle.Normal);
			string[] array = str.Split("\n");
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = 0;
				string text = array[i];
				for (int j = 0; j < text.Length; j++)
				{
					font.GetCharacterInfo(text.get_Chars(j), out var info, size);
					num2 += info.advance;
				}
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public static bool IsUnlockParamFullFill(DCombater in_dc, string in_unlockParamString)
	{
		if (in_unlockParamString.IsNullOrEmpty())
		{
			return true;
		}
		if (in_dc == null)
		{
			return false;
		}
		return IsUnlockParamFullFill(in_dc.BindChar, in_unlockParamString);
	}

	public static bool IsUnlockParamFullFill(Character in_char, string in_unlockParamString)
	{
		if (MonoSingleton<VGMain>.Get().InDevPlay)
		{
			return true;
		}
		if (in_unlockParamString.IsNullOrEmpty())
		{
			return true;
		}
		if (in_char == null || in_char.Data == null)
		{
			return false;
		}
		string[] array = in_unlockParamString.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsNullOrEmpty())
			{
				continue;
			}
			string[] arrParamValue = array[i].Split(';');
			if (arrParamValue.Length != 3)
			{
				continue;
			}
			if (arrParamValue[0].ToInt() == 1)
			{
				int num = arrParamValue[2].ToInt();
				if (!arrParamValue[2].IsNullOrEmpty() && num == 0)
				{
					Singleton<DataHub>.Get().GetDataList(out List<GameData_Talent> dataList);
					if (dataList != null)
					{
						dataList = dataList.FindAll((GameData_Talent x) => x.attr == arrParamValue[2] && x.character == in_char.Data.ID);
						if (dataList.Count > 0)
						{
							num = dataList.get_Item(0).ID;
						}
					}
				}
				bool flag = arrParamValue[1].ToLower() == "true";
				if (in_char.OwnerBuddy == null)
				{
					return false;
				}
				if (in_char.OwnerBuddy.Talent == null)
				{
					continue;
				}
				if (flag)
				{
					if (!in_char.OwnerBuddy.Talent.IsTalentActive(num))
					{
						return false;
					}
				}
				else if (in_char.OwnerBuddy.Talent.IsTalentActive(num))
				{
					return false;
				}
			}
			else if (arrParamValue[0].ToInt() == 2)
			{
				string op = arrParamValue[1];
				int in_v = arrParamValue[2].ToInt();
				int in_v2 = 0;
				if (in_char.OwnerBuddy != null)
				{
					in_v2 = Mathf.Max(in_char.OwnerBuddy.AwakenStageLv, 0);
				}
				if (!Misc.IntCompare(op, in_v2, in_v))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static GameObject CreateItem(ProtoData_Item itemData, Transform parent, Action<GameObject> click = null, float scale = 0.8f, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		UIComponent_item uIComponent = GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, parent);
		if (uIComponent != null)
		{
			uIComponent.RefreshData(itemData, click, longPress, reduce);
			uIComponent.transform.localScale = new Vector3(scale, scale, scale);
			return uIComponent.gameObject;
		}
		return null;
	}

	public static GameObject CreateItem(GameData_Item itemData, Transform parent, Action<GameObject> click = null, float scale = 0.8f, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		if (itemData == null)
		{
			return null;
		}
		UIComponent_item uIComponent = GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, parent);
		if (uIComponent != null)
		{
			uIComponent.RefreshData(itemData, click, longPress, reduce);
			uIComponent.transform.localScale = new Vector3(scale, scale, scale);
			return uIComponent.gameObject;
		}
		return null;
	}

	public static GameObject CreateItem(VecInt2 itemData, Transform parent, Action<GameObject> click = null, float scale = 0.8f, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		int x = itemData.x;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
		UIComponent_item uIComponent = GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, parent);
		if (uIComponent != null)
		{
			uIComponent.RefreshData(data, click, longPress, reduce);
			uIComponent.RefreshCount(itemData.y);
			uIComponent.transform.localScale = new Vector3(scale, scale, scale);
			return uIComponent.gameObject;
		}
		return null;
	}

	public static GameObject CreateItem(ItemData itemData, Transform parent, Action<GameObject> click = null, float scale = 0.8f, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		int itemId = itemData.itemId;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId);
		UIComponent_item uIComponent = GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, parent);
		if (uIComponent != null)
		{
			uIComponent.RefreshData(data, click, longPress, reduce);
			uIComponent.RefreshCount(itemData.itemNum);
			uIComponent.transform.localScale = new Vector3(scale, scale, scale);
			return uIComponent.gameObject;
		}
		return null;
	}

	public static GameObject CreateItem(CompWeaponData comData, Transform parent, Action<GameObject> click = null, float scale = 1f, Action<GameObject> longPress = null)
	{
		UIComponent_item uIComponent = GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, parent);
		if (uIComponent != null)
		{
			uIComponent.RefreshData(comData, click, longPress);
			uIComponent.transform.localScale = new Vector3(scale, scale, scale);
			return uIComponent.gameObject;
		}
		return null;
	}

	public static void ReleaseChildItems(Transform trans)
	{
		HideAllChild(trans);
		UIComponentBase[] componentsInChildren = trans.GetComponentsInChildren<UIComponentBase>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			ReleaseUIComponent(componentsInChildren[i]);
		}
	}

	public static void ReleaseItem(GameObject obj)
	{
		if (obj != null)
		{
			ReleaseUIComponent(obj.GetComponent<UIComponentBase>());
		}
	}

	public static DyncDataType GetItemDyncDataType(int type)
	{
		if (type == 103)
		{
			return DyncDataType.Suit;
		}
		return DyncDataType.Item;
	}

	public static void SetRedPoint(Transform trans, bool active, bool newRed, int x = 0, int y = 0)
	{
		if (newRed)
		{
			SetNewRedPoint(trans, active: true, x, y);
			SetRedPoint(trans, active: false, x, y);
		}
		else
		{
			SetNewRedPoint(trans, active: false, x, y);
			SetRedPoint(trans, active, x, y);
		}
	}

	public static void SetRedPoint(Transform trans, bool active, int x = 0, int y = 0)
	{
		if (!(trans != null))
		{
			return;
		}
		Transform transform = GetChild(trans, "RedPoint");
		if ((transform == null) & active)
		{
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>("Prefab/UI/RedPoint");
			if (gameObject != null)
			{
				transform = UnityEngine.Object.Instantiate(gameObject, trans).transform;
				if (transform != null)
				{
					transform.name = "RedPoint";
					transform.localScale = Vector3.one;
					transform.localRotation = Quaternion.identity;
					transform.localPosition = new Vector3(x, y, 0f);
					Misc.SetLayer(transform.gameObject, trans.gameObject.layer);
				}
			}
		}
		if (transform != null)
		{
			SetActive(transform, active);
		}
	}

	public static void SetNewRedPoint(Transform trans, bool active, int x = 0, int y = 0)
	{
		if (!(trans != null))
		{
			return;
		}
		Transform transform = GetChild(trans, "RedPoint_New");
		if ((transform == null) & active)
		{
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>("Prefab/UI/RedPoint_New");
			if (gameObject != null)
			{
				transform = UnityEngine.Object.Instantiate(gameObject, trans).transform;
				if (transform != null)
				{
					transform.name = "RedPoint_New";
					transform.localScale = Vector3.one;
					transform.localRotation = Quaternion.identity;
					transform.localPosition = new Vector3(x, y, 0f);
					Misc.SetLayer(transform.gameObject, trans.gameObject.layer);
				}
			}
		}
		if (transform != null)
		{
			SetActive(transform, active);
		}
	}

	public static void SetTagNotValid(string key)
	{
		PlayerPrefs.SetString(GetTagKey(key), "1");
	}

	public static void SetTagVaild(string key)
	{
		PlayerPrefs.SetString(GetTagKey(key), "0");
	}

	public static bool CheckTagNotValid(string key)
	{
		return PlayerPrefs.GetString(GetTagKey(key)).Equals("1");
	}

	private static string GetTagKey(string key)
	{
		if (!Singleton<PlayerManager>.Valid())
		{
			UnityEngine.Debug.LogError("不可以这么调");
		}
		return Singleton<PlayerManager>.Get().Master.Code + key;
	}

	public static void SetPlayerPrefsValue(string key, string value)
	{
		PlayerPrefs.SetString(GetTagKey(key), value);
	}

	public static string GetPlayerPrefsValue(string key)
	{
		return PlayerPrefs.GetString(GetTagKey(key));
	}

	public static bool CheckTodayNotTip(string key)
	{
		DateTime dateTime = Misc.GetServerTime_dt();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		if (dateTime.Hour < num)
		{
			dateTime = dateTime.AddHours(-num);
		}
		string text = dateTime.Year + "_" + dateTime.Month + "_" + dateTime.Day;
		string playerPrefsValue = GetPlayerPrefsValue(GetTagKey(key));
		return text == playerPrefsValue;
	}

	public static void SetTodayNotTip(string key)
	{
		DateTime dateTime = Misc.GetServerTime_dt();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		if (dateTime.Hour < num)
		{
			dateTime = dateTime.AddHours(-num);
		}
		string value = dateTime.Year + "_" + dateTime.Month + "_" + dateTime.Day;
		SetPlayerPrefsValue(GetTagKey(key), value);
	}

	public static void ResetTodayNotTip(string key)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
		if (serverTime_dt.Hour < num)
		{
			serverTime_dt = serverTime_dt.AddHours(-num);
		}
		SetPlayerPrefsValue(GetTagKey(key), "0");
	}

	public static bool CheckTodayFirstTimeAndSet(string key)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		string text = serverTime_dt.Year + "_" + serverTime_dt.Month + "_" + serverTime_dt.Day;
		if (!PlayerPrefs.HasKey(key) || PlayerPrefs.GetString(key) != text)
		{
			PlayerPrefs.SetString(key, text);
			return true;
		}
		return false;
	}

	public static string GetTimeDateType1(long _time)
	{
		DateTime dateTime = Misc.Timestamp2DateTime(_time / 1000);
		return dateTime.Year + "." + dateTime.Month.ToString("00") + "." + dateTime.Day.ToString("00") + "   " + dateTime.Hour + ":" + dateTime.Minute.ToString("00") + ":" + dateTime.Second.ToString("00");
	}

	public static string GetRemainDay(long create_time)
	{
		string empty = string.Empty;
		DateTime dateTime = Misc.Timestamp2DateTime(create_time);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		TimeSpan timeSpan = dateTime - serverTime_dt;
		if (timeSpan.Days > 0)
		{
			return timeSpan.Days + Localization.Get("CS_AutoExportText12");
		}
		if (timeSpan.Hours > 0)
		{
			return timeSpan.Hours + Localization.Get("CS_AutoExportText13");
		}
		return Math.Max(timeSpan.Minutes, 1) + Localization.Get("CS_AutoExportText14");
	}

	public static string ParseTimeStrDH(DateTime endTime)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		return ParseTimeStrDH(endTime - serverTime_dt);
	}

	public static string ParseTimeStrDH(int TotalSeconds)
	{
		return ParseTimeStrDH(new TimeSpan(0, 0, TotalSeconds));
	}

	public static string ParseTimeStrDH(TimeSpan timeSpan)
	{
		string empty = string.Empty;
		if (timeSpan.Days > 0)
		{
			return timeSpan.Days + Localization.Get("CS_AutoExportText12") + timeSpan.Hours + Localization.Get("CS_AutoExportText13");
		}
		if (timeSpan.Hours > 0)
		{
			return 0 + Localization.Get("CS_AutoExportText12") + timeSpan.Hours + Localization.Get("CS_AutoExportText13");
		}
		int num = Math.Max(timeSpan.Minutes, 1);
		return 0 + Localization.Get("CS_AutoExportText13") + num + Localization.Get("CS_AutoExportText14");
	}

	public static string ParseTimeStrDHM(TimeSpan timeSpan)
	{
		int num = Math.Max(timeSpan.Minutes, 1);
		return timeSpan.Days + Localization.Get("CS_AutoExportText12") + timeSpan.Hours + Localization.Get("CS_AutoExportText13") + num + Localization.Get("CS_AutoExportText14");
	}

	public static string ParseTimeStrDHM(int TotalSeconds)
	{
		return ParseTimeStrDHM(new TimeSpan(0, 0, TotalSeconds));
	}

	public static string FormatTime(TimeSpan span)
	{
		if (span.TotalHours < 1.0)
		{
			return span.ToString(Localization.Get("UI_Dispatch_TimeFormat2"));
		}
		return string.Format(Localization.Get("UI_Dispatch_TimeFormat6"), ((int)span.TotalHours).ToString("00"), span.Minutes.ToString("00"));
	}

	public static DateTime ParseTimeFormStr(string dateStr)
	{
		return Misc.TimeStringDataTime(dateStr);
	}

	public static string ReplaceSpace(string str)
	{
		return str.Replace("^^", "\n");
	}

	public static string GetRarityText(int rare)
	{
		string result = string.Empty;
		switch (rare)
		{
		case 3:
			result = "R";
			break;
		case 4:
			result = "SR";
			break;
		case 5:
			result = "SSR";
			break;
		}
		return result;
	}

	public static string GetCareerName(int career)
	{
		return Localization.Get("UI_TraitDesc" + career);
	}

	public static string GetElementText(int element)
	{
		string result = string.Empty;
		switch (element)
		{
		case 0:
			result = Localization.Get("CS_AutoExportText15");
			break;
		case 1:
			result = Localization.Get("CS_AutoExportText16");
			break;
		case 2:
			result = Localization.Get("CS_AutoExportText17");
			break;
		case 3:
			result = Localization.Get("CS_AutoExportText18");
			break;
		case 4:
			result = Localization.Get("CS_AutoExportText19");
			break;
		}
		return result;
	}

	public static string GetSortTypeText(SortType _type, bool isSuit = false)
	{
		switch (_type)
		{
		case SortType.Level:
			return Localization.Get("UI_SortType_Level");
		case SortType.Break:
			return Localization.Get("UI_break");
		case SortType.Awake:
			return Localization.Get("UI_SortType_Awake");
		case SortType.Star:
			if (isSuit)
			{
				return Localization.Get("UI_SortType_Star_Suit");
			}
			return Localization.Get("UI_SortType_Star");
		case SortType.Power:
			return Localization.Get("UI_SortType_Power");
		case SortType.Seat:
			return Localization.Get("UI_SortType_Seat");
		default:
			return string.Empty;
		}
	}

	public static string GetSkillTypeText(int showType)
	{
		return showType switch
		{
			2 => Localization.Get("CS_AutoExportText47"), 
			3 => Localization.Get("CS_AutoExportText48"), 
			4 => Localization.Get("CS_AutoExportText49"), 
			5 => Localization.Get("CS_AutoExportText50"), 
			6 => Localization.Get("CS_AutoExportText51"), 
			7 => Localization.Get("CS_AutoExportText52"), 
			_ => Localization.Get("CS_AutoExportText46"), 
		};
	}

	public static void OpenTutorial(int id, MaskParams maskParam, DialogParams dialogParam, string tips, bool pause, int closeType, float duration, bool skip, string endGoto)
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonTutorial))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
				{
					UIOpenOption.NoAnim,
					null,
					new string[1] { Name_UI.UI_DungeonTutorial }
				});
			}
			Singleton<SignalManager>.Get().Find<Signal_Tutorial_Combat_SetContent>()?.Invoke(id, maskParam, dialogParam, tips, pause, closeType, duration, skip, endGoto);
		}
	}

	public static string GetPlayerName()
	{
		string result = "player";
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master != null)
		{
			result = master.Name;
		}
		return result;
	}

	public static int GetPlayerSex()
	{
		int result = 0;
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master != null)
		{
			result = master.Sex;
		}
		return result;
	}

	public static void OpenTutorial(int tutorialId)
	{
	}

	public static Sprite GetTraitSprite(int type)
	{
		return MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("Trait" + type);
	}

	public static Sprite GetTraitGreenSprite(int type)
	{
		return MonoSingleton<UIAtlasMgr>.Get().Growup.GetSprite("TraitBgGreen" + type);
	}

	public static Sprite GetElementSprite(int element)
	{
		return MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("element_" + element);
	}

	public static List<CompWeaponData> GetAllCoreDataList()
	{
		List<CompWeaponData> list = new List<CompWeaponData>();
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item != null)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Item.cItemId);
				if (data != null && data.itemType == 102)
				{
					list.Add(new CompWeaponData(protoData_Item));
				}
			}
		}
		return list;
	}

	public static bool CheckPackgeExistTypeItem(EnumItemType type)
	{
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item != null)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Item.cItemId);
				if (data != null && data.itemType == (int)type)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int GetSuitGroupActiveCount(CompSuitData compData)
	{
		if (compData.Owner != null && compData.Owner.OwnerBuddy != null && compData.Owner.OwnerBuddy.EquipWear != null)
		{
			List<VecInt2> suitGroupState = compData.Owner.OwnerBuddy.EquipWear.GetSuitGroupState();
			for (int i = 0; i < suitGroupState.Count; i++)
			{
				if (suitGroupState.get_Item(i).x == compData.Group.ID)
				{
					return suitGroupState.get_Item(i).y;
				}
			}
		}
		return 0;
	}

	public static int GetAllCharactersPower(CompTeammateData[] arrCompData)
	{
		int num = 0;
		if (arrCompData == null)
		{
			return num;
		}
		for (int i = 0; i < arrCompData.Length; i++)
		{
			num += arrCompData[i].power;
		}
		return num;
	}

	public static int GetDungeonCurrentRecommendLevel(CompTeammateData[] in_team, GameData_Dungeon dungeonData, out bool decrease)
	{
		int num = 1;
		decrease = false;
		if (dungeonData != null && in_team != null)
		{
			num = dungeonData.GetRecommendPlayerLevel;
			if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.TeamSubSystem != null && Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current() != null)
			{
				if (!dungeonData.recommendAttribute.IsNullOrEmpty())
				{
					decrease = true;
					string[] array = dungeonData.recommendAttribute.Split('|');
					for (int i = 0; i < array.Length; i++)
					{
						int.TryParse(array[i], out var result);
						bool flag = false;
						for (int j = 0; j < in_team.Length; j++)
						{
							if (in_team[j].buddy != null && in_team[j].buddy.BindChar != null && in_team[j].buddy.BindChar.Data != null && in_team[j].buddy.BindChar.Data.attackType == result)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							decrease = false;
							break;
						}
					}
				}
				if (decrease)
				{
					num = Mathf.FloorToInt((float)num * 0.9f);
				}
			}
		}
		return num;
	}

	public static AnimationCurve GetAnimationCurveCopy(AnimationCurve in_from)
	{
		if (in_from == null)
		{
			return new AnimationCurve();
		}
		return new AnimationCurve(in_from.keys);
	}

	public static void PlayCharacterVoice(int id, CharacterVoiceType voiceType)
	{
		string characterVoicePath = DataMisc.GetCharacterVoicePath(id, voiceType);
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayVoice(characterVoicePath);
		}
	}

	public static void StopAnimation(Transform trans, string animName)
	{
		if (trans != null)
		{
			Animation component = trans.GetComponent<Animation>();
			if (component != null && component.GetClip(animName) != null)
			{
				component.get_Item(animName).time = 0f;
				component.Play(animName);
				component.Stop();
			}
		}
	}

	public static void PlayAnimation(Transform trans, string animName, float speed = 1f, Action finishEvent = null)
	{
		if (!(trans != null))
		{
			return;
		}
		Animation component = trans.GetComponent<Animation>();
		if (component != null && component.GetClip(animName) != null)
		{
			component.Play(animName);
			if (finishEvent != null)
			{
				GameTimer.CreateOnce("PlayAnimationEnd" + animName, component.get_Item(animName).length, null, finishEvent);
			}
		}
	}

	public static void PlayAnimationQueued(Transform trans, string animName)
	{
		if (trans != null)
		{
			Animation component = trans.GetComponent<Animation>();
			if (component != null && component.GetClip(animName) != null)
			{
				component.PlayQueued(animName);
			}
		}
	}

	public static void PlayAnimations(Transform trans, List<string> anims, Action finishEvent = null)
	{
		if (trans == null)
		{
			return;
		}
		Animation component = trans.GetComponent<Animation>();
		if (component == null)
		{
			return;
		}
		float num = 0f;
		string text = "";
		for (int i = 0; i < anims.Count; i++)
		{
			text = anims.get_Item(i);
			if (!(component.GetClip(text) == null))
			{
				num += component.get_Item(text).length;
				if (i == 0)
				{
					component.Play(text);
				}
				else
				{
					component.PlayQueued(text);
				}
			}
		}
		if (finishEvent != null)
		{
			GameTimer.CreateOnce("PlayAnimationEnd" + text, num, null, finishEvent);
		}
	}

	public static void PlayAnimationCrossFade(Transform trans, string animName)
	{
		if (trans != null)
		{
			Animation component = trans.GetComponent<Animation>();
			if (component != null && component.GetClip(animName) != null)
			{
				component.CrossFadeQueued(animName);
			}
		}
	}

	public static void ClearAnimFinishEvent(string animName, bool ignoreAction = true)
	{
		GameTimer.ClearOnce("PlayAnimationEnd" + animName, ignoreAction);
	}

	public static float GetAnimationDuration(this Animation anim, string animName)
	{
		float result = 0f;
		AnimationClip clip = anim.GetClip(animName);
		if (clip != null)
		{
			result = clip.length;
		}
		return result;
	}

	public static bool CheckChapterLock(GameData_DungeonChapter data, out List<int> listLocked)
	{
		listLocked = new List<int>();
		bool result = false;
		if (data != null)
		{
			if (Singleton<PlayerManager>.Get().Master.Level < data.playerLevel)
			{
				result = true;
			}
			Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
			string[] array = data.preDungeon.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result2) && result2 > 0 && !dungeonHistory.ContainsKey(result2))
				{
					listLocked.Add(result2);
					result = true;
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	public static bool CheckChapterLock(GameData_DungeonChapter data)
	{
		bool result = false;
		if (data != null)
		{
			if (Singleton<PlayerManager>.Get().Master.Level < data.playerLevel)
			{
				result = true;
			}
			Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
			string[] array = data.preDungeon.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result2) && result2 > 0 && !dungeonHistory.ContainsKey(result2))
				{
					result = true;
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	public static bool CheckChapterLock(GameData_DungeonChapterActivity data)
	{
		bool result = false;
		if (data != null)
		{
			if (Singleton<PlayerManager>.Get().Master.Level < data.playerLevel)
			{
				result = true;
			}
			Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
			string[] array = data.preDungeon.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result2) && result2 > 0 && !dungeonHistory.ContainsKey(result2))
				{
					result = true;
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	public static bool CheckChapterGuide(int chapterId)
	{
		bool result = false;
		List<CHAPTER_GUIDE> list = Singleton<PlayerDataCacheManager>.Get().Load<CHAPTER_GUIDE>();
		CHAPTER_GUIDE cHAPTER_GUIDE = null;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				CHAPTER_GUIDE cHAPTER_GUIDE2 = list.get_Item(i);
				if (cHAPTER_GUIDE2 != null && cHAPTER_GUIDE2.player_id == Singleton<PlayerManager>.Get().Master.UserID)
				{
					cHAPTER_GUIDE = cHAPTER_GUIDE2;
					break;
				}
			}
		}
		if (cHAPTER_GUIDE != null)
		{
			string[] array = cHAPTER_GUIDE.chapter_list.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				if (int.TryParse(array[j], out var result2) && result2 > 0 && result2 == chapterId)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public static void CacheChapterGuide(int newChapterId)
	{
		if (newChapterId == 0)
		{
			return;
		}
		List<CHAPTER_GUIDE> list = Singleton<PlayerDataCacheManager>.Get().Load<CHAPTER_GUIDE>();
		CHAPTER_GUIDE cHAPTER_GUIDE = null;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				CHAPTER_GUIDE cHAPTER_GUIDE2 = list.get_Item(i);
				if (cHAPTER_GUIDE2 != null && cHAPTER_GUIDE2.player_id == Singleton<PlayerManager>.Get().Master.UserID)
				{
					cHAPTER_GUIDE = cHAPTER_GUIDE2;
					break;
				}
			}
		}
		if (cHAPTER_GUIDE != null)
		{
			bool flag = false;
			string[] array = cHAPTER_GUIDE.chapter_list.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				if (int.TryParse(array[j], out var result) && newChapterId == result)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				cHAPTER_GUIDE.chapter_list = cHAPTER_GUIDE.chapter_list + "|" + newChapterId;
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		else
		{
			cHAPTER_GUIDE = new CHAPTER_GUIDE();
			cHAPTER_GUIDE.player_id = Singleton<PlayerManager>.Get().Master.UserID;
			cHAPTER_GUIDE.chapter_list = newChapterId.ToString();
			list.Add(cHAPTER_GUIDE);
			Singleton<PlayerDataCacheManager>.Get().Save(list);
		}
	}

	public static bool CheckChapterLockPlay(int chapterId)
	{
		bool result = false;
		List<CHAPTER_LOCK_PLAY> list = Singleton<PlayerDataCacheManager>.Get().Load<CHAPTER_LOCK_PLAY>();
		CHAPTER_LOCK_PLAY cHAPTER_LOCK_PLAY = null;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				CHAPTER_LOCK_PLAY cHAPTER_LOCK_PLAY2 = list.get_Item(i);
				if (cHAPTER_LOCK_PLAY2 != null && cHAPTER_LOCK_PLAY2.player_id == Singleton<PlayerManager>.Get().Master.UserID)
				{
					cHAPTER_LOCK_PLAY = cHAPTER_LOCK_PLAY2;
					break;
				}
			}
		}
		if (cHAPTER_LOCK_PLAY != null)
		{
			string[] array = cHAPTER_LOCK_PLAY.play_list.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				if (int.TryParse(array[j], out var result2) && result2 > 0 && result2 == chapterId)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public static void CacheChapterLockPlay(int newChapterId)
	{
		if (newChapterId == 0)
		{
			return;
		}
		List<CHAPTER_LOCK_PLAY> list = Singleton<PlayerDataCacheManager>.Get().Load<CHAPTER_LOCK_PLAY>();
		CHAPTER_LOCK_PLAY cHAPTER_LOCK_PLAY = null;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				CHAPTER_LOCK_PLAY cHAPTER_LOCK_PLAY2 = list.get_Item(i);
				if (cHAPTER_LOCK_PLAY2 != null && cHAPTER_LOCK_PLAY2.player_id == Singleton<PlayerManager>.Get().Master.UserID)
				{
					cHAPTER_LOCK_PLAY = cHAPTER_LOCK_PLAY2;
					break;
				}
			}
		}
		if (cHAPTER_LOCK_PLAY != null)
		{
			bool flag = false;
			string[] array = cHAPTER_LOCK_PLAY.play_list.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				if (int.TryParse(array[j], out var result) && newChapterId == result)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				cHAPTER_LOCK_PLAY.play_list = cHAPTER_LOCK_PLAY.play_list + "|" + newChapterId;
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		else
		{
			cHAPTER_LOCK_PLAY = new CHAPTER_LOCK_PLAY();
			cHAPTER_LOCK_PLAY.player_id = Singleton<PlayerManager>.Get().Master.UserID;
			cHAPTER_LOCK_PLAY.play_list = newChapterId.ToString();
			list.Add(cHAPTER_LOCK_PLAY);
			Singleton<PlayerDataCacheManager>.Get().Save(list);
		}
	}

	public static GameData_DungeonChapter GetChapterData(int chaperId, int diff)
	{
		GameData_DungeonChapter result = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonChapter> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).diff == diff && dataList.get_Item(i).chapterId == chaperId)
				{
					result = dataList.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public static void TryParseDungeonName(GameData_Dungeon data, out string num, out string name)
	{
		num = string.Empty;
		name = string.Empty;
		if (data != null)
		{
			string[] array = data.name.Split('|');
			if (array.Length >= 2)
			{
				num = array[0];
				name = array[1];
			}
			else if (array.Length >= 1)
			{
				name = array[0];
			}
		}
	}

	public static string GetDungeonTypeTitle(EnumLevelSubType type)
	{
		int num = (int)type;
		return Localization.Get("UI_Dungeon_SubType" + num);
	}

	public static float GetTeamLevel(CompTeammateData[] team)
	{
		int num = 0;
		float num2 = 3f;
		if (team != null)
		{
			for (int i = 0; i < team.Length; i++)
			{
				if (team[i].Valid())
				{
					num += team[i].buddy.Level;
				}
			}
		}
		return (float)num / num2;
	}

	public static bool GetTeamWeakAdapted(CompTeammateData[] team, GameData_Dungeon baseData)
	{
		bool flag = true;
		if (team != null && baseData != null)
		{
			List<int> list = new List<int>();
			string[] array = baseData.dungeonDamageResist.Split('|');
			for (int i = 1; i < array.Length; i++)
			{
				if (array[i] == "-1")
				{
					list.Add(i);
				}
			}
			for (int j = 0; j < team.Length; j++)
			{
				if (!team[j].Valid())
				{
					continue;
				}
				bool flag2 = false;
				for (int k = 0; k < list.Count; k++)
				{
					if (team[j].buddy.ElementType.ToInt() == list.get_Item(k))
					{
						flag2 = true;
						break;
					}
				}
				flag &= flag2;
			}
		}
		return flag;
	}

	public static bool GetTeamWeakAdapted(CompTeammateData[] team, GameData_Rogue rogueData)
	{
		bool flag = true;
		if (team != null && rogueData != null)
		{
			List<int> list = new List<int>();
			string[] array = rogueData.DungeonDamageResist.Split('|');
			for (int i = 1; i < array.Length; i++)
			{
				if (array[i] == "-1")
				{
					list.Add(i);
				}
			}
			for (int j = 0; j < team.Length; j++)
			{
				if (!team[j].Valid())
				{
					continue;
				}
				bool flag2 = false;
				for (int k = 0; k < list.Count; k++)
				{
					if (team[j].buddy.ElementType.ToInt() == list.get_Item(k))
					{
						flag2 = true;
						break;
					}
				}
				flag &= flag2;
			}
		}
		return flag;
	}

	public static List<int> GetDungeonWeakElements()
	{
		string in_str = "";
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			bool flag = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.subType == 14;
			if (!flag)
			{
				in_str = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.dungeonDamageResist;
			}
			else if (flag && Singleton<RogueManager>.Valid() && Singleton<RogueManager>.Get().GetGameData_Rogue() != null && Singleton<RogueManager>.Get().GetGameData_Rogue().DungeonDamageResist != null)
			{
				in_str = Singleton<RogueManager>.Get().GetGameData_Rogue().DungeonDamageResist;
			}
		}
		return in_str.ParseIntFromStr_cache();
	}

	public static (int, int) GetDungeonWeakLevel(List<int> elems)
	{
		List<int> dungeonWeakElements = GetDungeonWeakElements();
		int level = 0;
		dungeonWeakElements.ForEach((int x) =>
		{
			if (elems.Contains(x))
			{
				level++;
				elems.Remove(x);
			}
		});
		return (level, dungeonWeakElements.Count);
	}

	public static bool CheckSystemOpen(string conditionStr)
	{
		if (!string.IsNullOrEmpty(conditionStr))
		{
			VecInt2 vecInt = ParseVec2FromStr_noCache(conditionStr);
			int x = vecInt.x;
			int y = vecInt.y;
			bool result = false;
			switch (x)
			{
			case 1:
				if (Singleton<DataHub>.Get().GetData<GameData_Tutorial>(y) != null)
				{
					if (Singleton<TaskManager>.Valid() && DataMisc.Param_get(TutorialManager.NAME_SKIP_TUTO_PARAM) == 1)
					{
						result = true;
					}
					else if (Singleton<TutorialManager>.Valid())
					{
						result = Singleton<TutorialManager>.Get().IsComplete(y);
					}
				}
				break;
			case 2:
				if (Singleton<DataHub>.Get().GetData<GameData_Tutorial>(y) != null)
				{
					if (Singleton<TaskManager>.Valid() && DataMisc.Param_get(TutorialManager.NAME_SKIP_TUTO_PARAM) == 1)
					{
						result = true;
					}
					else if (Singleton<TutorialManager>.Valid())
					{
						result = Singleton<TutorialManager>.Get().IsProcessing(y) || Singleton<TutorialManager>.Get().IsComplete(y);
					}
				}
				break;
			case 3:
				if (Singleton<DungeonDataManager>.Valid())
				{
					result = Singleton<DungeonDataManager>.Get().IsDungeonPassed(y);
				}
				break;
			case 4:
				if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null)
				{
					result = Singleton<PlayerManager>.Get().Master.Level >= y;
				}
				break;
			case 5:
			{
				if (!Singleton<PlayerManager>.Valid())
				{
					break;
				}
				int num = 0;
				Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
				List<int> openShowGirlId = GlobalConfig.OpenShowGirlId;
				for (int i = 0; i < collection.Length; i++)
				{
					if (collection[i] != null && openShowGirlId.Contains(collection[i].ID))
					{
						num++;
					}
				}
				result = num >= y;
				break;
			}
			case 6:
				result = Singleton<RogueManager>.Get().CheckRogueDiffClear(x, y);
				break;
			}
			return result;
		}
		return true;
	}

	public static bool CheckInDateTime(string startData, string endDate)
	{
		DateTime dateTime = Misc.TimeStringDataTime(startData);
		DateTime dateTime2 = Misc.TimeStringDataTime(endDate);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		if (serverTime_dt >= dateTime && serverTime_dt <= dateTime2)
		{
			return true;
		}
		return false;
	}

	public static void StopSfxVoice()
	{
		GameTimer.ClearOnce(ShowGirl.CITY_SHOWGIRL_VOICE, ignoreAction: true);
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
		}
	}

	public static VirtualCameraHolder GetVCHolder(this ICinemachineCamera vcam)
	{
		Transform transform = (vcam as CinemachineVirtualCamera)?.transform;
		if (transform != null)
		{
			return transform.GetComponentInParent<VirtualCameraHolder>();
		}
		return null;
	}

	public static T GetVCHolder<T>(this ICinemachineCamera vcam) where T : VirtualCameraHolder
	{
		Transform transform = (vcam as CinemachineVirtualCamera)?.transform?.parent;
		if (transform != null)
		{
			return transform.GetComponent<T>();
		}
		return null;
	}

	public static string GetUnlockString(string param)
	{
		if (param.IsNullOrEmpty())
		{
			return null;
		}
		int.TryParse(param, out var result);
		if (result > 0)
		{
			return Singleton<DataHub>.Get().GetData<GameData_SkillUnlock>(result)?.unlockParam;
		}
		return param;
	}

	public static bool TextCheck(string text, int max = 0, int min = 0)
	{
		if (string.IsNullOrEmpty(text))
		{
			CommonUI.ShowFloatText(Localization.Get("UI_EditName1"));
			return false;
		}
		int stringLength = getStringLength(text);
		if (min > 0 && max > 0)
		{
			if (stringLength > max * 2 || stringLength < min * 2)
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_EditNameBetween"), min, max));
				return false;
			}
		}
		else
		{
			if (min > 0 && stringLength < min * 2)
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_EditNameShort"), min));
				return false;
			}
			if (max > 0 && stringLength > max * 2)
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_EditNameLong"), max));
				return false;
			}
		}
		return true;
	}

	public static int getStringLength(string str)
	{
		if (str.Equals(string.Empty))
		{
			return 0;
		}
		int num = 0;
		byte[] bytes = new ASCIIEncoding().GetBytes(str);
		for (int i = 0; i <= bytes.Length - 1; i++)
		{
			if (bytes[i] == 63)
			{
				num++;
			}
			num++;
		}
		return num;
	}

	public static (string subStr, bool full) GetSubString(string str, int max)
	{
		if (!string.IsNullOrEmpty(str))
		{
			int num = str.Length;
			int num2 = 0;
			byte[] bytes = new ASCIIEncoding().GetBytes(str);
			for (int i = 0; i < bytes.Length; i++)
			{
				if (bytes[i] == 63)
				{
					num2++;
				}
				num2++;
				if (num2 >= max)
				{
					num = i + 1;
					break;
				}
			}
			return (subStr: str.Substring(0, num), full: num < str.Length);
		}
		return (subStr: string.Empty, full: false);
	}

	public static Vector2 GetTouchPositionInGUI(Camera camera)
	{
		Vector2 position = InputWrapper.Input.GetTouch(0).position;
		Vector3 vector = camera.ScreenToViewportPoint(position);
		VecInt2 vecInt = ((!MonoSingleton<UIMgr>.Valid()) ? new VecInt2((int)GUIRoot.BASE_PIXEL_X, (int)GUIRoot.BASE_PIXEL_Y) : MonoSingleton<UIMgr>.Get().GetScreenSize());
		position.x = (float)vecInt.x * vector.x;
		position.y = (float)vecInt.y * vector.y;
		position.x -= vecInt.x / 2;
		position.y -= vecInt.y / 2;
		return position;
	}

	public static GameData_RandomNpc GetRandomNpcCharacterId(int in_randomNpcId)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RandomNpc> dataList);
		int num = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).randomNpcId == in_randomNpcId)
			{
				num += dataList.get_Item(i).chance;
			}
		}
		if (num > 0)
		{
			int num2 = Singleton<DCombatManager>.Get().Random(0, num);
			num = 0;
			for (int j = 0; j < dataList.Count; j++)
			{
				if (dataList.get_Item(j).randomNpcId == in_randomNpcId)
				{
					num += dataList.get_Item(j).chance;
					if (num2 < num)
					{
						return dataList.get_Item(j);
					}
				}
			}
		}
		return null;
	}

	public static void LoginInfo_save(string in_channel, string in_platformUid, string in_token)
	{
		if (!in_channel.IsNullOrEmpty() && !in_platformUid.IsNullOrEmpty() && !in_token.IsNullOrEmpty())
		{
			PlayerPrefs.SetString(_NAME_LOGIN_INFO_CHANNEL, in_channel);
			PlayerPrefs.SetString(_NAME_LOGIN_INFO_PLATFORMUID, in_platformUid);
			PlayerPrefs.SetString(_NAME_LOGIN_INFO_TOKEN, in_token);
			PlayerPrefs.Save();
		}
	}

	public static LastLoginInfo LoginInfo_get()
	{
		if (PlayerPrefs.HasKey(_NAME_LOGIN_INFO_CHANNEL) && PlayerPrefs.HasKey(_NAME_LOGIN_INFO_PLATFORMUID) && PlayerPrefs.HasKey(_NAME_LOGIN_INFO_TOKEN))
		{
			return new LastLoginInfo
			{
				channel = PlayerPrefs.GetString(_NAME_LOGIN_INFO_CHANNEL),
				platformUid = PlayerPrefs.GetString(_NAME_LOGIN_INFO_PLATFORMUID),
				token = PlayerPrefs.GetString(_NAME_LOGIN_INFO_TOKEN)
			};
		}
		return null;
	}

	public static void LoginInfo_clear()
	{
		if (PlayerPrefs.HasKey(_NAME_LOGIN_INFO_CHANNEL))
		{
			PlayerPrefs.DeleteKey(_NAME_LOGIN_INFO_CHANNEL);
		}
		if (PlayerPrefs.HasKey(_NAME_LOGIN_INFO_PLATFORMUID))
		{
			PlayerPrefs.DeleteKey(_NAME_LOGIN_INFO_PLATFORMUID);
		}
		if (PlayerPrefs.HasKey(_NAME_LOGIN_INFO_TOKEN))
		{
			PlayerPrefs.DeleteKey(_NAME_LOGIN_INFO_TOKEN);
		}
		PlayerPrefs.Save();
	}

	public static string GetTaskProgressText(TaskData in_task)
	{
		if (in_task != null && !in_task.goal.IsNullOrEmpty())
		{
			List<List<string>> list = in_task.goal.ParseCommonMultiStrFromStr_noCache();
			if (list.Count > 0 && list.get_Item(0) != null && list.get_Item(0).Count == 3)
			{
				int.TryParse(list.get_Item(0).get_Item(0), out var result);
				string in_str = list.get_Item(0).get_Item(1);
				int.TryParse(list.get_Item(0).get_Item(2), out var result2);
				int num = 0;
				int num2 = result2;
				bool flag = false;
				List<TaskProgress> progresses_careNull = Singleton<TaskProgressManager>.Get().GetProgresses_careNull(in_task.TaskId);
				if (progresses_careNull != null && progresses_careNull.Count > 0)
				{
					num = progresses_careNull.get_Item(0).GetNumberProgress(in_task.TaskId).x;
					flag = num >= num2;
				}
				else
				{
					num = num2;
					flag = true;
				}
				switch (result)
				{
				case 304:
				case 500:
				case 602:
				case 703:
				case 704:
				case 705:
				case 706:
				case 3101:
				case 3102:
				case 3104:
				case 3105:
				case 3107:
				case 3108:
				case 3119:
					num = (flag ? 1 : 0);
					num2 = 1;
					break;
				case 451:
				{
					VecInt2 towerInfoOfDungeon = DataMisc.GetTowerInfoOfDungeon(in_str.ToInt());
					if (towerInfoOfDungeon.x > 0 && Enum.IsDefined(typeof(TowerTrainType), towerInfoOfDungeon.y))
					{
						num = DataMisc.GetTowerProgress((TowerTrainType)towerInfoOfDungeon.y);
						num2 = towerInfoOfDungeon.x;
					}
					break;
				}
				case 1031:
					if (Singleton<PlayerManager>.Get().Master != null)
					{
						num = Singleton<PlayerManager>.Get().Master.Level;
					}
					break;
				}
				return Mathf.Max(0, Mathf.Min(num, num2)) + "/" + num2;
			}
		}
		return "";
	}

	public static void BindAccount(string in_newChannel, string in_newToken, Action<bool> in_cb)
	{
		if (in_newChannel.IsNullOrEmpty() || in_newToken.IsNullOrEmpty())
		{
			Debug.LogError("empty info string");
			return;
		}
		string url = Proto_bindAccount.GetUrl(in_newChannel, VGMain.AccountInfoGlobal.subChannelId, 0);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_bindAccount proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					VGMain.FromServerAccountInfoGlobal.FromServerChannelList = proto.DATA.CHANNEL_LIST;
				}
				LoginInfo_clear();
				in_cb?.Invoke(obj: true);
			}
			else
			{
				in_cb?.Invoke(obj: false);
			}
		}, in_newToken);
	}

	public static void BuyItem(int shopItemID, int num)
	{
		string url = Proto_Shop_buy.GetUrl(shopItemID, num);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_buy proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA._usedItemList);
				ProtoData_Item[] getItemList = proto.DATA._getItemList;
				if (getItemList != null)
				{
					MasterPlayer master = Singleton<PlayerManager>.Get().Master;
					List<ProtoData_Item> allGetItemList = new List<ProtoData_Item>();
					bool flag = false;
					for (int i = 0; i < getItemList.Length; i++)
					{
						if (getItemList[i].Csv != null && getItemList[i].Csv.forceUse == 1)
						{
							flag = true;
						}
						else
						{
							allGetItemList.Add(getItemList[i]);
						}
					}
					master.PackageSubSystem.UpdateData_numIncrease(getItemList, (ProtoData_Item[] getList) =>
					{
						for (int j = 0; j < getList.Length; j++)
						{
							allGetItemList.Add(getList[j]);
						}
						CommonUI.ShowRewardList(allGetItemList);
					});
					if (!flag)
					{
						CommonUI.ShowRewardList(new List<ProtoData_Item>(getItemList));
					}
				}
				CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(shopItemID);
				if (cSV_shop != null)
				{
					SSReport.BuyShopItem(cSV_shop.shop_id, shopItemID, num, proto.DATA);
				}
				Singleton<SignalManager>.Get().Find<Signal_Shop__FinishBuy>()?.Invoke(shopItemID, proto.DATA.num);
				Singleton<RedManager>.Get().UpdateAllShopFreeItemRedList();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Shop>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Shop_FreeShopRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Shop__RefreshInfoAfterBuy>()?.Invoke();
			}
			else if (proto != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Localization.Get("FloatText__serverCommonError"),
					string.Empty
				});
			}
			CommonUI.CloseShopItemBuyProps();
		});
	}

	public static string GetPlayerSomeId()
	{
		if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null)
		{
			return Singleton<PlayerManager>.Get().Master.Code;
		}
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			return MonoSingleton<ChannelSDKBridge>.Get().CUData_GetDistinctId();
		}
		return "NA";
	}

	public static GameData_RandomNpcEffect GetRandomNpcEffectId(int in_randomEffectId)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RandomNpcEffect> dataList);
		int num = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).effectId == in_randomEffectId)
			{
				num += dataList.get_Item(i).chance;
			}
		}
		if (num > 0)
		{
			int num2 = Singleton<DCombatManager>.Get().Random(0, num);
			num = 0;
			for (int j = 0; j < dataList.Count; j++)
			{
				if (dataList.get_Item(j).effectId == in_randomEffectId)
				{
					num += dataList.get_Item(j).chance;
					if (num2 < num)
					{
						return dataList.get_Item(j);
					}
				}
			}
		}
		return null;
	}

	[Conditional("CUDEV")]
	public static void uwaPush(string in_str)
	{
	}

	[Conditional("CUDEV")]
	public static void uwaPop()
	{
	}

	public static string GetWeekString(DayOfWeek week)
	{
		string result = string.Empty;
		switch (week)
		{
		case DayOfWeek.Sunday:
			result = Localization.Get("UI_Sunday");
			break;
		case DayOfWeek.Monday:
			result = Localization.Get("UI_Monday");
			break;
		case DayOfWeek.Tuesday:
			result = Localization.Get("UI_Tuesday");
			break;
		case DayOfWeek.Wednesday:
			result = Localization.Get("UI_Wednesday");
			break;
		case DayOfWeek.Thursday:
			result = Localization.Get("UI_Thursday");
			break;
		case DayOfWeek.Friday:
			result = Localization.Get("UI_Friday");
			break;
		case DayOfWeek.Saturday:
			result = Localization.Get("UI_Saturday");
			break;
		}
		return result;
	}

	public static string GetDungeonSubTypeInfo(int dungeonId)
	{
		string result = "0";
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
		if (data != null)
		{
			switch (data.subType)
			{
			case 1:
			case 2:
			case 3:
			{
				GameData_DungeonDrama data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonId);
				if (data3 != null)
				{
					return $"主线章节第{data3.chapterId}章";
				}
				break;
			}
			case 4:
			case 5:
			case 6:
			case 7:
			case 12:
			case 13:
				return "日常副本";
			case 11:
			{
				GameData_TowerFloor data4 = Singleton<DataHub>.Get().GetData<GameData_TowerFloor>(dungeonId);
				if (data4 != null)
				{
					TowerTrainType tower = (TowerTrainType)data4.Tower;
					return "无尽列车" + tower.ToString() + "塔";
				}
				break;
			}
			case 14:
			{
				ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
				if (challengeBase != null)
				{
					return $"潜眠虹镜-Rank{challengeBase.area}-难度{challengeBase.difficulty}-第{challengeBase.floor}层";
				}
				break;
			}
			case 15:
			{
				GameData_AbyssStage data2 = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(dungeonId);
				if (data2 != null)
				{
					return $"街头争霸-第{data2.SeasonId}赛季-赛区{data2.ChapterId}-区域{data2.Area}";
				}
				break;
			}
			case 16:
				return "悬赏玩法";
			}
		}
		return result;
	}

	public static string GetShopItemTypeInfo(int shopId)
	{
		string result = "0";
		CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(shopId);
		if (cSV_shop != null)
		{
			CSV_shopType cSV_shopType = ClientCsvCacheSystem.Get_shopType(cSV_shop.shop_id);
			if (cSV_shopType != null)
			{
				return StringText(cSV_shopType.name);
			}
		}
		return result;
	}

	public static bool IsDailyBossDifficulty(int type)
	{
		if (type != 601 && type != 701 && type != 801)
		{
			return type == 901;
		}
		return true;
	}

	public static int ChangeDailyBossDungeonType(int type)
	{
		return type switch
		{
			601 => 6, 
			701 => 7, 
			801 => 8, 
			901 => 9, 
			6 => 601, 
			7 => 701, 
			8 => 801, 
			9 => 901, 
			_ => type, 
		};
	}

	public static int Time_nowTotalDays()
	{
		DateTime now = DateTime.Now;
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return (int)(now.ToUniversalTime() - dateTime).TotalDays;
	}

	public static void SetAbyssLabelEffectColor(UILabel label_rank, int rank)
	{
		switch (rank)
		{
		case 1:
			label_rank.effectColor = Color(154, 97, 86);
			break;
		case 2:
			label_rank.effectColor = Color(147, 170, 207);
			break;
		case 3:
			label_rank.effectColor = Color(166, 118, 223);
			break;
		case 4:
			label_rank.effectColor = Color(212, 155, 47);
			break;
		case 5:
			label_rank.effectColor = Color(16, 151, 156);
			break;
		case 6:
			label_rank.effectColor = Color(244, 147, 49);
			break;
		case 7:
			label_rank.effectColor = Color(224, 85, 37);
			break;
		}
	}

	public static string CaptureScreen(string name)
	{
		try
		{
			string text = Path.Combine(Application.persistentDataPath, "Screenshots");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = name;
			if (!text2.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
			{
				text2 += ".png";
			}
			string text3 = Path.Combine(text, text2);
			Texture2D texture2D = ScreenCapture.CaptureScreenshotAsTexture();
			if (texture2D != null)
			{
				byte[] bytes = texture2D.EncodeToPNG();
				UnityEngine.Object.Destroy(texture2D);
				File.WriteAllBytes(text3, bytes);
				return text3;
			}
			ScreenCapture.CaptureScreenshot(text2);
			return Path.Combine(Application.persistentDataPath, text2);
		}
		catch (Exception ex)
		{
			Debug.LogError("[CaptureScreen] Failed: " + ex);
			return "";
		}
	}
}
