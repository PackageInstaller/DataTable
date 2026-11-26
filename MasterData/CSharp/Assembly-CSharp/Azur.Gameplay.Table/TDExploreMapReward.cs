using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDExploreMapReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int exploreLevel => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int mapId => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetVString(rowOffset, 3);

	public int exploreGroupId => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetInt(rowOffset, 4);

	public int levelUpExp => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetInt(rowOffset, 5);

	public int scan => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetInt(rowOffset, 6);

	public int systemUnlock => TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString systemUnlockText => Singleton<TableMgr>.Instance.GetLangStr("explore_map_reward", TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] systemUnlockIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().GetVString(rowOffset, 9));

	public string GetSystemUnlockIcon()
	{
		if (systemUnlock <= 0)
		{
			return string.Empty;
		}
		TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemUnlock, showErrorTips: false);
		if (data.rowOffset <= 0)
		{
			return string.Empty;
		}
		return GetFirstResource(data.icon);
	}

	private static string GetFirstResource(IReadOnlyList<string> values)
	{
		if (values == null || values.Count <= 0 || string.IsNullOrEmpty(values.get_Item(0)))
		{
			return string.Empty;
		}
		return values.get_Item(0);
	}

	public static bool operator ==(TDExploreMapReward left, TDExploreMapReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExploreMapReward left, TDExploreMapReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExploreMapReward? left, TDExploreMapReward? right)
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

	public static bool operator !=(TDExploreMapReward? left, TDExploreMapReward? right)
	{
		return !(left == right);
	}
}
