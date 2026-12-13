using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SouShenDataContainerBase : ISouShenDataContainerBase
{
	private SouShenDataSectionBase _0024SPb;

	public virtual void _0024IaD(SouShenDataSectionBase _1)
	{
		_0024SPb = _1;
	}

	public SouShenGuildHallInfo _0024CbE()
	{
		return _0024SPb.GuildHallInfo;
	}

	public IEnumerable<SouShenCardGroupInfo> _0024dbE()
	{
		return _0024SPb.GuildHallInfo.CardGroups.Values;
	}

	public int _0024DbE()
	{
		return _0024SPb.GuildHallInfo.CardGroups.Count;
	}

	public int _0024ebE(int _1)
	{
		if (_0024DbE() >= _1)
		{
			return 0;
		}
		List<int> list = new List<int>();
		for (int i = 1; i <= _1; i++)
		{
			list.Add(i);
		}
		foreach (SouShenCardGroupInfo item in _0024dbE())
		{
			list.Remove(item.GroupId);
		}
		if (list.Count == 0)
		{
			return 0;
		}
		return list.get_Item(0);
	}

	public SouShenCardGroupInfo _0024EbE(int _1)
	{
		if (!_0024SPb.GuildHallInfo.CardGroups.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024fbE(List<int> _1)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		List<int> list = _0024gbE();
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
		foreach (SouShenCardGroupInfo item in _0024dbE())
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

	public void _0024FbE(List<int> _1)
	{
		if (_1.Count != _0024SPb.GuildHallInfo.CardGroups.Count)
		{
			return;
		}
		for (int i = 1; i <= _1.Count; i++)
		{
			int num = _1.get_Item(i - 1);
			SouShenCardGroupInfo souShenCardGroupInfo = _0024EbE(num);
			if (souShenCardGroupInfo != null)
			{
				souShenCardGroupInfo.SortId = i;
			}
		}
		_0024SPb._0024scd();
	}

	public List<int> _0024gbE()
	{
		List<int> list = new List<int>();
		List<SouShenCardGroupInfo> list2 = new List<SouShenCardGroupInfo>();
		foreach (SouShenCardGroupInfo item in _0024dbE())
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

	public SouShenCardGroupInfo _0024GbE(int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo();
		souShenCardGroupInfo.GroupId = _1;
		souShenCardGroupInfo.SortId = _0024fPc();
		_0024SPb.GuildHallInfo.CardGroups.set_Item(souShenCardGroupInfo.GroupId, souShenCardGroupInfo);
		_0024SPb._0024scd();
		return souShenCardGroupInfo;
	}

	protected int _0024fPc()
	{
		int num = 0;
		foreach (KeyValuePair<int, SouShenCardGroupInfo> cardGroup in _0024SPb.GuildHallInfo.CardGroups)
		{
			SouShenCardGroupInfo value = cardGroup.Value;
			if (value.SortId > num)
			{
				num = value.SortId;
			}
		}
		return num + 1;
	}

	public void _0024hbE(int _1)
	{
		if (_0024SPb.GuildHallInfo.CardGroups.Remove(_1))
		{
			_0024SPb._0024scd();
		}
	}

	public void _0024HbE(int _1, string _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024EbE(_1);
		if (souShenCardGroupInfo != null)
		{
			souShenCardGroupInfo.GroupName = _1;
			_0024SPb._0024scd();
		}
	}

	public void _0024ibE(bool _1, int _1, int _1, bool _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024EbE(_1);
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
					souShenCardGroupInfo._0024hLb(_1);
				}
				else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
				{
					souShenCardGroupInfo._0024iLb(_1);
				}
				else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
				{
					souShenCardGroupInfo._0024jLb(_1);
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
				souShenCardGroupInfo._0024HLb(_1);
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				souShenCardGroupInfo._0024ILb(_1);
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				souShenCardGroupInfo._0024JLb(_1);
			}
		}
		_0024SPb._0024scd();
	}

	public void _0024IbE(int _1, int _1, int _1, bool _1, bool _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024EbE(_1);
		if (souShenCardGroupInfo != null && souShenCardGroupInfo._0024kLb(_1, _1, _1, _1))
		{
			_0024SPb._0024scd();
		}
	}

	public void _0024jbE(int _1, int _1, int _1, int _1)
	{
		if (_1 <= 0 || _1 <= 0)
		{
			return;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024EbE(_1);
		if (souShenCardGroupInfo != null)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024GLb(_1);
			if (souShenCardGroupCharacterInfo != null && souShenCardGroupCharacterInfo._0024BLb(_1, _1))
			{
				_0024SPb._0024scd();
			}
		}
	}

	public void _0024JbE(int _1, SouShenCardGroupExportInfo _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024EbE(_1);
		if (souShenCardGroupInfo != null && _1 != null)
		{
			souShenCardGroupInfo._0024eLb(_1);
			_0024SPb._0024scd();
		}
	}

	public int _0024kbE(int _1, SouShenCardType _1)
	{
		int value = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			if (!_0024SPb.GuildHallInfo.MonsterCardIds.TryGetValue(_1, out value))
			{
				return 0;
			}
			break;
		case SouShenCardType.SouShenCardType_Spell:
			if (!_0024SPb.GuildHallInfo.SpellCardIds.TryGetValue(_1, out value))
			{
				return 0;
			}
			break;
		}
		return value;
	}

	public int _0024KbE(int _1, SouShenCardType _1, int _1)
	{
		int value = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			_0024SPb.GuildHallInfo.MonsterCardIds.TryGetValue(_1, out value);
			value += _1;
			_0024SPb.GuildHallInfo.MonsterCardIds.set_Item(_1, value);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024SPb.GuildHallInfo.SpellCardIds.TryGetValue(_1, out value);
			value += _1;
			_0024SPb.GuildHallInfo.SpellCardIds.set_Item(_1, value);
			break;
		}
		_0024SPb._0024scd();
		return value;
	}

	public void _0024lbE(int _1, SouShenCardType _1, int _1)
	{
		int value = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			_0024SPb.GuildHallInfo.MonsterCardIds.TryGetValue(_1, out value);
			value -= _1;
			if (value <= 0)
			{
				_0024SPb.GuildHallInfo.MonsterCardIds.Remove(_1);
			}
			else
			{
				_0024SPb.GuildHallInfo.MonsterCardIds.set_Item(_1, value);
			}
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024SPb.GuildHallInfo.SpellCardIds.TryGetValue(_1, out value);
			value -= _1;
			if (value <= 0)
			{
				_0024SPb.GuildHallInfo.SpellCardIds.Remove(_1);
			}
			else
			{
				_0024SPb.GuildHallInfo.SpellCardIds.set_Item(_1, value);
			}
			break;
		}
		_0024SPb._0024scd();
	}

	public void _0024LbE(int _1)
	{
		if (_0024SPb.GuildHallInfo == null || _0024SPb.GuildHallInfo.DLCTime == null)
		{
			return;
		}
		SouShenTimeInfo dLCTime = _0024SPb.GuildHallInfo.DLCTime;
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
		_0024SPb._0024scd();
	}

	public void _0024mbE(SouShenGuildHallMonsterRefinerInfo _1)
	{
		if (_0024SPb.GuildHallInfo != null && _0024SPb.GuildHallInfo._0024rLb(_1.ID) == null)
		{
			_0024SPb.GuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(_1.ID, _1);
			_0024SPb._0024scd();
		}
	}

	public void _0024MbE(DateTime _1)
	{
		if (_0024SPb.GuildHallInfo != null)
		{
			_0024SPb.GuildHallInfo.GuildHallMonsterRefinerLastFresh = _1;
			_0024SPb._0024scd();
		}
	}

	public void _0024nbE(List<int> _1)
	{
		if (_0024SPb.GuildHallInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in _0024SPb.GuildHallInfo.OnlinedMonsterRefiners)
		{
			_0024SPb.GuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(onlinedMonsterRefiner.Key, onlinedMonsterRefiner.Value);
		}
		_0024SPb.GuildHallInfo.OnlinedMonsterRefiners.Clear();
		foreach (int item in _1)
		{
			if (_0024SPb.GuildHallInfo.WaitOnlinedMonsterRefiners.TryGetValue(item, out var value))
			{
				_0024SPb.GuildHallInfo.WaitOnlinedMonsterRefiners.Remove(item);
				_0024SPb.GuildHallInfo.OnlinedMonsterRefiners.set_Item(value.ID, value);
			}
		}
		_0024SPb._0024scd();
	}

	public void _0024NbE(int _1, DateTime _1, List<int> _1)
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024CbE();
		if (souShenGuildHallInfo == null)
		{
			return;
		}
		SouShenGuildHallMonsterRefinerInfo value = souShenGuildHallInfo._0024rLb(_1);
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
		_0024SPb._0024scd();
	}

	public void _0024obE(SouShenMissionNPCInfo _1)
	{
		if (_0024SPb.GuildHallInfo != null && _0024SPb.GuildHallInfo._0024sLb(_1.ID) == null)
		{
			_1.UnLocked = true;
			_0024SPb.GuildHallInfo.MissionNPCs.set_Item(_1.ID, _1);
			_0024SPb._0024scd();
		}
	}

	public void _0024ObE(int _1)
	{
		if (_0024SPb.GuildHallInfo != null)
		{
			SouShenMissionNPCInfo souShenMissionNPCInfo = _0024SPb.GuildHallInfo._0024sLb(_1);
			if (souShenMissionNPCInfo != null)
			{
				souShenMissionNPCInfo.UnLocked = true;
				souShenMissionNPCInfo.Completed = true;
				_0024SPb._0024scd();
			}
		}
	}

	public void _0024pbE(SouShenBossChallengeInfo _1)
	{
		if (_0024SPb.GuildHallInfo != null && _0024SPb.GuildHallInfo._0024SLb(_1.Id) == null)
		{
			_1.Unlocked = true;
			_0024SPb.GuildHallInfo.BossChallenges.set_Item(_1.Id, _1);
			_0024SPb._0024scd();
		}
	}

	public void _0024PbE(int _1, int _1)
	{
		if (_0024SPb.GuildHallInfo != null)
		{
			SouShenBossChallengeInfo souShenBossChallengeInfo = _0024SPb.GuildHallInfo._0024SLb(_1);
			if (souShenBossChallengeInfo != null && _1 > souShenBossChallengeInfo.DamageMax)
			{
				souShenBossChallengeInfo.DamageMax = _1;
				_0024SPb._0024scd();
			}
		}
	}

	public void _0024QbE(SouShenAchieveType _1)
	{
		if (!_0024SPb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			value = new SouShenAchievementTypeInfo
			{
				AchievementType = _1
			};
			_0024SPb.AchievmentTypeInfoDict.set_Item((int)_1, value);
		}
		value.IsRewardGained = true;
		_0024SPb._0024scd();
	}

	public bool _0024rbE(SouShenAchieveType _1)
	{
		if (!_0024SPb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			return false;
		}
		return value.IsRewardGained;
	}

	public void _0024RbE(SouShenAchieveType _1, int _1)
	{
		if (!_0024SPb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			value = new SouShenAchievementTypeInfo
			{
				AchievementType = _1
			};
			_0024SPb.AchievmentTypeInfoDict.set_Item((int)_1, value);
		}
		value.AchievementPoint = _1;
		_0024SPb._0024scd();
	}

	public int _0024sbE(SouShenAchieveType _1)
	{
		if (!_0024SPb.AchievmentTypeInfoDict.TryGetValue((int)_1, out var value))
		{
			return 0;
		}
		return value.AchievementPoint;
	}

	public void _0024qbE(int _1)
	{
		if (_0024SPb.GuildHallInfo != null)
		{
			_0024SPb.GuildHallInfo.BattleSelectCardGroupId = _1;
			_0024SPb._0024scd();
		}
	}

	public void _0024SbE(int _1)
	{
		if (_0024SPb.FinishedExploreEvents.Add(_1))
		{
			_0024SPb._0024scd();
		}
	}

	public bool _0024tbE(int _1)
	{
		return _0024SPb.FinishedExploreEvents.Contains(_1);
	}

	public void _0024TbE(int _1)
	{
		if (_0024SPb.FinishedExploreEvents.Remove(_1))
		{
			_0024SPb._0024scd();
		}
	}

	public void _0024ubE(List<int> _1, DateTime _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (int item in _1)
		{
			if (!_0024SPb.ExploreEventStartTimes.ContainsKey(item))
			{
				_0024SPb.ExploreEventStartTimes.Add(item, _1);
				flag = true;
			}
		}
		if (flag)
		{
			_0024SPb._0024scd();
		}
	}

	public bool _0024UbE(int _1, out DateTime _1)
	{
		return _0024SPb.ExploreEventStartTimes.TryGetValue(_1, out _1);
	}

	public void _0024vbE(int _1)
	{
		if (_0024SPb.ExploreEventStartTimes.Remove(_1))
		{
			_0024SPb._0024scd();
		}
	}

	public void _0024VbE(int _1, DateTime? _1)
	{
		if (_0024SPb.GuildHallInfo != null && _0024SPb.GuildHallInfo.PVPInfo != null)
		{
			SouShenPVPInfo pVPInfo = _0024SPb.GuildHallInfo.PVPInfo;
			pVPInfo.WeekFirstWinState = _1;
			if (_1.HasValue)
			{
				pVPInfo.WeekFirstWinDate = _1.Value;
			}
			_0024SPb._0024scd();
		}
	}

	public void _0024wbE(SouShenPVPBattleReportInfo _1, int _1)
	{
		if (_0024SPb.GuildHallInfo != null && _0024SPb.GuildHallInfo.PVPInfo != null)
		{
			List<SouShenPVPBattleReportInfo> battleReports = _0024SPb.GuildHallInfo.PVPInfo.BattleReports;
			battleReports.Insert(0, _1);
			while (battleReports.Count > _1 && _1 > 0)
			{
				battleReports.RemoveAt(battleReports.Count - 1);
			}
			_0024SPb._0024scd();
		}
	}

	public SouShenPVPBattleReportInfo _0024WbE(ulong _1)
	{
		if (_0024SPb.GuildHallInfo == null || _0024SPb.GuildHallInfo.PVPInfo == null)
		{
			return null;
		}
		foreach (SouShenPVPBattleReportInfo battleReport in _0024SPb.GuildHallInfo.PVPInfo.BattleReports)
		{
			if (battleReport.InstanceId == _1)
			{
				return battleReport;
			}
		}
		return null;
	}

	public SouShenCardPoolInfo _0024xbE(int _1)
	{
		if (!_0024SPb.SelectCardInfo.CardPools.TryGetValue(_1, out var value))
		{
			value = new SouShenCardPoolInfo(_1);
			_0024SPb.SelectCardInfo.CardPools.set_Item(_1, value);
			_0024SPb._0024scd();
		}
		return value;
	}

	public void _0024XbE(int _1, bool _1, DateTime _1)
	{
		SouShenCardPoolInfo souShenCardPoolInfo = _0024xbE(_1);
		souShenCardPoolInfo.SelectedTimes++;
		if (_1)
		{
			souShenCardPoolInfo.IsRareSelected = true;
		}
		souShenCardPoolInfo.LastSelectTime = _1;
		_0024SPb._0024scd();
	}

	public int _0024ybE(SouShenSelectCardPoolType _1)
	{
		int value = 0;
		if (!_0024SPb.SelectCardInfo.ContinuousSelectTimesWithoutRare.TryGetValue(_1, out value))
		{
			_0024SPb.SelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item(_1, value);
			_0024SPb._0024scd();
		}
		return value;
	}

	public void _0024YbE(SouShenSelectCardPoolType _1, int _1)
	{
		_0024SPb.SelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item(_1, _1);
		_0024SPb._0024scd();
	}

	public SouShenActiveTaskInfo _0024zbE()
	{
		if (_0024SPb.ActiveTaskInfo == null)
		{
			_0024SPb.ActiveTaskInfo = new SouShenActiveTaskInfo();
			_0024SPb._0024scd();
		}
		return _0024SPb.ActiveTaskInfo;
	}

	public void _0024ZbE()
	{
		if (_0024SPb.ActiveTaskInfo != null)
		{
			_0024SPb.ActiveTaskInfo.ActiveNumWhenGetReward = 0;
			_0024SPb.ActiveTaskInfo.GetActiveTaskTime = DateTime.MinValue;
			_0024SPb._0024scd();
		}
	}

	public void _0024aBE(DateTime _1)
	{
		if (_0024SPb.ActiveTaskInfo == null)
		{
			_0024SPb.ActiveTaskInfo = new SouShenActiveTaskInfo();
		}
		_0024SPb.ActiveTaskInfo.GetActiveTaskTime = _1;
		_0024SPb.ActiveTaskInfo.ActiveNumWhenGetReward = 0;
		_0024SPb._0024scd();
	}

	public void _0024ABE(int _1)
	{
		_0024SPb.ActiveTaskInfo.ActiveNumWhenGetReward = Math.Max(_1, _0024SPb.ActiveTaskInfo.ActiveNumWhenGetReward);
		_0024SPb._0024scd();
	}
}
