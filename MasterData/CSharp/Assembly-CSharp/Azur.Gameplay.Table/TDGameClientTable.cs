using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDGameClientTable : TDBaseTable<TDGameClientTable, TDGameClient, VString>
{
	private TDGameClient[] m_DataArray = new TDGameClient[5];

	private bool m_DataInited;

	protected override string tableName => "game_client";

	protected override string fingerprint => "898edc6ebb0644c31a8ab0de63ab1228";

	protected override void ClearExtend()
	{
		for (int i = 0; i < m_DataArray.Length; i++)
		{
			m_DataArray[i] = default;
		}
		m_DataInited = false;
	}

	public static Vector2 QueryVector2(GameClientConstType type, Vector2 defaultValue = default(Vector2))
	{
		TDGameClient data = GetData(type);
		if (data != null)
		{
			return data.vector2Val;
		}
		return defaultValue;
	}

	public static Vector3 QueryVector3(GameClientConstType type, Vector3 defaultValue = default(Vector3))
	{
		TDGameClient data = GetData(type);
		if (data != null)
		{
			return data.vector3Val;
		}
		return defaultValue;
	}

	public static int QueryInt(GameClientConstType type, int defaultValue = 0)
	{
		TDGameClient data = GetData(type);
		if (data != null)
		{
			return data.intVal;
		}
		return defaultValue;
	}

	public static bool QueryBool(GameClientConstType type, bool defaultValue = false)
	{
		TDGameClient data = GetData(type);
		if (data != null)
		{
			return data.boolVal;
		}
		return defaultValue;
	}

	public static float QueryFloat(GameClientConstType type, float defaultValue = 0f)
	{
		TDGameClient data = GetData(type);
		if (data != null)
		{
			return data.floatVal;
		}
		return defaultValue;
	}

	public static string QueryString(GameClientConstType type, string defaultValue = "")
	{
		TDGameClient data = GetData(type);
		if (data != null)
		{
			return data.stringVal;
		}
		return defaultValue;
	}

	public static IReadOnlyList<int> QueryList(GameClientConstType type)
	{
		TDGameClient data = GetData(type);
		if (data != null)
		{
			return data.listVal;
		}
		return null;
	}

	public static int GetDataByDefaultInt(string data, int defaultValue)
	{
		TDGameClient data2 = GetData(data);
		if (data2 == null)
		{
			return defaultValue;
		}
		return data2.intVal;
	}

	private void InitArrays()
	{
		if (m_DataInited)
		{
			return;
		}
		m_DataInited = true;
		Dictionary<string, TDGameClient> dictionary = new Dictionary<string, TDGameClient>();
		foreach (KeyValuePair<VString, TDGameClient> item in TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance())
		{
			TDGameClient value = item.Value;
			dictionary.set_Item(value.title, value);
		}
		for (int i = 0; i < 5; i++)
		{
			GameClientConstType gameClientConstType = (GameClientConstType)i;
			string key = gameClientConstType.ToString();
			if (dictionary.ContainsKey(key))
			{
				m_DataArray[i] = dictionary.get_Item(key);
			}
			else
			{
				m_DataArray[i] = default;
			}
		}
	}

	private static TDGameClient GetData(GameClientConstType type)
	{
		TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().InitArrays();
		if (type >= GameClientConstType.PERSONAL_WAIT_TIME && (int)type < TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().m_DataArray.Length)
		{
			return TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().m_DataArray[(int)type];
		}
		return default;
	}

	public static TDGameClient GetData(string key)
	{
		return TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().BaseGetData(key.ToVString(), TableConfig.showErrorTips);
	}

	protected override TDGameClient OnGenData(TDGameClient data, int rowOffset)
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
