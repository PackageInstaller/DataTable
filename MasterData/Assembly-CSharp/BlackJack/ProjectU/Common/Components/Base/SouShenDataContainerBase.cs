using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SouShenDataContainerBase : ISouShenDataContainerBase
{
	private SouShenDataSectionBase _0024pSb;

	public virtual void _0024gfD(SouShenDataSectionBase _1)
	{
		_0024pSb = _1;
	}

	public SouShenGuildHallInfo _0024lHE()
	{
		return _0024pSb.GuildHallInfo;
	}

	public IEnumerable<SouShenCardGroupInfo> _0024LHE()
	{
		return _0024pSb.GuildHallInfo.CardGroups.Values;
	}

	public int _0024mHE()
	{
		return _0024pSb.GuildHallInfo.CardGroups.Count;
	}

	public int _0024MHE(int _1)
	{
		if (_0024mHE() >= _1)
		{
			return 0;
		}
		List<int> list = new List<int>();
		for (int i = 1; i <= _1; i++)
		{
			list.Add(i);
		}
		foreach (SouShenCardGroupInfo item in _0024LHE())
		{
			list.Remove(item.GroupId);
		}
		if (list.Count == 0)
		{
			return 0;
		}
		return list.get_Item(0);
	}

	public SouShenCardGroupInfo _0024nHE(int _1)
	{
		if (!_0024pSb.GuildHallInfo.CardGroups.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024NHE(List<int> _1)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		List<int> list = _0024OHE();
		if (_1.Count != list.Count)
		{
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) != list.get_Item(i))
			{
				return true;
			}
		}
		int num = 0;
		foreach (SouShenCardGroupInfo item in _0024LHE())
		{
			if (item.SortId > num)
			{
				num = item.SortId;
			}
		}
		if (num > _1.Count)
		{
			return true;
		}
		return false;
	}

	public void _0024oHE(List<int> _1)
	{
		if (_1.Count != _0024pSb.GuildHallInfo.CardGroups.Count)
		{
			return;
		}
		for (int i = 1; i <= _1.Count; i++)
		{
			int num = _1.get_Item(i - 1);
			SouShenCardGroupInfo souShenCardGroupInfo = _0024nHE(num);
			if (souShenCardGroupInfo != null)
			{
				souShenCardGroupInfo.SortId = i;
			}
		}
		_0024pSb._0024uGd();
	}

	public List<int> _0024OHE()
	{
		List<int> list = new List<int>();
		List<SouShenCardGroupInfo> list2 = new List<SouShenCardGroupInfo>();
		foreach (SouShenCardGroupInfo item in _0024LHE())
		{
			list2.Add(item);
		}
		if (list2.Count == 0)
		{
			return list;
		}
		list2.Sort((SouShenCardGroupInfo souShenCardGroupInfo, SouShenCardGroupInfo souShenCardGroupInfo2) => souShenCardGroupInfo.SortId - souShenCardGroupInfo2.SortId);
		foreach (SouShenCardGroupInfo item2 in list2)
		{
			list.Add(item2.GroupId);
		}
		return list;
	}

	public SouShenCardGroupInfo _0024pHE(int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo();
		souShenCardGroupInfo.GroupId = _1;
		souShenCardGroupInfo.SortId = _0024ztc();
		_0024pSb.GuildHallInfo.CardGroups.set_Item(souShenCardGroupInfo.GroupId, souShenCardGroupInfo);
		_0024pSb._0024uGd();
		return souShenCardGroupInfo;
	}

	protected int _0024ztc()
	{
		int num = 0;
		foreach (KeyValuePair<int, SouShenCardGroupInfo> cardGroup in _0024pSb.GuildHallInfo.CardGroups)
		{
			SouShenCardGroupInfo value = cardGroup.Value;
			if (value.SortId > num)
			{
				num = value.SortId;
			}
		}
		return num + 1;
	}

	public void _0024PHE(int _1)
	{
		if (_0024pSb.GuildHallInfo.CardGroups.Remove(_1))
		{
			_0024pSb._0024uGd();
		}
	}

	public void _0024qHE(int _1, string _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024nHE(_1);
		if (souShenCardGroupInfo != null)
		{
			souShenCardGroupInfo.GroupName = _1;
			_0024pSb._0024uGd();
		}
	}

	public void _0024QHE(bool _1, int _1, int _1, bool _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			return;
		}
		if (_1)
		{
			if (_1)
			{
				souShenCardGroupInfo.MonsterRefinerId = _1;
			}
			else
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
				if (configDataSouShenCardInfo == null)
				{
					return;
				}
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
				{
					souShenCardGroupInfo._0024KLb(_1);
				}
				else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
				{
					souShenCardGroupInfo._0024LLb(_1);
				}
				else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
				{
					souShenCardGroupInfo._0024MLb(_1);
				}
			}
		}
		else if (_1)
		{
			souShenCardGroupInfo.MonsterRefinerId = 0;
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
			if (configDataSouShenCardInfo2 == null)
			{
				return;
			}
			if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Character)
			{
				souShenCardGroupInfo._0024lLb(_1);
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				souShenCardGroupInfo._0024mLb(_1);
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				souShenCardGroupInfo._0024nLb(_1);
			}
		}
		_0024pSb._0024uGd();
	}

	public void _0024rHE(int _1, int _1, int _1, bool _1, bool _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024nHE(_1);
		if (souShenCardGroupInfo != null && souShenCardGroupInfo._0024NLb(_1, _1, _1, _1))
		{
			_0024pSb._0024uGd();
		}
	}

	public void _0024RHE(int _1, int _1, int _1, int _1)
	{
		if (_1 <= 0 || _1 <= 0)
		{
			return;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024nHE(_1);
		if (souShenCardGroupInfo != null)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024kLb(_1);
			if (souShenCardGroupCharacterInfo != null && souShenCardGroupCharacterInfo._0024fLb(_1, _1))
			{
				_0024pSb._0024uGd();
			}
		}
	}

	public void _0024sHE(int _1, SouShenCardGroupExportInfo _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024nHE(_1);
		if (souShenCardGroupInfo != null && _1 != null)
		{
			souShenCardGroupInfo._0024HLb(_1);
			_0024pSb._0024uGd();
		}
	}

	public int _0024SHE(int _1, SouShenCardType _1)
	{
		int value = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			if (!_0024pSb.GuildHallInfo.MonsterCardIds.TryGetValue(_1, out value))
			{
				return 0;
			}
			break;
		case SouShenCardType.SouShenCardType_Spell:
			if (!_0024pSb.GuildHallInfo.SpellCardIds.TryGetValue(_1, out value))
			{
				return 0;
			}
			break;
		}
		return value;
	}

	public int _0024tHE(int _1, SouShenCardType _1, int _1)
	{
		int value = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			_0024pSb.GuildHallInfo.MonsterCardIds.TryGetValue(_1, out value);
			value += _1;
			_0024pSb.GuildHallInfo.MonsterCardIds.set_Item(_1, value);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024pSb.GuildHallInfo.SpellCardIds.TryGetValue(_1, out value);
			value += _1;
			_0024pSb.GuildHallInfo.SpellCardIds.set_Item(_1, value);
			break;
		}
		_0024pSb._0024uGd();
		return value;
	}

	public void _0024THE(int _1, SouShenCardType _1, int _1)
	{
		int value = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			_0024pSb.GuildHallInfo.MonsterCardIds.TryGetValue(_1, out value);
			value -= _1;
			if (value <= 0)
			{
				_0024pSb.GuildHallInfo.MonsterCardIds.Remove(_1);
			}
			else
			{
				_0024pSb.GuildHallInfo.MonsterCardIds.set_Item(_1, value);
			}
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024pSb.GuildHallInfo.SpellCardIds.TryGetValue(_1, out value);
			value -= _1;
			if (value <= 0)
			{
				_0024pSb.GuildHallInfo.SpellCardIds.Remove(_1);
			}
			else
			{
				_0024pSb.GuildHallInfo.SpellCardIds.set_Item(_1, value);
			}
			break;
		}
		_0024pSb._0024uGd();
	}

	public void _0024uHE(int _1)
	{
		if (_0024pSb.GuildHallInfo == null || _0024pSb.GuildHallInfo.DLCTime == null)
		{
			return;
		}
		SouShenTimeInfo dLCTime = _0024pSb.GuildHallInfo.DLCTime;
		for (int i = 1; i <= _1; i++)
		{
			if (dLCTime.DayPeriod == SouShenDayPeriod.SouShenDayPeriod_MidNight)
			{
				int day = dLCTime.Day + 1;
				dLCTime.Day = day;
				dLCTime.DayPeriod = SouShenDayPeriod.SouShenDayPeriod_Morning;
			}
			else
			{
				dLCTime.DayPeriod++;
			}
		}
		_0024pSb._0024uGd();
	}

	public void _0024UHE(SouShenGuildHallMonsterRefinerInfo _1)
	{
		if (_0024pSb.GuildHallInfo != null && _0024pSb.GuildHallInfo._0024ULb(_1.ID) == null)
		{
			_0024pSb.GuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(_1.ID, _1);
			_0024pSb._0024uGd();
		}
	}

	public void _0024vHE(DateTime _1)
	{
		if (_0024pSb.GuildHallInfo != null)
		{
			_0024pSb.GuildHallInfo.GuildHallMonsterRefinerLastFresh = _1;
			_0024pSb._0024uGd();
		}
	}

	public void _0024VHE(List<int> _1)
	{
		if (_0024pSb.GuildHallInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in _0024pSb.GuildHallInfo.OnlinedMonsterRefiners)
		{
			_0024pSb.GuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(onlinedMonsterRefiner.Key, onlinedMonsterRefiner.Value);
		}
		_0024pSb.GuildHallInfo.OnlinedMonsterRefiners.Clear();
		foreach (int item in _1)
		{
			if (_0024pSb.GuildHallInfo.WaitOnlinedMonsterRefiners.TryGetValue(item, out var value))
			{
				_0024pSb.GuildHallInfo.WaitOnlinedMonsterRefiners.Remove(item);
				_0024pSb.GuildHallInfo.OnlinedMonsterRefiners.set_Item(value.ID, value);
			}
		}
		_0024pSb._0024uGd();
	}

	public void _0024wHE(int _1, DateTime _1, List<int> _1)
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024lHE();
		if (souShenGuildHallInfo == null)
		{
			return;
		}
		SouShenGuildHallMonsterRefinerInfo value = souShenGuildHallInfo._0024ULb(_1);
		if (value == null)
		{
			return;
		}
		if (_1 != null && _1.Count > 0)
		{
			foreach (int item in _1)
			{
				if (!value.RolledCardIds.Contains(item))
				{
					value.RolledCardIds.Add(item);
				}
			}
		}
		value.WeightRestoreTime = _1;
		if (souShenGuildHallInfo.OnlinedMonsterRefiners.TryGetValue(_1, out value))
		{
			souShenGuildHallInfo.OnlinedMonsterRefiners.Remove(_1);
			souShenGuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(value.ID, value);
		}
		_0024pSb._0024uGd();
	}

	public void _0024WHE(SouShenMissionNPCInfo _1)
	{
		if (_0024pSb.GuildHallInfo != null && _0024pSb.GuildHallInfo._0024VLb(_1.ID) == null)
		{
			_1.UnLocked = true;
			_0024pSb.GuildHallInfo.MissionNPCs.set_Item(_1.ID, _1);
			_0024pSb._0024uGd();
		}
	}

	public void _0024xHE(int _1)
	{
		if (_0024pSb.GuildHallInfo != null)
		{
			SouShenMissionNPCInfo souShenMissionNPCInfo = _0024pSb.GuildHallInfo._0024VLb(_1);
			if (souShenMissionNPCInfo != null)
			{
				souShenMissionNPCInfo.UnLocked = true;
				souShenMissionNPCInfo.Completed = true;
				_0024pSb._0024uGd();
			}
		}
	}

	public void _0024XHE(SouShenBossChallengeInfo _1)
	{
		if (_0024pSb.GuildHallInfo != null && _0024pSb.GuildHallInfo._0024wLb(_1.Id) == null)
		{
			_1.Unlocked = true;
			_0024pSb.GuildHallInfo.BossChallenges.set_Item(_1.Id, _1);
			_0024pSb._0024uGd();
		}
	}

	public void _0024yHE(int _1, int _1)
	{
		if (_0024pSb.GuildHallInfo != null)
		{
			SouShenBossChallengeInfo souShenBossChallengeInfo = _0024pSb.GuildHallInfo._0024wLb(_1);
			if (souShenBossChallengeInfo != null && _1 > souShenBossChallengeInfo.DamageMax)
			{
				souShenBossChallengeInfo.DamageMax = _1;
				_0024pSb._0024uGd();
			}
		}
	}

	public void _0024zHE(SouShenAchieveType _1)
	{
		if (!_0024pSb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			value = new SouShenAchievementTypeInfo
			{
				AchievementType = _1
			};
			_0024pSb.AchievmentTypeInfoDict.set_Item((int)_1, value);
		}
		value.IsRewardGained = true;
		_0024pSb._0024uGd();
	}

	public bool _0024ZHE(SouShenAchieveType _1)
	{
		if (!_0024pSb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			return false;
		}
		return value.IsRewardGained;
	}

	public void _0024aiE(SouShenAchieveType _1, int _1)
	{
		if (!_0024pSb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			value = new SouShenAchievementTypeInfo
			{
				AchievementType = _1
			};
			_0024pSb.AchievmentTypeInfoDict.set_Item((int)_1, value);
		}
		value.AchievementPoint = _1;
		_0024pSb._0024uGd();
	}

	public int _0024AiE(SouShenAchieveType _1)
	{
		if (!_0024pSb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			return 0;
		}
		return value.AchievementPoint;
	}

	public void _0024YHE(int _1)
	{
		if (_0024pSb.GuildHallInfo != null)
		{
			_0024pSb.GuildHallInfo.BattleSelectCardGroupId = _1;
			_0024pSb._0024uGd();
		}
	}

	public void _0024biE(int _1)
	{
		if (_0024pSb.FinishedExploreEvents.Add(_1))
		{
			_0024pSb._0024uGd();
		}
	}

	public bool _0024BiE(int _1)
	{
		return _0024pSb.FinishedExploreEvents.Contains(_1);
	}

	public void _0024ciE(int _1)
	{
		if (_0024pSb.FinishedExploreEvents.Remove(_1))
		{
			_0024pSb._0024uGd();
		}
	}

	public void _0024CiE(List<int> _1, DateTime _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (int item in _1)
		{
			if (!_0024pSb.ExploreEventStartTimes.ContainsKey(item))
			{
				_0024pSb.ExploreEventStartTimes.Add(item, _1);
				flag = true;
			}
		}
		if (flag)
		{
			_0024pSb._0024uGd();
		}
	}

	public bool _0024diE(int _1, out DateTime _1)
	{
		return _0024pSb.ExploreEventStartTimes.TryGetValue(_1, out _1);
	}

	public void _0024DiE(int _1)
	{
		if (_0024pSb.ExploreEventStartTimes.Remove(_1))
		{
			_0024pSb._0024uGd();
		}
	}

	public void _0024eiE(int _1, DateTime? _1)
	{
		if (_0024pSb.GuildHallInfo != null && _0024pSb.GuildHallInfo.PVPInfo != null)
		{
			SouShenPVPInfo pVPInfo = _0024pSb.GuildHallInfo.PVPInfo;
			pVPInfo.WeekFirstWinState = _1;
			if (_1.HasValue)
			{
				pVPInfo.WeekFirstWinDate = _1.Value;
			}
			_0024pSb._0024uGd();
		}
	}

	public void _0024EiE(SouShenPVPBattleReportInfo _1, int _1)
	{
		if (_0024pSb.GuildHallInfo != null && _0024pSb.GuildHallInfo.PVPInfo != null)
		{
			List<SouShenPVPBattleReportInfo> battleReports = _0024pSb.GuildHallInfo.PVPInfo.BattleReports;
			battleReports.Insert(0, _1);
			while (battleReports.Count > _1 && _1 > 0)
			{
				battleReports.RemoveAt(battleReports.Count - 1);
			}
			_0024pSb._0024uGd();
		}
	}

	public SouShenPVPBattleReportInfo _0024fiE(ulong _1)
	{
		if (_0024pSb.GuildHallInfo == null || _0024pSb.GuildHallInfo.PVPInfo == null)
		{
			return null;
		}
		foreach (SouShenPVPBattleReportInfo battleReport in _0024pSb.GuildHallInfo.PVPInfo.BattleReports)
		{
			if (battleReport.InstanceId == _1)
			{
				return battleReport;
			}
		}
		return null;
	}

	public SouShenCardPoolInfo _0024FiE(int _1)
	{
		if (!_0024pSb.SelectCardInfo.CardPools.TryGetValue(_1, out var value))
		{
			value = new SouShenCardPoolInfo(_1);
			_0024pSb.SelectCardInfo.CardPools.set_Item(_1, value);
			_0024pSb._0024uGd();
		}
		return value;
	}

	public void _0024giE(int _1, bool _1, DateTime _1)
	{
		SouShenCardPoolInfo souShenCardPoolInfo = _0024FiE(_1);
		souShenCardPoolInfo.SelectedTimes++;
		if (_1)
		{
			souShenCardPoolInfo.IsRareSelected = true;
		}
		souShenCardPoolInfo.LastSelectTime = _1;
		_0024pSb._0024uGd();
	}

	public int _0024GiE(SouShenSelectCardPoolType _1)
	{
		int value = 0;
		if (!_0024pSb.SelectCardInfo.ContinuousSelectTimesWithoutRare.TryGetValue(_1, out value))
		{
			_0024pSb.SelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item(_1, value);
			_0024pSb._0024uGd();
		}
		return value;
	}

	public void _0024hiE(SouShenSelectCardPoolType _1, int _1)
	{
		_0024pSb.SelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item(_1, _1);
		_0024pSb._0024uGd();
	}

	public SouShenActiveTaskInfo _0024HiE()
	{
		if (_0024pSb.ActiveTaskInfo == null)
		{
			_0024pSb.ActiveTaskInfo = new SouShenActiveTaskInfo();
			_0024pSb._0024uGd();
		}
		return _0024pSb.ActiveTaskInfo;
	}

	public void _0024iiE()
	{
		if (_0024pSb.ActiveTaskInfo != null)
		{
			_0024pSb.ActiveTaskInfo.ActiveNumWhenGetReward = 0;
			_0024pSb.ActiveTaskInfo.GetActiveTaskTime = DateTime.MinValue;
			_0024pSb._0024uGd();
		}
	}

	public void _0024IiE(DateTime _1)
	{
		if (_0024pSb.ActiveTaskInfo == null)
		{
			_0024pSb.ActiveTaskInfo = new SouShenActiveTaskInfo();
		}
		_0024pSb.ActiveTaskInfo.GetActiveTaskTime = _1;
		_0024pSb.ActiveTaskInfo.ActiveNumWhenGetReward = 0;
		_0024pSb._0024uGd();
	}

	public void _0024jiE(int _1)
	{
		_0024pSb.ActiveTaskInfo.ActiveNumWhenGetReward = Math.Max(_1, _0024pSb.ActiveTaskInfo.ActiveNumWhenGetReward);
		_0024pSb._0024uGd();
	}
}
