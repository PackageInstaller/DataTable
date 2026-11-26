using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsRewardGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsRewardGroupTable, TDGameEventsRewardGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_reward_group", TDBaseTable<TDGameEventsRewardGroupTable, TDGameEventsRewardGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int parentid => TDBaseTable<TDGameEventsRewardGroupTable, TDGameEventsRewardGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDGameEventsRewardGroupTable, TDGameEventsRewardGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDGameEventsRewardGroup left, TDGameEventsRewardGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsRewardGroup left, TDGameEventsRewardGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsRewardGroup? left, TDGameEventsRewardGroup? right)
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

	public static bool operator !=(TDGameEventsRewardGroup? left, TDGameEventsRewardGroup? right)
	{
		return !(left == right);
	}
}
