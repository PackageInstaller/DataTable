using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ClimbTowerDataContainerBase : IClimbTowerDataContainerBase
{
	protected ClimbTowerDataSectionBase m_dsBase;

	public void _0024ytc(ClimbTowerDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public int _0024kWe()
	{
		return m_dsBase.m_climbTowerActivityId;
	}

	public void _0024KWe(int p1)
	{
		m_dsBase.m_climbTowerActivityId = p1;
		m_dsBase._0024wHd();
	}

	public void _0024lWe()
	{
		m_dsBase.m_climbTowerGlobalGameInfo.Clear();
		m_dsBase.m_climbTowerSingleGameInfos.Clear();
		m_dsBase.m_talentInfo._0024qhb();
		m_dsBase._0024wHd();
	}

	public IEnumerable<ClimbTowerSingleGameInfo> _0024LWe()
	{
		return m_dsBase.m_climbTowerSingleGameInfos;
	}

	public void _0024mWe(ClimbTowerSingleGameInfo p1)
	{
		if (_0024nWe(p1.TowerId) != null)
		{
			DebugUtility._0024WDb("AddClimbTowerGame failed, towerId duplicate,ID={0}", p1.TowerId);
		}
		else
		{
			m_dsBase.m_climbTowerSingleGameInfos.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024MWe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			m_dsBase.m_climbTowerSingleGameInfos.Remove(climbTowerSingleGameInfo);
			m_dsBase._0024wHd();
		}
	}

	public ClimbTowerSingleGameInfo _0024nWe(int p1)
	{
		return m_dsBase.m_climbTowerSingleGameInfos.Find((ClimbTowerSingleGameInfo climbTowerSingleGameInfo) => climbTowerSingleGameInfo.TowerId == p1);
	}

	public ClimbTowerGlobalGameInfo _0024Ytc(int p1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = m_dsBase.m_climbTowerGlobalGameInfo.Find((ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo2) => climbTowerGlobalGameInfo2.TowerId == p1);
		if (climbTowerGlobalGameInfo == null)
		{
			climbTowerGlobalGameInfo = new ClimbTowerGlobalGameInfo
			{
				TowerId = p1
			};
			m_dsBase.m_climbTowerGlobalGameInfo.Add(climbTowerGlobalGameInfo);
			m_dsBase._0024wHd();
		}
		return climbTowerGlobalGameInfo;
	}

	public void _0024NWe(int p1, IEnumerable<ClimbTowerWayPointInitInfo> p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Clear();
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.AddRange(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024oWe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Clear();
			m_dsBase._0024wHd();
		}
	}

	public bool _0024OWe(int p1, int p2, int p3)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo == null)
		{
			return false;
		}
		ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo = climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Find((ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo2) => climbTowerWayPointInitInfo2.WayPointId == p2);
		if (climbTowerWayPointInitInfo == null)
		{
			return false;
		}
		climbTowerWayPointInitInfo.InitEventId = p3;
		m_dsBase._0024wHd();
		return true;
	}

	public void _0024pWe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.CurrWayPointId = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024PWe(int p1, ClimbTowerEventInfo p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024qWe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			ClimbTowerTreasureCardInfo climbTowerTreasureCardInfo = climbTowerSingleGameInfo.TreasureCardInfos.FirstOrDefault((ClimbTowerTreasureCardInfo climbTowerTreasureCardInfo2) => climbTowerTreasureCardInfo2.TreasureId == p2);
			if (climbTowerTreasureCardInfo != null)
			{
				climbTowerTreasureCardInfo.TreasureCount++;
			}
			else
			{
				climbTowerTreasureCardInfo = new ClimbTowerTreasureCardInfo
				{
					TreasureId = p2,
					TreasureCount = 1
				};
				climbTowerSingleGameInfo.TreasureCardInfos.Add(climbTowerTreasureCardInfo);
			}
			m_dsBase._0024wHd();
		}
	}

	public void _0024QWe(int p1, CurrencyType p2, int p3)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo == null || p3 == 0)
		{
			return;
		}
		int num = _0024rWe(p1, p2);
		if (p3 > 0)
		{
			num = ((num <= 0 || int.MaxValue - num >= p3) ? (num + p3) : int.MaxValue);
		}
		else if (p3 < 0)
		{
			num += p3;
			if (num < 0)
			{
				DebugUtility._0024WDb("AddGameCurrencyCount invalid, towerId={0} currency={1} oldCount={2}", p1, p2, num);
				num = 0;
			}
		}
		if (!climbTowerSingleGameInfo.Currencies.ContainsKey(p2))
		{
			climbTowerSingleGameInfo.Currencies.Add(p2, num);
		}
		else
		{
			climbTowerSingleGameInfo.Currencies.set_Item(p2, num);
		}
		m_dsBase._0024wHd();
	}

	public int _0024rWe(int p1, CurrencyType p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo == null)
		{
			return 0;
		}
		int value = 0;
		climbTowerSingleGameInfo.Currencies.TryGetValue(p2, out value);
		return value;
	}

	public void _0024RWe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.CurrEventInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo.IsCompleted = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024sWe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.CurrEventInfo != null && !climbTowerSingleGameInfo.CurrEventInfo.TreasureCardStoreItems.Contains(p2))
		{
			climbTowerSingleGameInfo.CurrEventInfo.TreasureCardStoreItems.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024SWe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null && !climbTowerSingleGameInfo.CompletedEventIds.Contains(p2))
		{
			climbTowerSingleGameInfo.CompletedEventIds.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024tWe(int p1, int p2)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024Ytc(p1);
		if (climbTowerGlobalGameInfo != null && climbTowerGlobalGameInfo.UnlockedDifficulty < p2)
		{
			climbTowerGlobalGameInfo.UnlockedDifficulty = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024TWe(int p1, int p2)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024Ytc(p1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.UnlockedDifficulty = p2;
			m_dsBase._0024wHd();
		}
	}

	public int _0024uWe(int p1)
	{
		return _0024Ytc(p1)?.UnlockedDifficulty ?? 0;
	}

	public void _0024UWe(int p1, int p2, int p3)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024Ytc(p1);
		if (climbTowerGlobalGameInfo != null)
		{
			int value = 0;
			if (!climbTowerGlobalGameInfo.EventCompletedCountRecord.TryGetValue(p2, out value))
			{
				climbTowerGlobalGameInfo.EventCompletedCountRecord.Add(p2, p3);
			}
			else
			{
				climbTowerGlobalGameInfo.EventCompletedCountRecord.set_Item(p2, value + p3);
			}
			m_dsBase._0024wHd();
		}
	}

	public int _0024vWe(int p1, int p2)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024Ytc(p1);
		if (climbTowerGlobalGameInfo == null)
		{
			return 0;
		}
		int value = 0;
		climbTowerGlobalGameInfo.EventCompletedCountRecord.TryGetValue(p2, out value);
		return value;
	}

	public void _0024VWe(int p1, int p2)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024Ytc(p1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.DailyChallengeCount += p2;
			if (climbTowerGlobalGameInfo.DailyChallengeCount < 0)
			{
				DebugUtility._0024wDb("AddTowerDailyChallengeCount, DailyChallengeCount={0}", climbTowerGlobalGameInfo.DailyChallengeCount);
				climbTowerGlobalGameInfo.DailyChallengeCount = 0;
			}
			m_dsBase._0024wHd();
		}
	}

	public int _0024wWe(int p1)
	{
		return _0024Ytc(p1)?.DailyChallengeCount ?? 0;
	}

	public List<int> _0024WWe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return climbTowerSingleGameInfo.DeadCharIds;
	}

	public void _0024xWe(int p1, IEnumerable<int> p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo == null)
		{
			return;
		}
		foreach (int item in p2)
		{
			if (!climbTowerSingleGameInfo.DeadCharIds.Contains(item))
			{
				climbTowerSingleGameInfo.DeadCharIds.Add(item);
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024XWe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.DeadCharIds.Remove(p2))
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024yWe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.WayPointRoute.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024YWe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null && !climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Contains(p2))
		{
			climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024zWe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Clear();
			m_dsBase._0024wHd();
		}
	}

	public List<int> _0024ZWe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return climbTowerSingleGameInfo.NoDuplicateCompletedEventIds;
	}

	public void _0024axe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.BattleCount++;
			m_dsBase._0024wHd();
		}
	}

	public void _0024Axe(int p1, int p2)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.TreasureCardDropRefreshCount = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024bxe(int p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.TreasureCardDropRefreshCount--;
			m_dsBase._0024wHd();
		}
	}

	public void _0024Bxe(int p1, int p2, int p3)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024nWe(p1);
		if (climbTowerSingleGameInfo != null)
		{
			if (climbTowerSingleGameInfo.DisplayItems.TryGetValue(p2, out var value))
			{
				climbTowerSingleGameInfo.DisplayItems.set_Item(p2, value + p3);
			}
			else
			{
				climbTowerSingleGameInfo.DisplayItems.Add(p2, p3);
			}
			m_dsBase._0024wHd();
		}
	}

	public int _0024cxe(int p1)
	{
		return _0024Ytc(p1)?.FinishCount ?? 0;
	}

	public void _0024Cxe(int p1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024Ytc(p1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.FinishCount++;
			m_dsBase._0024wHd();
		}
	}

	public void _0024dxe(int p1, int p2)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024Ytc(p1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.FinishCount = p2;
			m_dsBase._0024wHd();
		}
	}

	public int _0024Dxe()
	{
		return m_dsBase.m_talentInfo.TalentPoints;
	}

	public void _0024exe(int p1)
	{
		m_dsBase.m_talentInfo.TalentPoints = p1;
		m_dsBase._0024wHd();
	}

	public void _0024Exe(int p1)
	{
		m_dsBase.m_talentInfo.TalentPoints += p1;
		m_dsBase._0024wHd();
	}

	public int _0024fxe()
	{
		return m_dsBase.m_talentInfo.UsedTalentPoints;
	}

	public void _0024Fxe(int p1)
	{
		if (p1 > 0)
		{
			m_dsBase.m_talentInfo.UsedTalentPoints += p1;
			m_dsBase._0024wHd();
		}
	}

	public int _0024gxe()
	{
		return m_dsBase.m_talentInfo.TotalGotTalentPoints;
	}

	public IEnumerable<int> _0024Gxe()
	{
		return m_dsBase.m_talentInfo.UnlockedIds;
	}

	public bool _0024hxe(int p1)
	{
		return m_dsBase.m_talentInfo.UnlockedIds.Contains(p1);
	}

	public void _0024Hxe(int p1, int p2)
	{
		if (p1 != 0)
		{
			m_dsBase.m_talentInfo.UnlockedIds.Remove(p1);
		}
		m_dsBase.m_talentInfo.UnlockedIds.Add(p2);
		m_dsBase._0024wHd();
	}

	public void _0024ixe()
	{
		m_dsBase.m_talentInfo._0024qhb();
		m_dsBase._0024wHd();
	}
}
