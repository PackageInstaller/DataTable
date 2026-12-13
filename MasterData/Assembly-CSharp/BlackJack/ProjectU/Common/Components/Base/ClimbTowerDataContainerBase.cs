using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ClimbTowerDataContainerBase : IClimbTowerDataContainerBase
{
	protected ClimbTowerDataSectionBase m_dsBase;

	public void _0024mOc(ClimbTowerDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024bpe()
	{
		return m_dsBase.m_climbTowerActivityId;
	}

	public void _0024Bpe(int _1)
	{
		m_dsBase.m_climbTowerActivityId = _1;
		m_dsBase._0024scd();
	}

	public void _0024cpe()
	{
		m_dsBase.m_climbTowerGlobalGameInfo.Clear();
		m_dsBase.m_climbTowerSingleGameInfos.Clear();
		m_dsBase.m_talentInfo._0024HGb();
		m_dsBase._0024scd();
	}

	public IEnumerable<ClimbTowerSingleGameInfo> _0024Cpe()
	{
		return m_dsBase.m_climbTowerSingleGameInfos;
	}

	public void _0024dpe(ClimbTowerSingleGameInfo _1)
	{
		if (_0024epe(_1.TowerId) != null)
		{
			DebugUtility._0024Pdb("AddClimbTowerGame failed, towerId duplicate,ID={0}", _1.TowerId);
		}
		else
		{
			m_dsBase.m_climbTowerSingleGameInfos.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024Dpe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			m_dsBase.m_climbTowerSingleGameInfos.Remove(climbTowerSingleGameInfo);
			m_dsBase._0024scd();
		}
	}

	public ClimbTowerSingleGameInfo _0024epe(int _1)
	{
		return m_dsBase.m_climbTowerSingleGameInfos.Find((ClimbTowerSingleGameInfo climbTowerSingleGameInfo) => climbTowerSingleGameInfo.TowerId == _1);
	}

	public ClimbTowerGlobalGameInfo _0024MOc(int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = m_dsBase.m_climbTowerGlobalGameInfo.Find((ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo2) => climbTowerGlobalGameInfo2.TowerId == _1);
		if (climbTowerGlobalGameInfo == null)
		{
			climbTowerGlobalGameInfo = new ClimbTowerGlobalGameInfo
			{
				TowerId = _1
			};
			m_dsBase.m_climbTowerGlobalGameInfo.Add(climbTowerGlobalGameInfo);
			m_dsBase._0024scd();
		}
		return climbTowerGlobalGameInfo;
	}

	public void _0024Epe(int _1, IEnumerable<ClimbTowerWayPointInitInfo> _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Clear();
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.AddRange(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024fpe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Clear();
			m_dsBase._0024scd();
		}
	}

	public bool _0024Fpe(int _1, int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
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
		m_dsBase._0024scd();
		return true;
	}

	public void _0024gpe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.CurrWayPointId = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024Gpe(int _1, ClimbTowerEventInfo _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024hpe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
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
			m_dsBase._0024scd();
		}
	}

	public void _0024Hpe(int _1, CurrencyType _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo == null || _1 == 0)
		{
			return;
		}
		int num = _0024ipe(_1, _1);
		if (_1 > 0)
		{
			num = ((num <= 0 || int.MaxValue - num >= _1) ? (num + _1) : int.MaxValue);
		}
		else if (_1 < 0)
		{
			num += _1;
			if (num < 0)
			{
				DebugUtility._0024Pdb("AddGameCurrencyCount invalid, towerId={0} currency={1} oldCount={2}", _1, _1, num);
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
		m_dsBase._0024scd();
	}

	public int _0024ipe(int _1, CurrencyType _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return 0;
		}
		int value = 0;
		climbTowerSingleGameInfo.Currencies.TryGetValue(_1, out value);
		return value;
	}

	public void _0024Ipe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.CurrEventInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo.IsCompleted = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024jpe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.CurrEventInfo != null && !climbTowerSingleGameInfo.CurrEventInfo.TreasureCardStoreItems.Contains(_1))
		{
			climbTowerSingleGameInfo.CurrEventInfo.TreasureCardStoreItems.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024Jpe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null && !climbTowerSingleGameInfo.CompletedEventIds.Contains(_1))
		{
			climbTowerSingleGameInfo.CompletedEventIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024kpe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024MOc(_1);
		if (climbTowerGlobalGameInfo != null && climbTowerGlobalGameInfo.UnlockedDifficulty < _1)
		{
			climbTowerGlobalGameInfo.UnlockedDifficulty = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024Kpe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024MOc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.UnlockedDifficulty = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024lpe(int _1)
	{
		return _0024MOc(_1)?.UnlockedDifficulty ?? 0;
	}

	public void _0024Lpe(int _1, int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024MOc(_1);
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
			m_dsBase._0024scd();
		}
	}

	public int _0024mpe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024MOc(_1);
		if (climbTowerGlobalGameInfo == null)
		{
			return 0;
		}
		int value = 0;
		climbTowerGlobalGameInfo.EventCompletedCountRecord.TryGetValue(_1, out value);
		return value;
	}

	public void _0024Mpe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024MOc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.DailyChallengeCount += _1;
			if (climbTowerGlobalGameInfo.DailyChallengeCount < 0)
			{
				DebugUtility._0024pdb("AddTowerDailyChallengeCount, DailyChallengeCount={0}", climbTowerGlobalGameInfo.DailyChallengeCount);
				climbTowerGlobalGameInfo.DailyChallengeCount = 0;
			}
			m_dsBase._0024scd();
		}
	}

	public int _0024npe(int _1)
	{
		return _0024MOc(_1)?.DailyChallengeCount ?? 0;
	}

	public List<int> _0024Npe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return climbTowerSingleGameInfo.DeadCharIds;
	}

	public void _0024ope(int _1, IEnumerable<int> _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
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
		m_dsBase._0024scd();
	}

	public void _0024Ope(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null && climbTowerSingleGameInfo.DeadCharIds.Remove(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024ppe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.WayPointRoute.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024Ppe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null && !climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Contains(_1))
		{
			climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024qpe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.NoDuplicateCompletedEventIds.Clear();
			m_dsBase._0024scd();
		}
	}

	public List<int> _0024Qpe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return climbTowerSingleGameInfo.NoDuplicateCompletedEventIds;
	}

	public void _0024rpe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.BattleCount++;
			m_dsBase._0024scd();
		}
	}

	public void _0024Rpe(int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.TreasureCardDropRefreshCount = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024spe(int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
		if (climbTowerSingleGameInfo != null)
		{
			climbTowerSingleGameInfo.TreasureCardDropRefreshCount--;
			m_dsBase._0024scd();
		}
	}

	public void _0024Spe(int _1, int _1, int _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = _0024epe(_1);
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
			m_dsBase._0024scd();
		}
	}

	public int _0024tpe(int _1)
	{
		return _0024MOc(_1)?.FinishCount ?? 0;
	}

	public void _0024Tpe(int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024MOc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.FinishCount++;
			m_dsBase._0024scd();
		}
	}

	public void _0024upe(int _1, int _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = _0024MOc(_1);
		if (climbTowerGlobalGameInfo != null)
		{
			climbTowerGlobalGameInfo.FinishCount = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024Upe()
	{
		return m_dsBase.m_talentInfo.TalentPoints;
	}

	public void _0024vpe(int _1)
	{
		m_dsBase.m_talentInfo.TalentPoints = _1;
		m_dsBase._0024scd();
	}

	public void _0024Vpe(int _1)
	{
		m_dsBase.m_talentInfo.TalentPoints += _1;
		m_dsBase._0024scd();
	}

	public int _0024wpe()
	{
		return m_dsBase.m_talentInfo.UsedTalentPoints;
	}

	public void _0024Wpe(int _1)
	{
		if (_1 > 0)
		{
			m_dsBase.m_talentInfo.UsedTalentPoints += _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024xpe()
	{
		return m_dsBase.m_talentInfo.TotalGotTalentPoints;
	}

	public IEnumerable<int> _0024Xpe()
	{
		return m_dsBase.m_talentInfo.UnlockedIds;
	}

	public bool _0024ype(int _1)
	{
		return m_dsBase.m_talentInfo.UnlockedIds.Contains(_1);
	}

	public void _0024Ype(int _1, int _1)
	{
		if (_1 != 0)
		{
			m_dsBase.m_talentInfo.UnlockedIds.Remove(_1);
		}
		m_dsBase.m_talentInfo.UnlockedIds.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024zpe()
	{
		m_dsBase.m_talentInfo._0024HGb();
		m_dsBase._0024scd();
	}
}
