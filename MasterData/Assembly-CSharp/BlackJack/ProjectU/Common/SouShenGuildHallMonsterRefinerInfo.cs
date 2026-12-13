using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenGuildHallMonsterRefinerInfo
{
	[CompilerGenerated]
	private List<int> _0024crA;

	[CompilerGenerated]
	private DateTime _0024CrA;

	[CompilerGenerated]
	private ConfigDataSouShenGuildHallMonsterRefinerInfo _0024drA;

	[CompilerGenerated]
	private ConfigDataSouShenMonsterRefinerNPCInfo _0024DrA;

	public int ID => GuildHallMonsterRefinerConf.ID;

	public int MonsterRefinerId => NPCMonsterRefinerConf.MonsterRefiner;

	public List<int> UnlockConditions => GuildHallMonsterRefinerConf.UnlockConds;

	public List<int> RolledCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024crA;
		}
		[CompilerGenerated]
		set
		{
			_0024crA = value;
		}
	}

	public DateTime WeightRestoreTime
	{
		[CompilerGenerated]
		get
		{
			return _0024CrA;
		}
		[CompilerGenerated]
		set
		{
			_0024CrA = value;
		}
	}

	public ConfigDataSouShenGuildHallMonsterRefinerInfo GuildHallMonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024drA;
		}
		[CompilerGenerated]
		set
		{
			_0024drA = value;
		}
	}

	public ConfigDataSouShenMonsterRefinerNPCInfo NPCMonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024DrA;
		}
		[CompilerGenerated]
		set
		{
			_0024DrA = value;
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

	public bool _0024oLb(int _1)
	{
		if (GuildHallMonsterRefinerConf.UnlockConds.Count == 0)
		{
			return false;
		}
		return GuildHallMonsterRefinerConf.UnlockConds.Contains(_1);
	}

	public int _0024OLb(DateTime _1)
	{
		int guildHallBaseRate = GuildHallMonsterRefinerConf.GuildHallBaseRate;
		List<RewardCardInfo> list = _0024pLb();
		guildHallBaseRate += list.Count * ConfigDataSouShenConstInfo.ConstValue.GuildHallOneCardWeight;
		if (_1 <= WeightRestoreTime)
		{
			guildHallBaseRate = guildHallBaseRate * ConfigDataSouShenConstInfo.ConstValue.MonsterRefinerLeaveWeight / 100;
		}
		return guildHallBaseRate;
	}

	public List<RewardCardInfo> _0024pLb()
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

	public bool _0024PLb()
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
