using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public static class CollectTechTipHelper
{
	private const string WordsKey = "home_technology_hint";

	private const string GameTplKey = "HOME_TECHNOLOGY_COLLECTION_HINT";

	private const string LocalDayKey = "CollectTechTip_Day";

	private const string LocalCountKey = "CollectTechTip_Count";

	public static void TryShow()
	{
		if (CanShowByDailyLimit(out var todayCount) && HasUpgradeableCollectionToolRarityTech())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("home_technology_hint"), isWordsKey: false, null, 2.5f);
			SaveDailyCount(todayCount + 1);
		}
	}

	private static bool CanShowByDailyLimit(out int todayCount)
	{
		todayCount = 0;
		int intVal = TDGameTable.GetData("HOME_TECHNOLOGY_COLLECTION_HINT").intVal;
		if (intVal <= 0)
		{
			return false;
		}
		todayCount = GetTodayCount();
		return todayCount < intVal;
	}

	private static int GetTodayCount()
	{
		ulong localUlongVal = GameUtil.GetLocalUlongVal("CollectTechTip_Day", 0uL);
		if (localUlongVal == 0L)
		{
			return 0;
		}
		if (!TimeUtility.IsSameBusinessDay(TimeUtility.TimestampToDateTime(TimeUtility.NowServer), TimeUtility.TimestampToDateTime(localUlongVal)))
		{
			return 0;
		}
		return GameUtil.GetLocalIntVal("CollectTechTip_Count");
	}

	private static void SaveDailyCount(int count)
	{
		GameUtil.SetLocalValue("CollectTechTip_Day", (ulong)TimeUtility.NowServer);
		GameUtil.SetLocalValue("CollectTechTip_Count", count);
	}

	private static bool HasUpgradeableCollectionToolRarityTech()
	{
		TechnologyStore store = TechnologyStore.GetStore();
		if (store == null || !store.IsTechnolotyUnlock())
		{
			return false;
		}
		int technologyPoint = store.TechnologyPoint;
		int buffId = 5027;
		foreach (KeyValuePair<int, TDHomeTechnology> item in TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance())
		{
			TDHomeTechnology value = item.Value;
			if (value.id == 0 || value.buffId == null || !ContainsBuffId(value.buffId, buffId))
			{
				continue;
			}
			int type = value.type;
			int level = value.level;
			int curTechnologyLevelById = store.getCurTechnologyLevelById(type);
			if (curTechnologyLevelById < level && (value.unlockCondi1 == null || value.unlockCondi1.Count <= 0 || AzurWorld.ConditionMgr.CheckCond(value.unlockCondi1)))
			{
				int num = CalcNeedPoint(store, type, curTechnologyLevelById, level);
				if (technologyPoint >= num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static int CalcNeedPoint(TechnologyStore store, int treeId, int curLevel, int targetLevel)
	{
		int num = 0;
		for (int i = curLevel + 1; i <= targetLevel; i++)
		{
			int technologyTplId = store.GetTechnologyTplId(treeId, i);
			if (technologyTplId > 0)
			{
				TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId);
				if (data.id != 0)
				{
					num += data.point;
				}
			}
		}
		HashSet<int> hashSet = AzurCollectionPool<HashSet<int>, int>.Get();
		try
		{
			return num + CalcPrereqNeedPoint(store, treeId, hashSet);
		}
		finally
		{
			AzurCollectionPool<HashSet<int>, int>.Release(hashSet);
		}
	}

	private static int CalcPrereqNeedPoint(TechnologyStore store, int treeId, HashSet<int> visited)
	{
		if (!visited.Add(treeId))
		{
			return 0;
		}
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(treeId);
		if (data.id == 0 || data.pretechnologyTypeId == null)
		{
			return 0;
		}
		int num = 0;
		List<int> pretechnologyTypeId = data.pretechnologyTypeId;
		for (int i = 0; i < pretechnologyTypeId.Count; i++)
		{
			int num2 = pretechnologyTypeId.get_Item(i);
			if (num2 <= 0 || store.getCurTechnologyLevelById(num2) > 0)
			{
				continue;
			}
			int technologyTplId = store.GetTechnologyTplId(num2, 1);
			if (technologyTplId > 0)
			{
				TDHomeTechnology data2 = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId);
				if (data2.id != 0)
				{
					num += data2.point;
				}
			}
			num += CalcPrereqNeedPoint(store, num2, visited);
		}
		return num;
	}

	private static bool ContainsBuffId(List<int> buffIds, int buffId)
	{
		for (int i = 0; i < buffIds.Count; i++)
		{
			if (buffIds.get_Item(i) == buffId)
			{
				return true;
			}
		}
		return false;
	}
}
