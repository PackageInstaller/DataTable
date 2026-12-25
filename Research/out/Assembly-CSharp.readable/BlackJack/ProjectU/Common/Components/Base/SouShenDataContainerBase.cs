using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SouShenDataContainerBase : ISouShenDataContainerBase
{
	private SouShenDataSectionBase _0024Ltb;

	public virtual void _0024igD(SouShenDataSectionBase p1)
	{
		_0024Ltb = p1;
	}

	public SouShenGuildHallInfo _0024BjE()
	{
		return _0024Ltb.GuildHallInfo;
	}

	public IEnumerable<SouShenCardGroupInfo> _0024cjE()
	{
		return _0024Ltb.GuildHallInfo.CardGroups.Values;
	}

	public int _0024CjE()
	{
		return _0024Ltb.GuildHallInfo.CardGroups.Count;
	}

	public int _0024djE(int p1)
	{
		if (_0024CjE() >= p1)
		{
			return 0;
		}
		List<int> list = new List<int>();
		for (int i = 1; i <= p1; i++)
		{
			list.Add(i);
		}
		foreach (SouShenCardGroupInfo item in _0024cjE())
		{
			list.Remove(item.GroupId);
		}
		if (list.Count == 0)
		{
			return 0;
		}
		return list.get_Item(0);
	}

	public SouShenCardGroupInfo _0024DjE(int p1)
	{
		if (!_0024Ltb.GuildHallInfo.CardGroups.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024ejE(List<int> p1)
	{
		if (p1.Count == 0)
		{
			return false;
		}
		List<int> list = _0024fjE();
		if (p1.Count != list.Count)
		{
			return false;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) != list.get_Item(i))
			{
				return true;
			}
		}
		int num = 0;
		foreach (SouShenCardGroupInfo item in _0024cjE())
		{
			if (item.SortId > num)
			{
				num = item.SortId;
			}
		}
		if (num > p1.Count)
		{
			return true;
		}
		return false;
	}

	public void _0024EjE(List<int> p1)
	{
		if (p1.Count != _0024Ltb.GuildHallInfo.CardGroups.Count)
		{
			return;
		}
		for (int i = 1; i <= p1.Count; i++)
		{
			int p2 = p1.get_Item(i - 1);
			SouShenCardGroupInfo souShenCardGroupInfo = _0024DjE(p2);
			if (souShenCardGroupInfo != null)
			{
				souShenCardGroupInfo.SortId = i;
			}
		}
		_0024Ltb._0024wHd();
	}

	public List<int> _0024fjE()
	{
		List<int> list = new List<int>();
		List<SouShenCardGroupInfo> list2 = new List<SouShenCardGroupInfo>();
		foreach (SouShenCardGroupInfo item in _0024cjE())
		{
			list2.Add(item);
		}
		if (list2.Count == 0)
		{
			return list;
		}
		list2.Sort((SouShenCardGroupInfo p1, SouShenCardGroupInfo p2) => p1.SortId - p2.SortId);
		foreach (SouShenCardGroupInfo item2 in list2)
		{
			list.Add(item2.GroupId);
		}
		return list;
	}

	public SouShenCardGroupInfo _0024FjE(int p1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo();
		souShenCardGroupInfo.GroupId = p1;
		souShenCardGroupInfo.SortId = _0024Tuc();
		_0024Ltb.GuildHallInfo.CardGroups.set_Item(souShenCardGroupInfo.GroupId, souShenCardGroupInfo);
		_0024Ltb._0024wHd();
		return souShenCardGroupInfo;
	}

	protected int _0024Tuc()
	{
		int num = 0;
		foreach (KeyValuePair<int, SouShenCardGroupInfo> cardGroup in _0024Ltb.GuildHallInfo.CardGroups)
		{
			SouShenCardGroupInfo value = cardGroup.Value;
			if (value.SortId > num)
			{
				num = value.SortId;
			}
		}
		return num + 1;
	}

	public void _0024gjE(int p1)
	{
		if (_0024Ltb.GuildHallInfo.CardGroups.Remove(p1))
		{
			_0024Ltb._0024wHd();
		}
	}

	public void _0024GjE(int p1, string p2)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024DjE(p1);
		if (souShenCardGroupInfo != null)
		{
			souShenCardGroupInfo.GroupName = p2;
			_0024Ltb._0024wHd();
		}
	}

	public void _0024hjE(bool p1, int p2, int p3, bool p4)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024DjE(p2);
		if (souShenCardGroupInfo == null)
		{
			return;
		}
		if (p1)
		{
			if (p4)
			{
				souShenCardGroupInfo.MonsterRefinerId = p3;
			}
			else
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p3);
				if (configDataSouShenCardInfo == null)
				{
					return;
				}
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
				{
					souShenCardGroupInfo._0024Qmb(p3);
				}
				else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
				{
					souShenCardGroupInfo._0024Rmb(p3);
				}
				else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
				{
					souShenCardGroupInfo._0024Smb(p3);
				}
			}
		}
		else if (p4)
		{
			souShenCardGroupInfo.MonsterRefinerId = 0;
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p3);
			if (configDataSouShenCardInfo2 == null)
			{
				return;
			}
			if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Character)
			{
				souShenCardGroupInfo._0024rmb(p3);
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				souShenCardGroupInfo._0024smb(p3);
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				souShenCardGroupInfo._0024tmb(p3);
			}
		}
		_0024Ltb._0024wHd();
	}

	public void _0024HjE(int p1, int p2, int p3, bool p4, bool p5)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024DjE(p1);
		if (souShenCardGroupInfo != null && souShenCardGroupInfo._0024Tmb(p2, p3, p4, p5))
		{
			_0024Ltb._0024wHd();
		}
	}

	public void _0024ijE(int p1, int p2, int p3, int p4)
	{
		if (p3 <= 0 || p4 <= 0)
		{
			return;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024DjE(p1);
		if (souShenCardGroupInfo != null)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024qmb(p2);
			if (souShenCardGroupCharacterInfo != null && souShenCardGroupCharacterInfo._0024lmb(p3, p4))
			{
				_0024Ltb._0024wHd();
			}
		}
	}

	public void _0024IjE(int p1, SouShenCardGroupExportInfo p2)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024DjE(p1);
		if (souShenCardGroupInfo != null && p2 != null)
		{
			souShenCardGroupInfo._0024Nmb(p2);
			_0024Ltb._0024wHd();
		}
	}

	public int _0024jjE(int p1, SouShenCardType p2)
	{
		int value = 0;
		switch (p2)
		{
		case SouShenCardType.SouShenCardType_Monster:
			if (!_0024Ltb.GuildHallInfo.MonsterCardIds.TryGetValue(p1, out value))
			{
				return 0;
			}
			break;
		case SouShenCardType.SouShenCardType_Spell:
			if (!_0024Ltb.GuildHallInfo.SpellCardIds.TryGetValue(p1, out value))
			{
				return 0;
			}
			break;
		}
		return value;
	}

	public int _0024JjE(int p1, SouShenCardType p2, int p3)
	{
		int value = 0;
		switch (p2)
		{
		case SouShenCardType.SouShenCardType_Monster:
			_0024Ltb.GuildHallInfo.MonsterCardIds.TryGetValue(p1, out value);
			value += p3;
			_0024Ltb.GuildHallInfo.MonsterCardIds.set_Item(p1, value);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024Ltb.GuildHallInfo.SpellCardIds.TryGetValue(p1, out value);
			value += p3;
			_0024Ltb.GuildHallInfo.SpellCardIds.set_Item(p1, value);
			break;
		}
		_0024Ltb._0024wHd();
		return value;
	}

	public void _0024kjE(int p1, SouShenCardType p2, int p3)
	{
		int value = 0;
		switch (p2)
		{
		case SouShenCardType.SouShenCardType_Monster:
			_0024Ltb.GuildHallInfo.MonsterCardIds.TryGetValue(p1, out value);
			value -= p3;
			if (value <= 0)
			{
				_0024Ltb.GuildHallInfo.MonsterCardIds.Remove(p1);
			}
			else
			{
				_0024Ltb.GuildHallInfo.MonsterCardIds.set_Item(p1, value);
			}
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024Ltb.GuildHallInfo.SpellCardIds.TryGetValue(p1, out value);
			value -= p3;
			if (value <= 0)
			{
				_0024Ltb.GuildHallInfo.SpellCardIds.Remove(p1);
			}
			else
			{
				_0024Ltb.GuildHallInfo.SpellCardIds.set_Item(p1, value);
			}
			break;
		}
		_0024Ltb._0024wHd();
	}

	public void _0024KjE(int p1)
	{
		if (_0024Ltb.GuildHallInfo == null || _0024Ltb.GuildHallInfo.DLCTime == null)
		{
			return;
		}
		SouShenTimeInfo dLCTime = _0024Ltb.GuildHallInfo.DLCTime;
		for (int i = 1; i <= p1; i++)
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
		_0024Ltb._0024wHd();
	}

	public void _0024ljE(SouShenGuildHallMonsterRefinerInfo p1)
	{
		if (_0024Ltb.GuildHallInfo != null && _0024Ltb.GuildHallInfo._0024AMb(p1.ID) == null)
		{
			_0024Ltb.GuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(p1.ID, p1);
			_0024Ltb._0024wHd();
		}
	}

	public void _0024LjE(DateTime p1)
	{
		if (_0024Ltb.GuildHallInfo != null)
		{
			_0024Ltb.GuildHallInfo.GuildHallMonsterRefinerLastFresh = p1;
			_0024Ltb._0024wHd();
		}
	}

	public void _0024mjE(List<int> p1)
	{
		if (_0024Ltb.GuildHallInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in _0024Ltb.GuildHallInfo.OnlinedMonsterRefiners)
		{
			_0024Ltb.GuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(onlinedMonsterRefiner.Key, onlinedMonsterRefiner.Value);
		}
		_0024Ltb.GuildHallInfo.OnlinedMonsterRefiners.Clear();
		foreach (int item in p1)
		{
			if (_0024Ltb.GuildHallInfo.WaitOnlinedMonsterRefiners.TryGetValue(item, out var value))
			{
				_0024Ltb.GuildHallInfo.WaitOnlinedMonsterRefiners.Remove(item);
				_0024Ltb.GuildHallInfo.OnlinedMonsterRefiners.set_Item(value.ID, value);
			}
		}
		_0024Ltb._0024wHd();
	}

	public void _0024MjE(int p1, DateTime p2, List<int> p3)
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024BjE();
		if (souShenGuildHallInfo == null)
		{
			return;
		}
		SouShenGuildHallMonsterRefinerInfo value = souShenGuildHallInfo._0024AMb(p1);
		if (value == null)
		{
			return;
		}
		if (p3 != null && p3.Count > 0)
		{
			foreach (int item in p3)
			{
				if (!value.RolledCardIds.Contains(item))
				{
					value.RolledCardIds.Add(item);
				}
			}
		}
		value.WeightRestoreTime = p2;
		if (souShenGuildHallInfo.OnlinedMonsterRefiners.TryGetValue(p1, out value))
		{
			souShenGuildHallInfo.OnlinedMonsterRefiners.Remove(p1);
			souShenGuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(value.ID, value);
		}
		_0024Ltb._0024wHd();
	}

	public void _0024njE(SouShenMissionNPCInfo p1)
	{
		if (_0024Ltb.GuildHallInfo != null && _0024Ltb.GuildHallInfo._0024BMb(p1.ID) == null)
		{
			p1.UnLocked = true;
			_0024Ltb.GuildHallInfo.MissionNPCs.set_Item(p1.ID, p1);
			_0024Ltb._0024wHd();
		}
	}

	public void _0024NjE(int p1)
	{
		if (_0024Ltb.GuildHallInfo != null)
		{
			SouShenMissionNPCInfo souShenMissionNPCInfo = _0024Ltb.GuildHallInfo._0024BMb(p1);
			if (souShenMissionNPCInfo != null)
			{
				souShenMissionNPCInfo.UnLocked = true;
				souShenMissionNPCInfo.Completed = true;
				_0024Ltb._0024wHd();
			}
		}
	}

	public void _0024ojE(SouShenBossChallengeInfo p1)
	{
		if (_0024Ltb.GuildHallInfo != null && _0024Ltb.GuildHallInfo._0024cMb(p1.Id) == null)
		{
			p1.Unlocked = true;
			_0024Ltb.GuildHallInfo.BossChallenges.set_Item(p1.Id, p1);
			_0024Ltb._0024wHd();
		}
	}

	public void _0024OjE(int p1, int p2)
	{
		if (_0024Ltb.GuildHallInfo != null)
		{
			SouShenBossChallengeInfo souShenBossChallengeInfo = _0024Ltb.GuildHallInfo._0024cMb(p1);
			if (souShenBossChallengeInfo != null && p2 > souShenBossChallengeInfo.DamageMax)
			{
				souShenBossChallengeInfo.DamageMax = p2;
				_0024Ltb._0024wHd();
			}
		}
	}

	public void _0024PjE(SouShenAchieveType p1)
	{
		if (!_0024Ltb.AchievmentTypeInfoDict.TryGetValue((int)p1, out var value))
		{
			value = new SouShenAchievementTypeInfo
			{
				AchievementType = p1
			};
			_0024Ltb.AchievmentTypeInfoDict.set_Item((int)p1, value);
		}
		value.IsRewardGained = true;
		_0024Ltb._0024wHd();
	}

	public bool _0024qjE(SouShenAchieveType p1)
	{
		if (!_0024Ltb.AchievmentTypeInfoDict.TryGetValue((int)p1, out var value))
		{
			return false;
		}
		return value.IsRewardGained;
	}

	public void _0024QjE(SouShenAchieveType p1, int p2)
	{
		if (!_0024Ltb.AchievmentTypeInfoDict.TryGetValue((int)p1, out var value))
		{
			value = new SouShenAchievementTypeInfo
			{
				AchievementType = p1
			};
			_0024Ltb.AchievmentTypeInfoDict.set_Item((int)p1, value);
		}
		value.AchievementPoint = p2;
		_0024Ltb._0024wHd();
	}

	public int _0024rjE(SouShenAchieveType p1)
	{
		if (!_0024Ltb.AchievmentTypeInfoDict.TryGetValue((int)p1, out var value))
		{
			return 0;
		}
		return value.AchievementPoint;
	}

	public void _0024pjE(int p1)
	{
		if (_0024Ltb.GuildHallInfo != null)
		{
			_0024Ltb.GuildHallInfo.BattleSelectCardGroupId = p1;
			_0024Ltb._0024wHd();
		}
	}

	public void _0024RjE(int p1)
	{
		if (_0024Ltb.FinishedExploreEvents.Add(p1))
		{
			_0024Ltb._0024wHd();
		}
	}

	public bool _0024sjE(int p1)
	{
		return _0024Ltb.FinishedExploreEvents.Contains(p1);
	}

	public void _0024SjE(int p1)
	{
		if (_0024Ltb.FinishedExploreEvents.Remove(p1))
		{
			_0024Ltb._0024wHd();
		}
	}

	public void _0024tjE(List<int> p1, DateTime p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (int item in p1)
		{
			if (!_0024Ltb.ExploreEventStartTimes.ContainsKey(item))
			{
				_0024Ltb.ExploreEventStartTimes.Add(item, p2);
				flag = true;
			}
		}
		if (flag)
		{
			_0024Ltb._0024wHd();
		}
	}

	public bool _0024TjE(int p1, out DateTime p2)
	{
		return _0024Ltb.ExploreEventStartTimes.TryGetValue(p1, out p2);
	}

	public void _0024ujE(int p1)
	{
		if (_0024Ltb.ExploreEventStartTimes.Remove(p1))
		{
			_0024Ltb._0024wHd();
		}
	}

	public void _0024UjE(int p1, DateTime? p2)
	{
		if (_0024Ltb.GuildHallInfo != null && _0024Ltb.GuildHallInfo.PVPInfo != null)
		{
			SouShenPVPInfo pVPInfo = _0024Ltb.GuildHallInfo.PVPInfo;
			pVPInfo.WeekFirstWinState = p1;
			if (p2.HasValue)
			{
				pVPInfo.WeekFirstWinDate = p2.Value;
			}
			_0024Ltb._0024wHd();
		}
	}

	public void _0024vjE(SouShenPVPBattleReportInfo p1, int p2)
	{
		if (_0024Ltb.GuildHallInfo != null && _0024Ltb.GuildHallInfo.PVPInfo != null)
		{
			List<SouShenPVPBattleReportInfo> battleReports = _0024Ltb.GuildHallInfo.PVPInfo.BattleReports;
			battleReports.Insert(0, p1);
			while (battleReports.Count > p2 && p2 > 0)
			{
				battleReports.RemoveAt(battleReports.Count - 1);
			}
			_0024Ltb._0024wHd();
		}
	}

	public SouShenPVPBattleReportInfo _0024VjE(ulong p1)
	{
		if (_0024Ltb.GuildHallInfo == null || _0024Ltb.GuildHallInfo.PVPInfo == null)
		{
			return null;
		}
		foreach (SouShenPVPBattleReportInfo battleReport in _0024Ltb.GuildHallInfo.PVPInfo.BattleReports)
		{
			if (battleReport.InstanceId == p1)
			{
				return battleReport;
			}
		}
		return null;
	}

	public SouShenCardPoolInfo _0024wjE(int p1)
	{
		if (!_0024Ltb.SelectCardInfo.CardPools.TryGetValue(p1, out var value))
		{
			value = new SouShenCardPoolInfo(p1);
			_0024Ltb.SelectCardInfo.CardPools.set_Item(p1, value);
			_0024Ltb._0024wHd();
		}
		return value;
	}

	public void _0024WjE(int p1, bool p2, DateTime p3)
	{
		SouShenCardPoolInfo souShenCardPoolInfo = _0024wjE(p1);
		souShenCardPoolInfo.SelectedTimes++;
		if (p2)
		{
			souShenCardPoolInfo.IsRareSelected = true;
		}
		souShenCardPoolInfo.LastSelectTime = p3;
		_0024Ltb._0024wHd();
	}

	public int _0024xjE(SouShenSelectCardPoolType p1)
	{
		int value = 0;
		if (!_0024Ltb.SelectCardInfo.ContinuousSelectTimesWithoutRare.TryGetValue(p1, out value))
		{
			_0024Ltb.SelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item(p1, value);
			_0024Ltb._0024wHd();
		}
		return value;
	}

	public void _0024XjE(SouShenSelectCardPoolType p1, int p2)
	{
		_0024Ltb.SelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item(p1, p2);
		_0024Ltb._0024wHd();
	}

	public SouShenActiveTaskInfo _0024yjE()
	{
		if (_0024Ltb.ActiveTaskInfo == null)
		{
			_0024Ltb.ActiveTaskInfo = new SouShenActiveTaskInfo();
			_0024Ltb._0024wHd();
		}
		return _0024Ltb.ActiveTaskInfo;
	}

	public void _0024YjE()
	{
		if (_0024Ltb.ActiveTaskInfo != null)
		{
			_0024Ltb.ActiveTaskInfo.ActiveNumWhenGetReward = 0;
			_0024Ltb.ActiveTaskInfo.GetActiveTaskTime = DateTime.MinValue;
			_0024Ltb._0024wHd();
		}
	}

	public void _0024zjE(DateTime p1)
	{
		if (_0024Ltb.ActiveTaskInfo == null)
		{
			_0024Ltb.ActiveTaskInfo = new SouShenActiveTaskInfo();
		}
		_0024Ltb.ActiveTaskInfo.GetActiveTaskTime = p1;
		_0024Ltb.ActiveTaskInfo.ActiveNumWhenGetReward = 0;
		_0024Ltb._0024wHd();
	}

	public void _0024ZjE(int p1)
	{
		_0024Ltb.ActiveTaskInfo.ActiveNumWhenGetReward = Math.Max(p1, _0024Ltb.ActiveTaskInfo.ActiveNumWhenGetReward);
		_0024Ltb._0024wHd();
	}
}
