using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenGuildHallMonsterRefinerInfo
{
	[CompilerGenerated]
	private List<int> _0024FsA;

	[CompilerGenerated]
	private DateTime _0024gsA;

	[CompilerGenerated]
	private ConfigDataSouShenGuildHallMonsterRefinerInfo _0024GsA;

	[CompilerGenerated]
	private ConfigDataSouShenMonsterRefinerNPCInfo _0024hsA;

	public int ID => GuildHallMonsterRefinerConf.ID;

	public int MonsterRefinerId => NPCMonsterRefinerConf.MonsterRefiner;

	public List<int> UnlockConditions => GuildHallMonsterRefinerConf.UnlockConds;

	public List<int> RolledCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024FsA;
		}
		[CompilerGenerated]
		set
		{
			_0024FsA = value;
		}
	}

	public DateTime WeightRestoreTime
	{
		[CompilerGenerated]
		get
		{
			return _0024gsA;
		}
		[CompilerGenerated]
		set
		{
			_0024gsA = value;
		}
	}

	public ConfigDataSouShenGuildHallMonsterRefinerInfo GuildHallMonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024GsA;
		}
		[CompilerGenerated]
		set
		{
			_0024GsA = value;
		}
	}

	public ConfigDataSouShenMonsterRefinerNPCInfo NPCMonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024hsA;
		}
		[CompilerGenerated]
		set
		{
			_0024hsA = value;
		}
	}

	public SouShenGuildHallMonsterRefinerInfo(int p1, List<int> p2 = null, DateTime? p3 = null)
	{
		GuildHallMonsterRefinerConf = ConfigDataLoader.Instance.GetConfigDataSouShenGuildHallMonsterRefinerInfo(p1);
		NPCMonsterRefinerConf = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(GuildHallMonsterRefinerConf.ID);
		RolledCardIds = new List<int>();
		if (p2 != null && p2.Count > 0)
		{
			RolledCardIds.AddRange(p2);
		}
		WeightRestoreTime = DateTime.MinValue;
		if (p3.HasValue)
		{
			WeightRestoreTime = p3.Value;
		}
	}

	public bool _0024Xmb(int p1)
	{
		if (GuildHallMonsterRefinerConf.UnlockConds.Count == 0)
		{
			return false;
		}
		return GuildHallMonsterRefinerConf.UnlockConds.Contains(p1);
	}

	public int _0024ymb(DateTime p1)
	{
		int guildHallBaseRate = GuildHallMonsterRefinerConf.GuildHallBaseRate;
		List<RewardCardInfo> list = _0024Ymb();
		guildHallBaseRate += list.Count * ConfigDataSouShenConstInfo.ConstValue.GuildHallOneCardWeight;
		if (p1 <= WeightRestoreTime)
		{
			guildHallBaseRate = guildHallBaseRate * ConfigDataSouShenConstInfo.ConstValue.MonsterRefinerLeaveWeight / 100;
		}
		return guildHallBaseRate;
	}

	public List<RewardCardInfo> _0024Ymb()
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

	public bool _0024zmb()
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
