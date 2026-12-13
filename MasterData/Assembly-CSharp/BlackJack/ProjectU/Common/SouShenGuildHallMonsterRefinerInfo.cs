using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenGuildHallMonsterRefinerInfo
{
	[CompilerGenerated]
	private List<int> _0024MRA;

	[CompilerGenerated]
	private DateTime _0024nRA;

	[CompilerGenerated]
	private ConfigDataSouShenGuildHallMonsterRefinerInfo _0024NRA;

	[CompilerGenerated]
	private ConfigDataSouShenMonsterRefinerNPCInfo _0024oRA;

	public int ID => GuildHallMonsterRefinerConf.ID;

	public int MonsterRefinerId => NPCMonsterRefinerConf.MonsterRefiner;

	public List<int> UnlockConditions => GuildHallMonsterRefinerConf.UnlockConds;

	public List<int> RolledCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024MRA;
		}
		[CompilerGenerated]
		set
		{
			_0024MRA = value;
		}
	}

	public DateTime WeightRestoreTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nRA;
		}
		[CompilerGenerated]
		set
		{
			_0024nRA = value;
		}
	}

	public ConfigDataSouShenGuildHallMonsterRefinerInfo GuildHallMonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024NRA;
		}
		[CompilerGenerated]
		set
		{
			_0024NRA = value;
		}
	}

	public ConfigDataSouShenMonsterRefinerNPCInfo NPCMonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024oRA;
		}
		[CompilerGenerated]
		set
		{
			_0024oRA = value;
		}
	}

	public SouShenGuildHallMonsterRefinerInfo(int _1, List<int> _1 = null, DateTime? _1 = null)
	{
		GuildHallMonsterRefinerConf = ConfigDataLoader.Instance.GetConfigDataSouShenGuildHallMonsterRefinerInfo(_1);
		NPCMonsterRefinerConf = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(GuildHallMonsterRefinerConf.ID);
		RolledCardIds = new List<int>();
		if (_1 != null && _1.Count > 0)
		{
			RolledCardIds.AddRange(_1);
		}
		WeightRestoreTime = DateTime.MinValue;
		if (_1.HasValue)
		{
			WeightRestoreTime = _1.Value;
		}
	}

	public bool _0024RLb(int _1)
	{
		if (GuildHallMonsterRefinerConf.UnlockConds.Count == 0)
		{
			return false;
		}
		return GuildHallMonsterRefinerConf.UnlockConds.Contains(_1);
	}

	public int _0024sLb(DateTime _1)
	{
		int guildHallBaseRate = GuildHallMonsterRefinerConf.GuildHallBaseRate;
		List<RewardCardInfo> list = _0024SLb();
		guildHallBaseRate += list.Count * ConfigDataSouShenConstInfo.ConstValue.GuildHallOneCardWeight;
		if (_1 <= WeightRestoreTime)
		{
			guildHallBaseRate = guildHallBaseRate * ConfigDataSouShenConstInfo.ConstValue.MonsterRefinerLeaveWeight / 100;
		}
		return guildHallBaseRate;
	}

	public List<RewardCardInfo> _0024SLb()
	{
		List<RewardCardInfo> list = new List<RewardCardInfo>();
		foreach (RewardCardInfo item in GuildHallMonsterRefinerConf.RewardCardsInfo)
		{
			if (!RolledCardIds.Contains(item.CardId))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool _0024tLb()
	{
		foreach (RewardCardInfo item in GuildHallMonsterRefinerConf.RewardCardsInfo)
		{
			if (!RolledCardIds.Contains(item.CardId))
			{
				return false;
			}
		}
		return true;
	}
}
