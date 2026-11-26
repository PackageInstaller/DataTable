using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldSpawner
{
	private byte m_DynamicLimitCount;

	private bool m_Limitted;

	public int rowOffset;

	public EWorldBasicType BasicType => (EWorldBasicType)basicType;

	public EWorldObjectType ObjectType => (EWorldObjectType)objectType;

	public int DynamicLimitCount
	{
		get
		{
			if (!m_Limitted)
			{
				if (getLimit.Count >= 2 && getLimit.get_Item(1) > 0)
				{
					m_DynamicLimitCount = (byte)getLimit.get_Item(1);
				}
				m_Limitted = true;
			}
			return m_DynamicLimitCount;
		}
	}

	public int id => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_spawner", TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 2);

	public float scale => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetFloat(rowOffset, 3);

	public int basicType => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 4);

	public int objectType => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 5);

	public string openBoxReward => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString openBoxRewardVStr => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 6);

	public int resourceId => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> spawnerReborn => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 8));

	public string refreshCondition => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString refreshConditionVStr => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 9);

	public int property => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 10);

	public int aiTree => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 11);

	public int blueprint => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 12);

	public int fsm => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> interactOps => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 14));

	public string interactParams => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString interactParamsVStr => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 15);

	public int weight => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 16);

	public int worldDifficultyObjLevel => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 17);

	public float disappearTime => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetFloat(rowOffset, 18);

	public float objHeight => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetFloat(rowOffset, 19);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 20));

	public int sievingType => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 21);

	public string scanIcon => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString scanIconVStr => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 22);

	public int scanEleType => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 23);

	public int entityTip => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 24);

	public float aoiRange => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetFloat(rowOffset, 25);

	public List<int> getLimit => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 26));

	public Dictionary<string, string> expandParams => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 27));

	public bool aoiHeight => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetBool(rowOffset, 28);

	public int collisionType => TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetInt(rowOffset, 29);

	public List<int> damageSourceElements => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance().GetVString(rowOffset, 30));

	public List<int> GetIneractOps()
	{
		return interactOps;
	}

	public List<List<string>> GetIneractParams()
	{
		return Singleton<TableMgr>.Instance.GetListListStr(interactParamsVStr);
	}

	public EWorldObjectType GetObjectType()
	{
		return (EWorldObjectType)objectType;
	}

	public string GetExpandParam(string key)
	{
		if (expandParams.TryGetValue(key, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public static bool operator ==(TDWorldSpawner left, TDWorldSpawner right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldSpawner left, TDWorldSpawner right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldSpawner? left, TDWorldSpawner? right)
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

	public static bool operator !=(TDWorldSpawner? left, TDWorldSpawner? right)
	{
		return !(left == right);
	}
}
