using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TianDiJourneyDataContainerBase : ITianDiJourneyDataContainerBase
{
	private TianDiJourneyDataSectionBase _0024sSb;

	public virtual void _0024ofD(TianDiJourneyDataSectionBase _1)
	{
		_0024sSb = _1;
	}

	public List<TianDiJourneyOperationalActivityHistory> _0024GJE()
	{
		return _0024sSb.m_operationalActivityHistoryList;
	}

	public void _0024HJE(int _1)
	{
		_0024sSb.m_operationalActivityHistoryList.RemoveAll((TianDiJourneyOperationalActivityHistory tianDiJourneyOperationalActivityHistory) => tianDiJourneyOperationalActivityHistory.ActivityId == _1);
	}

	public void _0024hJE(TianDiJourneyOperationalActivityHistory _1)
	{
		_0024sSb.m_operationalActivityHistoryList.Add(_1);
	}

	public TianDiJourneyOperationalActivityHistory _0024iJE(int _1)
	{
		foreach (TianDiJourneyOperationalActivityHistory operationalActivityHistory in _0024sSb.m_operationalActivityHistoryList)
		{
			if (operationalActivityHistory.ActivityId == _1)
			{
				return operationalActivityHistory;
			}
		}
		return null;
	}

	public bool _0024JJE(int _1)
	{
		if (_0024sSb.m_activityParticipateSet.Contains(_1))
		{
			return true;
		}
		return false;
	}

	public void _0024kJE(int _1)
	{
		if (!_0024sSb.m_activityParticipateSet.Contains(_1))
		{
			_0024sSb.m_activityParticipateSet.Add(_1);
			_0024sSb._0024uGd();
		}
	}

	public List<TianDiJourneyMilestoneItem> _0024KJE()
	{
		return _0024sSb.m_milestonePersistentInfos;
	}

	public void _0024lJE(TianDiJourneyMilestoneItem _1)
	{
		TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = _0024sSb.m_milestonePersistentInfos.Find((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem2) => tianDiJourneyMilestoneItem2._0024Rid(_1));
		if (tianDiJourneyMilestoneItem == null)
		{
			_0024sSb.m_milestonePersistentInfos.Add(_1);
		}
		else
		{
			tianDiJourneyMilestoneItem._0024rid(_1);
		}
		_0024sSb._0024uGd();
	}

	public TianDiJourneyMilestoneItem_ArenaRecord _0024LJE(int _1, int _1)
	{
		foreach (TianDiJourneyMilestoneItem milestonePersistentInfo in _0024sSb.m_milestonePersistentInfos)
		{
			if (milestonePersistentInfo.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord && milestonePersistentInfo is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord && tianDiJourneyMilestoneItem_ArenaRecord.SeasonId == _1 && tianDiJourneyMilestoneItem_ArenaRecord.Round == _1)
			{
				return tianDiJourneyMilestoneItem_ArenaRecord;
			}
		}
		return null;
	}

	public void _0024mJE(TianDiJourneyMilestoneItem _1)
	{
		if (_0024sSb.m_milestonePersistentInfos.Find((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem) => tianDiJourneyMilestoneItem._0024Rid(_1)) == null)
		{
			_0024sSb.m_milestonePersistentInfos.Add(_1);
			_0024sSb._0024uGd();
		}
	}

	public int _0024IJE(RankingListType _1, int _1)
	{
		if (!_0024sSb.m_activityHistoryRankCache.TryGetValue((int)_1, out var value))
		{
			return 0;
		}
		if (value.ContainsKey(_1))
		{
			return value.get_Item(_1);
		}
		return 0;
	}

	public void _0024jJE(RankingListType _1, int _1, int _1)
	{
		if (!_0024sSb.m_activityHistoryRankCache.TryGetValue((int)_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024sSb.m_activityHistoryRankCache.set_Item((int)_1, value);
		}
		value.set_Item(_1, _1);
		_0024sSb._0024uGd();
	}

	public void _0024MJE(TianDiJourneyClimbTowerRecord _1)
	{
		_0024sSb.m_climbTowerHistroyList.set_Item(_1.TowerId, _1);
		_0024sSb._0024uGd();
	}

	public TianDiJourneyClimbTowerRecord _0024nJE(int _1)
	{
		if (!_0024sSb.m_climbTowerHistroyList.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public List<TianDiJourneyAbyssChallengeHardItem> _0024NJE()
	{
		return _0024sSb.m_abyssChallengeHardRecordList;
	}

	public void _0024oJE(TianDiJourneyAbyssChallengeHardItem _1)
	{
		bool flag = false;
		foreach (TianDiJourneyAbyssChallengeHardItem abyssChallengeHardRecord in _0024sSb.m_abyssChallengeHardRecordList)
		{
			if (_1.IsNewHard)
			{
				if (abyssChallengeHardRecord.Round == _1.Round && abyssChallengeHardRecord.StartTime == _1.StartTime && abyssChallengeHardRecord.EndTime == _1.EndTime)
				{
					flag = true;
					abyssChallengeHardRecord.Rank = _1.Rank;
					abyssChallengeHardRecord.Score = _1.Score;
					break;
				}
			}
			else if (abyssChallengeHardRecord.LevelId == _1.LevelId && abyssChallengeHardRecord.StartTime == _1.StartTime && abyssChallengeHardRecord.EndTime == _1.EndTime)
			{
				flag = true;
				abyssChallengeHardRecord.Rank = _1.Rank;
				abyssChallengeHardRecord.Score = _1.Score;
				break;
			}
		}
		if (!flag)
		{
			_0024sSb.m_abyssChallengeHardRecordList.Add(_1);
		}
		_0024sSb._0024uGd();
	}

	public TianDiJourneySBSectSeasonRecord _0024OJE(int _1)
	{
		if (!_0024sSb.m_sBSectSeasonRecordDict.ContainsKey(_1))
		{
			return null;
		}
		return _0024sSb.m_sBSectSeasonRecordDict.get_Item(_1);
	}

	public void _0024pJE(int _1, int _1, int _1)
	{
		if (!_0024sSb.m_sBSectSeasonRecordDict.ContainsKey(_1))
		{
			_0024sSb.m_sBSectSeasonRecordDict.Add(_1, new TianDiJourneySBSectSeasonRecord
			{
				Force = _1,
				Rank = _1
			});
			_0024sSb._0024uGd();
		}
	}

	public TianDiJourneyGDTribulationBossRecord _0024PJE(int _1)
	{
		if (!_0024sSb.m_gdTribulationBossRecord.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024qJE(TianDiJourneyGDTribulationBossRecord _1)
	{
		if (_1 != null && !_0024sSb.m_gdTribulationBossRecord.ContainsKey(_1.EntryId))
		{
			_0024sSb.m_gdTribulationBossRecord.set_Item(_1.EntryId, _1);
			_0024sSb._0024uGd();
		}
	}
}
