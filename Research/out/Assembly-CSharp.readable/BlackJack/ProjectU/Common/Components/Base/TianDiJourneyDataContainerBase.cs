using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TianDiJourneyDataContainerBase : ITianDiJourneyDataContainerBase
{
	private TianDiJourneyDataSectionBase _0024Otb;

	public virtual void _0024qgD(TianDiJourneyDataSectionBase p1)
	{
		_0024Otb = p1;
	}

	public List<TianDiJourneyOperationalActivityHistory> _0024xKE()
	{
		return _0024Otb.m_operationalActivityHistoryList;
	}

	public void _0024yKE(int p1)
	{
		_0024Otb.m_operationalActivityHistoryList.RemoveAll((TianDiJourneyOperationalActivityHistory tianDiJourneyOperationalActivityHistory) => tianDiJourneyOperationalActivityHistory.ActivityId == p1);
	}

	public void _0024XKE(TianDiJourneyOperationalActivityHistory p1)
	{
		_0024Otb.m_operationalActivityHistoryList.Add(p1);
	}

	public TianDiJourneyOperationalActivityHistory _0024YKE(int p1)
	{
		foreach (TianDiJourneyOperationalActivityHistory operationalActivityHistory in _0024Otb.m_operationalActivityHistoryList)
		{
			if (operationalActivityHistory.ActivityId == p1)
			{
				return operationalActivityHistory;
			}
		}
		return null;
	}

	public bool _0024alE(int p1)
	{
		if (_0024Otb.m_activityParticipateSet.Contains(p1))
		{
			return true;
		}
		return false;
	}

	public void _0024AlE(int p1)
	{
		if (!_0024Otb.m_activityParticipateSet.Contains(p1))
		{
			_0024Otb.m_activityParticipateSet.Add(p1);
			_0024Otb._0024wHd();
		}
	}

	public List<TianDiJourneyMilestoneItem> _0024blE()
	{
		return _0024Otb.m_milestonePersistentInfos;
	}

	public void _0024BlE(TianDiJourneyMilestoneItem p1)
	{
		TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = _0024Otb.m_milestonePersistentInfos.Find((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem2) => tianDiJourneyMilestoneItem2._0024Tjd(p1));
		if (tianDiJourneyMilestoneItem == null)
		{
			_0024Otb.m_milestonePersistentInfos.Add(p1);
		}
		else
		{
			tianDiJourneyMilestoneItem._0024tjd(p1);
		}
		_0024Otb._0024wHd();
	}

	public TianDiJourneyMilestoneItem_ArenaRecord _0024clE(int p1, int p2)
	{
		foreach (TianDiJourneyMilestoneItem milestonePersistentInfo in _0024Otb.m_milestonePersistentInfos)
		{
			if (milestonePersistentInfo.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord && milestonePersistentInfo is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord && tianDiJourneyMilestoneItem_ArenaRecord.SeasonId == p1 && tianDiJourneyMilestoneItem_ArenaRecord.Round == p2)
			{
				return tianDiJourneyMilestoneItem_ArenaRecord;
			}
		}
		return null;
	}

	public void _0024ClE(TianDiJourneyMilestoneItem p1)
	{
		if (_0024Otb.m_milestonePersistentInfos.Find((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem) => tianDiJourneyMilestoneItem._0024Tjd(p1)) == null)
		{
			_0024Otb.m_milestonePersistentInfos.Add(p1);
			_0024Otb._0024wHd();
		}
	}

	public int _0024zKE(RankingListType p1, int p2)
	{
		if (!_0024Otb.m_activityHistoryRankCache.TryGetValue((int)p1, out var value))
		{
			return 0;
		}
		if (value.ContainsKey(p2))
		{
			return value.get_Item(p2);
		}
		return 0;
	}

	public void _0024ZKE(RankingListType p1, int p2, int p3)
	{
		if (!_0024Otb.m_activityHistoryRankCache.TryGetValue((int)p1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024Otb.m_activityHistoryRankCache.set_Item((int)p1, value);
		}
		value.set_Item(p2, p3);
		_0024Otb._0024wHd();
	}

	public void _0024dlE(TianDiJourneyClimbTowerRecord p1)
	{
		_0024Otb.m_climbTowerHistroyList.set_Item(p1.TowerId, p1);
		_0024Otb._0024wHd();
	}

	public TianDiJourneyClimbTowerRecord _0024DlE(int p1)
	{
		if (!_0024Otb.m_climbTowerHistroyList.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public List<TianDiJourneyAbyssChallengeHardItem> _0024elE()
	{
		return _0024Otb.m_abyssChallengeHardRecordList;
	}

	public void _0024ElE(TianDiJourneyAbyssChallengeHardItem p1)
	{
		bool flag = false;
		foreach (TianDiJourneyAbyssChallengeHardItem abyssChallengeHardRecord in _0024Otb.m_abyssChallengeHardRecordList)
		{
			if (p1.IsNewHard)
			{
				if (abyssChallengeHardRecord.Round == p1.Round && abyssChallengeHardRecord.StartTime == p1.StartTime && abyssChallengeHardRecord.EndTime == p1.EndTime)
				{
					flag = true;
					abyssChallengeHardRecord.Rank = p1.Rank;
					abyssChallengeHardRecord.Score = p1.Score;
					break;
				}
			}
			else if (abyssChallengeHardRecord.LevelId == p1.LevelId && abyssChallengeHardRecord.StartTime == p1.StartTime && abyssChallengeHardRecord.EndTime == p1.EndTime)
			{
				flag = true;
				abyssChallengeHardRecord.Rank = p1.Rank;
				abyssChallengeHardRecord.Score = p1.Score;
				break;
			}
		}
		if (!flag)
		{
			_0024Otb.m_abyssChallengeHardRecordList.Add(p1);
		}
		_0024Otb._0024wHd();
	}

	public TianDiJourneySBSectSeasonRecord _0024flE(int p1)
	{
		if (!_0024Otb.m_sBSectSeasonRecordDict.ContainsKey(p1))
		{
			return null;
		}
		return _0024Otb.m_sBSectSeasonRecordDict.get_Item(p1);
	}

	public void _0024FlE(int p1, int p2, int p3)
	{
		if (!_0024Otb.m_sBSectSeasonRecordDict.ContainsKey(p1))
		{
			_0024Otb.m_sBSectSeasonRecordDict.Add(p1, new TianDiJourneySBSectSeasonRecord
			{
				Force = p2,
				Rank = p3
			});
			_0024Otb._0024wHd();
		}
	}

	public TianDiJourneyGDTribulationBossRecord _0024glE(int p1)
	{
		if (!_0024Otb.m_gdTribulationBossRecord.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024GlE(TianDiJourneyGDTribulationBossRecord p1)
	{
		if (p1 != null && !_0024Otb.m_gdTribulationBossRecord.ContainsKey(p1.EntryId))
		{
			_0024Otb.m_gdTribulationBossRecord.set_Item(p1.EntryId, p1);
			_0024Otb._0024wHd();
		}
	}
}
