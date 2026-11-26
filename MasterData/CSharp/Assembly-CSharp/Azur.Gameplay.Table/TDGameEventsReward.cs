using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupIdGather => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int groupId => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetInt(rowOffset, 2);

	public int showType => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("game_events_reward", TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> dropId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 5));

	public string reward => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString rewardVStr => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 6);

	public string rewardShow => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString rewardShowVStr => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 7);

	public string finishCondition => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString finishConditionVStr => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetVString(rowOffset, 8);

	public int para => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetInt(rowOffset, 9);

	public int commonJump => TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDGameEventsReward left, TDGameEventsReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsReward left, TDGameEventsReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsReward? left, TDGameEventsReward? right)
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

	public static bool operator !=(TDGameEventsReward? left, TDGameEventsReward? right)
	{
		return !(left == right);
	}
}
