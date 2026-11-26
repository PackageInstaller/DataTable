using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonScene
{
	private Dictionary<string, float> m_graphFloatParamDict;

	private Dictionary<string, string> m_graphStringParamDict;

	private Dictionary<string, int> m_graphIntParamDict;

	private Dictionary<string, bool> m_graphBoolParamDict;

	public int rowOffset;

	public IReadOnlyDictionary<string, float> GetGraphFloatParamDict => param;

	public IReadOnlyDictionary<string, string> GetGraphStringParamDict => stringParam;

	public IReadOnlyDictionary<string, int> GetGraphIntParamDict => intParam;

	public IReadOnlyDictionary<string, bool> GetGraphBoolParamDict => boolParam;

	public bool HasTrialFormation => trialsId > 0;

	public int id => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 0);

	public int mapId => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 1);

	public string victoryCondition => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString victoryConditionVStr => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 2);

	public int blueprintId => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 3);

	public int serverBlueprintId => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 4);

	public Dictionary<string, float> param => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<string, string> stringParam => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> listIntParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 7));

	public Dictionary<string, int> intParam => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 8));

	public Dictionary<string, bool> boolParam => Singleton<TableMgr>.Instance.GetStrBoolDict(TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 9));

	public int collisionType => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 10);

	public int challengeGroup => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 11);

	public Dictionary<string, string> extraParam => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetVString(rowOffset, 12));

	public int trialsId => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 13);

	public int enemyWaveSource => TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetInstance().GetInt(rowOffset, 14);

	public string GetExtralParam(string key)
	{
		if (extraParam.TryGetValue(key, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public static bool operator ==(TDDungeonScene left, TDDungeonScene right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonScene left, TDDungeonScene right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonScene? left, TDDungeonScene? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDDungeonScene? left, TDDungeonScene? right)
	{
		return !(left == right);
	}
}
