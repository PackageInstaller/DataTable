using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsSpecialReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("game_events_special_reward", TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetVString(rowOffset, 2));

	public string reward => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetVString(rowOffset, 3);

	public string rewardShow => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardShowVStr => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetVString(rowOffset, 4);

	public string finishCondition => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString finishConditionVStr => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetVString(rowOffset, 5);

	public int para => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetInt(rowOffset, 6);

	public int commonJump => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetInt(rowOffset, 7);

	public int isKeyReward => TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDGameEventsSpecialReward left, TDGameEventsSpecialReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsSpecialReward left, TDGameEventsSpecialReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsSpecialReward? left, TDGameEventsSpecialReward? right)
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

	public static bool operator !=(TDGameEventsSpecialReward? left, TDGameEventsSpecialReward? right)
	{
		return !(left == right);
	}
}
