using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonWeekly
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_weekly", TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 1));

	public int dungeongroup => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetInt(rowOffset, 2);

	public int difficulty => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString recommendedlevel => Singleton<TableMgr>.Instance.GetLangStr("dungeon_weekly", TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] weeklyicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] bossIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] bossBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] singleBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 8));

	public int sortId => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetInt(rowOffset, 9);

	public int dungeonId => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetInt(rowOffset, 10);

	public string rewardShow => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString rewardShowVStr => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 11);

	public List<int> challengeReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 12));

	public string starRewardShow1 => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString starRewardShow1VStr => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 13);

	public string starRewardShow2 => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString starRewardShow2VStr => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 14);

	public string starRewardShow3 => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString starRewardShow3VStr => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 15);

	public string taskUnlock => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString taskUnlockVStr => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 16);

	public List<List<int>> stamina => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 17));

	public string[] multBack => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 18));

	public string[] multPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 19));

	public string[] recruitPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().GetVString(rowOffset, 20));

	public List<List<int>> GetUnlockCondition()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(taskUnlockVStr);
	}

	public static bool operator ==(TDDungeonWeekly left, TDDungeonWeekly right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonWeekly left, TDDungeonWeekly right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonWeekly? left, TDDungeonWeekly? right)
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

	public static bool operator !=(TDDungeonWeekly? left, TDDungeonWeekly? right)
	{
		return !(left == right);
	}
}
