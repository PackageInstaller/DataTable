using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ClimbTowerDataContainerBase : IClimbTowerDataContainerBase
{
	protected ClimbTowerDataSectionBase m_dsBase;

	public void _0024eSc(ClimbTowerDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024vve()
	{
		return m_dsBase.m_climbTowerActivityId;
	}

	public void _0024Vve(int _1)
	{
		m_dsBase.m_climbTowerActivityId = _1;
		m_dsBase._0024uGd();
	}

	public void _0024wve()
	{
		m_dsBase.m_climbTowerGlobalGameInfo.Clear();
		m_dsBase.m_climbTowerSingleGameInfos.Clear();
		m_dsBase.m_talentInfo._0024kGb();
		m_dsBase._0024uGd();
	}

	public IEnumerable<ClimbTowerSingleGameInfo> _0024Wve()
	{
		return m_dsBase.m_climbTowerSingleGameInfos;
	}

	public void _0024xve(ClimbTowerSingleGameInfo _1)
	{
		if (_0024yve(_1.TowerId) != null)
		{
			DebugUtility._0024rdb("AddClimbTowerGame failed, towerId duplicate,ID={0}", _1.TowerId);
		}
		else
		{
			m_dsBase.m_climbTowerSingleGameInfos.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024Xve(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			m_dsBase.m_climbTowerSingleGameInfos.Remove(climbTowerSingleGameInfo);
			m_dsBase._0024uGd();
		}
	}

	public ClimbTowerSingleGameInfo _0024yve(int _1)
	{
		return m_dsBase.m_climbTowerSingleGameInfos.Find((ClimbTowerSingleGameInfo climbTowerSingleGameInfo) => climbTowerSingleGameInfo.TowerId == _1);
	}

	public ClimbTowerGlobalGameInfo _0024ESc(int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = m_dsBase.m_climbTowerGlobalGameInfo.Find((ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo2) => climbTowerGlobalGameInfo2.TowerId == _1);
		if (climbTowerGlobalGameInfo == null)
		{
			climbTowerGlobalGameInfo = new ClimbTowerGlobalGameInfo
			{
				TowerId = _1
			};
			m_dsBase.m_climbTowerGlobalGameInfo.Add(climbTowerGlobalGameInfo);
			m_dsBase._0024uGd();
		}
		return climbTowerGlobalGameInfo;
	}

	public void _0024Yve(int _1, IEnumerable<ClimbTowerWayPointInitInfo> _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Clear();
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.AddRange(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024zve(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Clear();
			m_dsBase._0024uGd();
		}
	}

	public bool _0024Zve(int _1, int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return false;
		}
		ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo = climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Find((ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo2) => climbTowerWayPointInitInfo2.WayPointId == _1);
		if (climbTowerWayPointInitInfo == null)
		{
			return false;
		}
		climbTowerWayPointInitInfo.InitEventId = _1;
		m_dsBase._0024uGd();
		return true;
	}

	public void _0024aVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.CurrWayPointId = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024AVe(int _1, ClimbTowerEventInfo _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024bVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			ClimbTowerTreasureCardInfo climbTowerTreasureCardInfo = climbTowerSingleGameInfo.TreasureCardInfos.FirstOrDefault((ClimbTowerTreasureCardInfo climbTowerTreasureCardInfo2) => climbTowerTreasureCardInfo2.TreasureId == _1);
			if (climbTowerTreasureCardInfo != null)
			{
				climbTowerTreasureCardInfo.TreasureCount++;
			}
			else
			{
				climbTowerTreasureCardInfo = new ClimbTowerTreasureCardInfo
				{
					TreasureId = _1,
					TreasureCount = 1
				};
				climbTowerSingleGameInfo.TreasureCardInfos.Add(climbTowerTreasureCardInfo);
			}
			m_dsBase._0024uGd();
		}
	}

	public void _0024BVe(int _1, CurrencyType _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo == null || _1 == 0)
		{
			return;
		}
		int num = _0024cVe(_1, _1);
		if (_1 > 0)
		{
			num = ((num <= 0 || int.MaxValue - num >= _1) ? (num + _1) : int.MaxValue);
		}
		else if (_1 < 0)
		{
			num += _1;
			if (num < 0)
			{
				DebugUtility._0024rdb("AddGameCurrencyCount invalid, towerId={0} currency={1} oldCount={2}", _1, _1, num);
				num = 0;
			}
		}
		if (!climbTowerSingleGameInfo.Currencies.ContainsKey(_1))
		{
			climbTowerSingleGameInfo.Currencies.Add(_1, num);
		}
		else
		{
			climbTowerSingleGameInfo.Currencies.set_Item(_1, num);
		}
		m_dsBase._0024uGd();
	}

	public int _0024cVe(int _1, CurrencyType _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return 0;
		}
		int value = 0;
		climbTowerSingleGameInfo.Currencies.TryGetValue(_1, out value);
		return value;
	}

	public void _0024CVe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.CurrEventInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo.IsCompleted = true;
			m_dsBase._0024uGd();
		}
	}

	public void _0024dVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.CurrEventInfo != null && !climbTowerSingleGameInfo.CurrEventInfo.TreasureCardStoreItems.Contains(_1))
		{
			climbTowerSingleGameInfo.CurrEventInfo.TreasureCardStoreItems.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024DVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null && !climbTowerSingleGameInfo.CompletedEventIds.Contains(_1))
		{
			climbTowerSingleGameInfo.CompletedEventIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024eVe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024ESc(_1);
		if (climbTowerGlobalGameInfo != null && climbTowerGlobalGameInfo.UnlockedDifficulty < _1)
		{
			climbTowerGlobalGameInfo.UnlockedDifficulty = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024EVe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024ESc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.UnlockedDifficulty = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024fVe(int _1)
	{
		return _0024ESc(_1)?.UnlockedDifficulty ?? 0;
	}

	public void _0024FVe(int _1, int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024ESc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			int value = 0;
			if (!climbTowerGlobalGameInfo.EventCompletedCountRecord.TryGetValue(_1, out value))
			{
				climbTowerGlobalGameInfo.EventCompletedCountRecord.Add(_1, _1);
			}
			else
			{
				climbTowerGlobalGameInfo.EventCompletedCountRecord.set_Item(_1, value + _1);
			}
			m_dsBase._0024uGd();
		}
	}

	public int _0024gVe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024ESc(_1);
		if (climbTowerGlobalGameInfo == null)
		{
			return 0;
		}
		int value = 0;
		climbTowerGlobalGameInfo.EventCompletedCountRecord.TryGetValue(_1, out value);
		return value;
	}

	public void _0024GVe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024ESc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.DailyChallengeCount += _1;
			if (climbTowerGlobalGameInfo.DailyChallengeCount < 0)
			{
				DebugUtility._0024Qdb("AddTowerDailyChallengeCount, DailyChallengeCount={0}", climbTowerGlobalGameInfo.DailyChallengeCount);
				climbTowerGlobalGameInfo.DailyChallengeCount = 0;
			}
			m_dsBase._0024uGd();
		}
	}

	public int _0024hVe(int _1)
	{
		return _0024ESc(_1)?.DailyChallengeCount ?? 0;
	}

	public List<int> _0024HVe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return climbTowerSingleGameInfo.DeadCharIds;
	}

	public void _0024iVe(int _1, IEnumerable<int> _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			if (!climbTowerSingleGameInfo.DeadCharIds.Contains(item))
			{
				climbTowerSingleGameInfo.DeadCharIds.Add(item);
			}
		}
		m_dsBase._0024uGd();
	}

	public void _0024IVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.DeadCharIds.Remove(_1))
		{
			m_dsBase._0024uGd();
		}
	}

	public void _0024jVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.WayPointRoute.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024JVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null && !climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Contains(_1))
		{
			climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024kVe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Clear();
			m_dsBase._0024uGd();
		}
	}

	public List<int> _0024KVe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return climbTowerSingleGameInfo.NoDuplicateCompletedEventIds;
	}

	public void _0024lVe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.BattleCount++;
			m_dsBase._0024uGd();
		}
	}

	public void _0024LVe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.TreasureCardDropRefreshCount = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024mVe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.TreasureCardDropRefreshCount--;
			m_dsBase._0024uGd();
		}
	}

	public void _0024MVe(int _1, int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024yve(_1);
		if (climbTowerSingleGameInfo != null)
		{
			if (climbTowerSingleGameInfo.DisplayItems.TryGetValue(_1, out var value))
			{
				climbTowerSingleGameInfo.DisplayItems.set_Item(_1, value + _1);
			}
			else
			{
				climbTowerSingleGameInfo.DisplayItems.Add(_1, _1);
			}
			m_dsBase._0024uGd();
		}
	}

	public int _0024nVe(int _1)
	{
		return _0024ESc(_1)?.FinishCount ?? 0;
	}

	public void _0024NVe(int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024ESc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.FinishCount++;
			m_dsBase._0024uGd();
		}
	}

	public void _0024oVe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024ESc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.FinishCount = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024OVe()
	{
		return m_dsBase.m_talentInfo.TalentPoints;
	}

	public void _0024pVe(int _1)
	{
		m_dsBase.m_talentInfo.TalentPoints = _1;
		m_dsBase._0024uGd();
	}

	public void _0024PVe(int _1)
	{
		m_dsBase.m_talentInfo.TalentPoints += _1;
		m_dsBase._0024uGd();
	}

	public int _0024qVe()
	{
		return m_dsBase.m_talentInfo.UsedTalentPoints;
	}

	public void _0024QVe(int _1)
	{
		if (_1 > 0)
		{
			m_dsBase.m_talentInfo.UsedTalentPoints += _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024rVe()
	{
		return m_dsBase.m_talentInfo.TotalGotTalentPoints;
	}

	public IEnumerable<int> _0024RVe()
	{
		return m_dsBase.m_talentInfo.UnlockedIds;
	}

	public bool _0024sVe(int _1)
	{
		return m_dsBase.m_talentInfo.UnlockedIds.Contains(_1);
	}

	public void _0024SVe(int _1, int _1)
	{
		if (_1 != 0)
		{
			m_dsBase.m_talentInfo.UnlockedIds.Remove(_1);
		}
		m_dsBase.m_talentInfo.UnlockedIds.Add(_1);
		m_dsBase._0024uGd();
	}

	public void _0024tVe()
	{
		m_dsBase.m_talentInfo._0024kGb();
		m_dsBase._0024uGd();
	}
}
