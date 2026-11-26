using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsRewardsGuide
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_rewards_guide", TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 1));

	public int sort => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetInt(rowOffset, 3);

	public string rewardShow => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardShowVStr => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 4);

	public string[] bannerBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_rewards_guide", TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 6));

	public bool buttonGray => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetBool(rowOffset, 7);

	public string moduleShow => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString moduleShowVStr => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 8);

	public string moduleGray => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString moduleGrayVStr => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 9);

	public string modulelock => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString modulelockVStr => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 10);

	public int timelimit => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetInt(rowOffset, 11);

	public int jump => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetInt(rowOffset, 12);

	public int actId => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetInt(rowOffset, 13);

	public string redDotName => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString redDotNameVStr => TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance().GetVString(rowOffset, 14);

	public static bool operator ==(TDGameEventsRewardsGuide left, TDGameEventsRewardsGuide right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsRewardsGuide left, TDGameEventsRewardsGuide right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsRewardsGuide? left, TDGameEventsRewardsGuide? right)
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

	public static bool operator !=(TDGameEventsRewardsGuide? left, TDGameEventsRewardsGuide? right)
	{
		return !(left == right);
	}
}
