using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDGameTable : TDBaseTable<TDGameTable, TDGame, VString>
{
	private TDGame[] m_DataArray = new TDGame[178];

	private bool m_DataInited;

	private readonly HashSet<string> m_MediaPackEffectIgnoreCullingMediaPackNames = new HashSet<string>(2);

	private readonly HashSet<int> m_ExcludePlayableTypes = new HashSet<int>(8);

	protected override string tableName => "game";

	protected override string fingerprint => "898edc6ebb0644c31a8ab0de63ab1228";

	protected override void ClearExtend()
	{
		for (int i = 0; i < m_DataArray.Length; i++)
		{
			m_DataArray[i] = default;
		}
		m_MediaPackEffectIgnoreCullingMediaPackNames.Clear();
		m_ExcludePlayableTypes.Clear();
		m_DataInited = false;
	}

	public static Vector2 QueryVector2(ConstType type, Vector2 defaultValue = default(Vector2))
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.vector2Val;
		}
		return defaultValue;
	}

	public static Vector3 QueryVector3(ConstType type, Vector3 defaultValue = default(Vector3))
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.vector3Val;
		}
		return defaultValue;
	}

	public static int QueryInt(ConstType type, int defaultValue = 0)
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.intVal;
		}
		return defaultValue;
	}

	public static bool QueryBool(ConstType type, bool defaultValue = false)
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.boolVal;
		}
		return defaultValue;
	}

	public static float QueryFloat(ConstType type, float defaultValue = 0f)
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.floatVal;
		}
		return defaultValue;
	}

	public static string QueryString(ConstType type, string defaultValue = "")
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.stringVal;
		}
		return defaultValue;
	}

	public static IReadOnlyList<int> QueryList(ConstType type)
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.listVal;
		}
		return null;
	}

	public static IReadOnlyList<string> QueryListString(ConstType type, IReadOnlyList<string> defaultStringList)
	{
		TDGame data = GetData(type);
		if (data != null)
		{
			return data.stringListVal();
		}
		return defaultStringList;
	}

	public static int GetDataByDefaultInt(string data, int defaultValue)
	{
		TDGame data2 = GetData(data);
		if (data2 == null)
		{
			return defaultValue;
		}
		return TDGameExtend.intVal(data2);
	}

	public static float GetDataByDefaultFloat(string data, float defaultValue)
	{
		TDGame data2 = GetData(data);
		if (data2 == null)
		{
			return defaultValue;
		}
		return data2.floatVal;
	}

	public static string GetStringByDefaultStr(string key, string defaultValue)
	{
		TDGame data = GetData(key);
		if (data == null)
		{
			return defaultValue;
		}
		return TDGameExtend.stringVal(data);
	}

	private void InitArrays()
	{
		if (m_DataInited)
		{
			return;
		}
		m_DataInited = true;
		Dictionary<string, TDGame> dictionary = new Dictionary<string, TDGame>();
		foreach (KeyValuePair<VString, TDGame> item in TDBaseTable<TDGameTable, TDGame, VString>.GetInstance())
		{
			TDGame value = item.Value;
			dictionary.set_Item(value.title, value);
		}
		for (int i = 0; i < 178; i++)
		{
			ConstType constType = (ConstType)i;
			string key = constType.ToString();
			if (dictionary.ContainsKey(key))
			{
				m_DataArray[i] = dictionary.get_Item(key);
			}
			else
			{
				m_DataArray[i] = default;
			}
		}
		InitMediaPackEffectIgnoreCulling();
		InitExcludePlayableTypes();
	}

	private void InitExcludePlayableTypes()
	{
		m_ExcludePlayableTypes.Clear();
		IReadOnlyList<int> readOnlyList = QueryList(ConstType.EXCLUDE_PLAYABLE_TYPES);
		if (readOnlyList != null)
		{
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				m_ExcludePlayableTypes.Add(readOnlyList.get_Item(i));
			}
		}
	}

	public static bool IsExcludePlayableType(int playableType)
	{
		TDBaseTable<TDGameTable, TDGame, VString>.GetInstance().InitArrays();
		return TDBaseTable<TDGameTable, TDGame, VString>.GetInstance().m_ExcludePlayableTypes.Contains(playableType);
	}

	private static TDGame GetData(ConstType type)
	{
		TDBaseTable<TDGameTable, TDGame, VString>.GetInstance().InitArrays();
		if (type >= ConstType.STAMINA_LIMIT && (int)type < TDBaseTable<TDGameTable, TDGame, VString>.GetInstance().m_DataArray.Length)
		{
			return TDBaseTable<TDGameTable, TDGame, VString>.GetInstance().m_DataArray[(int)type];
		}
		return default;
	}

	public static TDGame GetData(string key)
	{
		return TDBaseTable<TDGameTable, TDGame, VString>.GetInstance().BaseGetData(key.ToVString(), TableConfig.showErrorTips);
	}

	public void InitMediaPackEffectIgnoreCulling()
	{
		IReadOnlyList<string> readOnlyList = QueryListString(ConstType.EFFECT_IGNORE_CULLING_DISTANCE, new List<string>());
		if (readOnlyList == null)
		{
			return;
		}
		foreach (string item in readOnlyList)
		{
			m_MediaPackEffectIgnoreCullingMediaPackNames.Add(item);
		}
	}

	public static bool IsMediaPackEffectIgnoreCulling(string mediaPackName)
	{
		return TDBaseTable<TDGameTable, TDGame, VString>.GetInstance().m_MediaPackEffectIgnoreCullingMediaPackNames.Contains(mediaPackName);
	}

	protected override TDGame OnGenData(TDGame data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "title", 0 },
			{ "type", 1 },
			{ "value", 2 }
		};
	}
}
