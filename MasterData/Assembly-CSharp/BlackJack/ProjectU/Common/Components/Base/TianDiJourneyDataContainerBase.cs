using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TianDiJourneyDataContainerBase : ITianDiJourneyDataContainerBase
{
	private TianDiJourneyDataSectionBase _0024VPb;

	public virtual void _0024QaD(TianDiJourneyDataSectionBase _1)
	{
		_0024VPb = _1;
	}

	public List<TianDiJourneyOperationalActivityHistory> _0024yCE()
	{
		return _0024VPb.m_operationalActivityHistoryList;
	}

	public void _0024zCE(int _1)
	{
		_0024VPb.m_operationalActivityHistoryList.RemoveAll((TianDiJourneyOperationalActivityHistory tianDiJourneyOperationalActivityHistory) => tianDiJourneyOperationalActivityHistory.ActivityId == _1);
	}

	public void _0024YCE(TianDiJourneyOperationalActivityHistory _1)
	{
		_0024VPb.m_operationalActivityHistoryList.Add(_1);
	}

	public TianDiJourneyOperationalActivityHistory _0024ZCE(int _1)
	{
		foreach (TianDiJourneyOperationalActivityHistory operationalActivityHistory in _0024VPb.m_operationalActivityHistoryList)
		{
			if (operationalActivityHistory.ActivityId == _1)
			{
				return operationalActivityHistory;
			}
		}
		return null;
	}

	public bool _0024bdE(int _1)
	{
		if (_0024VPb.m_activityParticipateSet.Contains(_1))
		{
			return true;
		}
		return false;
	}

	public void _0024BdE(int _1)
	{
		if (!_0024VPb.m_activityParticipateSet.Contains(_1))
		{
			_0024VPb.m_activityParticipateSet.Add(_1);
			_0024VPb._0024scd();
		}
	}

	public List<TianDiJourneyMilestoneItem> _0024cdE()
	{
		return _0024VPb.m_milestonePersistentInfos;
	}

	public void _0024CdE(TianDiJourneyMilestoneItem _1)
	{
		TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = _0024VPb.m_milestonePersistentInfos.Find((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem2) => tianDiJourneyMilestoneItem2._0024PDd(_1));
		if (tianDiJourneyMilestoneItem == null)
		{
			_0024VPb.m_milestonePersistentInfos.Add(_1);
		}
		else
		{
			tianDiJourneyMilestoneItem._0024pDd(_1);
		}
		_0024VPb._0024scd();
	}

	public TianDiJourneyMilestoneItem_ArenaRecord _0024ddE(int _1, int _1)
	{
		foreach (TianDiJourneyMilestoneItem milestonePersistentInfo in _0024VPb.m_milestonePersistentInfos)
		{
			if (milestonePersistentInfo.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord && milestonePersistentInfo is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord && tianDiJourneyMilestoneItem_ArenaRecord.SeasonId == _1 && tianDiJourneyMilestoneItem_ArenaRecord.Round == _1)
			{
				return tianDiJourneyMilestoneItem_ArenaRecord;
			}
		}
		return null;
	}

	public void _0024DdE(TianDiJourneyMilestoneItem _1)
	{
		if (_0024VPb.m_milestonePersistentInfos.Find((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem) => tianDiJourneyMilestoneItem._0024PDd(_1)) == null)
		{
			_0024VPb.m_milestonePersistentInfos.Add(_1);
			_0024VPb._0024scd();
		}
	}

	public int _0024adE(RankingListType _1, int _1)
	{
		if (!_0024VPb.m_activityHistoryRankCache.TryGetValue((int)_1, out var value))
		{
			return 0;
		}
		if (value.ContainsKey(_1))
		{
			return value.get_Item(_1);
		}
		return 0;
	}

	public void _0024AdE(RankingListType _1, int _1, int _1)
	{
		if (!_0024VPb.m_activityHistoryRankCache.TryGetValue((int)_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024VPb.m_activityHistoryRankCache.set_Item((int)_1, value);
		}
		value.set_Item(_1, _1);
		_0024VPb._0024scd();
	}

	public void _0024edE(TianDiJourneyClimbTowerRecord _1)
	{
		_0024VPb.m_climbTowerHistroyList.set_Item(_1.TowerId, _1);
		_0024VPb._0024scd();
	}

	public TianDiJourneyClimbTowerRecord _0024EdE(int _1)
	{
		if (!_0024VPb.m_climbTowerHistroyList.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public List<TianDiJourneyAbyssChallengeHardItem> _0024fdE()
	{
		return _0024VPb.m_abyssChallengeHardRecordList;
	}

	public void _0024FdE(TianDiJourneyAbyssChallengeHardItem _1)
	{
		bool flag = false;
		foreach (TianDiJourneyAbyssChallengeHardItem abyssChallengeHardRecord in _0024VPb.m_abyssChallengeHardRecordList)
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
			_0024VPb.m_abyssChallengeHardRecordList.Add(_1);
		}
		_0024VPb._0024scd();
	}

	public TianDiJourneySBSectSeasonRecord _0024gdE(int _1)
	{
		if (!_0024VPb.m_sBSectSeasonRecordDict.ContainsKey(_1))
		{
			return null;
		}
		return _0024VPb.m_sBSectSeasonRecordDict.get_Item(_1);
	}

	public void _0024GdE(int _1, int _1, int _1)
	{
		if (!_0024VPb.m_sBSectSeasonRecordDict.ContainsKey(_1))
		{
			_0024VPb.m_sBSectSeasonRecordDict.Add(_1, new TianDiJourneySBSectSeasonRecord
			{
				Force = _1,
				Rank = _1
			});
			_0024VPb._0024scd();
		}
	}

	public TianDiJourneyGDTribulationBossRecord _0024hdE(int _1)
	{
		if (!_0024VPb.m_gdTribulationBossRecord.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024HdE(TianDiJourneyGDTribulationBossRecord _1)
	{
		if (_1 != null && !_0024VPb.m_gdTribulationBossRecord.ContainsKey(_1.EntryId))
		{
			_0024VPb.m_gdTribulationBossRecord.set_Item(_1.EntryId, _1);
			_0024VPb._0024scd();
		}
	}
}
