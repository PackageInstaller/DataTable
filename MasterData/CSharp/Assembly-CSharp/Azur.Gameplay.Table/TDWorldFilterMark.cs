using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.MapManager;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldFilterMark
{
	public int rowOffset;

	public List<List<int>> RewardShow => rewardShow;

	public int id => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_filter_mark", TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 1));

	public int markType => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 2);

	public int bossType => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 3);

	public int specialType => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 4);

	public int worldId => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 5);

	public int worldmapId => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 6);

	public int showIf => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 8));

	public int playableFinishPerform => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 9);

	public string[] iconBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString des => Singleton<TableMgr>.Instance.GetLangStr("world_filter_mark", TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 11));

	public int posId => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 12);

	public int bossPosId => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 13);

	public List<List<int>> rewardShow => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 14));

	public float angle => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetFloat(rowOffset, 15);

	public int param => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 16);

	public string[] mapMaskIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 17));

	public int mapMaskLock => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 18);

	public string unlockCondition => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString unlockConditionVStr => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetVString(rowOffset, 19);

	public int trackType => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 20);

	public int switchLockMark => TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().GetInt(rowOffset, 21);

	public static int GetSceneIdByType(HashSet<int> ignoreSceneIds, mapSievingType type)
	{
		foreach (KeyValuePair<int, TDWorldFilterMark> item in TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance())
		{
			TDWorldFilterMark value = item.Value;
			if (value.markType == (int)type && value.showIf == 0 && !ignoreSceneIds.Contains(value.worldId))
			{
				return value.worldId;
			}
		}
		return 0;
	}

	public static bool operator ==(TDWorldFilterMark left, TDWorldFilterMark right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldFilterMark left, TDWorldFilterMark right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldFilterMark? left, TDWorldFilterMark? right)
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

	public static bool operator !=(TDWorldFilterMark? left, TDWorldFilterMark? right)
	{
		return !(left == right);
	}
}
