using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueActivity
{
	public int rowOffset;

	public TDRogueTurn turn => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetData(turnId);

	public List<List<int>> rewardDisplayList => GetRewardDisplayList();

	public List<List<int>> firstPassRewardList => GetFirstPassRewardDisplayList();

	public List<int> enemyList => enemy;

	public int id => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetInt(rowOffset, 0);

	public int mode => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetInt(rowOffset, 1);

	public int turnId => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetInt(rowOffset, 2);

	public int difficulty => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetInt(rowOffset, 3);

	public int prelevel => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetInt(rowOffset, 4);

	public string unlockCondition => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString unlockConditionVStr => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 5);

	public LangString lockTips => Singleton<TableMgr>.Instance.GetLangStr("rogue_activity", TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("rogue_activity", TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString difficultDec => Singleton<TableMgr>.Instance.GetLangStr("rogue_activity", TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> initialEffectDetails => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 9));

	public List<LangString> buffDec => Singleton<TableMgr>.Instance.GetListLangStr("rogue_activity", TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> buffId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 11));

	public string[] rogueMapLeft => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 12));

	public int linerender => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> enemy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetVString(rowOffset, 14));

	public int levelPath => TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance().GetInt(rowOffset, 15);

	public TDRogueReward GetReward()
	{
		if (turn == default(TDRogueTurn))
		{
			return default;
		}
		int rewardGroupId = turn.rewardGroupId;
		foreach (KeyValuePair<int, TDRogueReward> item in TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance())
		{
			if (item.Value.rewardGroupId == rewardGroupId && item.Value.difficulty == difficulty)
			{
				return item.Value;
			}
		}
		return default;
	}

	public List<List<int>> GetRewardDisplayList()
	{
		TDRogueReward reward = GetReward();
		if (reward == default(TDRogueReward))
		{
			return null;
		}
		return Singleton<TableMgr>.Instance.GetListListInt(reward.rewardDisplayShowVStr);
	}

	public List<List<int>> GetFirstPassRewardDisplayList()
	{
		TDRogueReward reward = GetReward();
		if (reward == default(TDRogueReward))
		{
			return null;
		}
		return Singleton<TableMgr>.Instance.GetListListInt(reward.firstPassRewardVStr);
	}

	public static bool operator ==(TDRogueActivity left, TDRogueActivity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueActivity left, TDRogueActivity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueActivity? left, TDRogueActivity? right)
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

	public static bool operator !=(TDRogueActivity? left, TDRogueActivity? right)
	{
		return !(left == right);
	}
}
