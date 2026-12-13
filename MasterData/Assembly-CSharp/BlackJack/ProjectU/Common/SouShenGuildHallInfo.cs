using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenGuildHallInfo
{
	[CompilerGenerated]
	private SouShenTimeInfo _0024KrA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024lrA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024LrA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupInfo> _0024mrA;

	[CompilerGenerated]
	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024MrA;

	[CompilerGenerated]
	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024nrA;

	[CompilerGenerated]
	private DateTime _0024NrA;

	[CompilerGenerated]
	private Dictionary<int, SouShenBossChallengeInfo> _0024orA;

	[CompilerGenerated]
	private Dictionary<int, SouShenMissionNPCInfo> _0024OrA;

	[CompilerGenerated]
	private int _0024prA;

	[CompilerGenerated]
	private bool _0024PrA;

	[CompilerGenerated]
	private SouShenPVPInfo _0024qrA;

	public SouShenTimeInfo DLCTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KrA;
		}
		[CompilerGenerated]
		set
		{
			_0024KrA = value;
		}
	}

	public Dictionary<int, int> MonsterCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024lrA;
		}
		[CompilerGenerated]
		set
		{
			_0024lrA = value;
		}
	}

	public Dictionary<int, int> SpellCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024LrA;
		}
		[CompilerGenerated]
		set
		{
			_0024LrA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupInfo> CardGroups
	{
		[CompilerGenerated]
		get
		{
			return _0024mrA;
		}
		[CompilerGenerated]
		set
		{
			_0024mrA = value;
		}
	}

	public Dictionary<int, SouShenGuildHallMonsterRefinerInfo> OnlinedMonsterRefiners
	{
		[CompilerGenerated]
		get
		{
			return _0024MrA;
		}
		[CompilerGenerated]
		set
		{
			_0024MrA = value;
		}
	}

	public Dictionary<int, SouShenGuildHallMonsterRefinerInfo> WaitOnlinedMonsterRefiners
	{
		[CompilerGenerated]
		get
		{
			return _0024nrA;
		}
		[CompilerGenerated]
		set
		{
			_0024nrA = value;
		}
	}

	public DateTime GuildHallMonsterRefinerLastFresh
	{
		[CompilerGenerated]
		get
		{
			return _0024NrA;
		}
		[CompilerGenerated]
		set
		{
			_0024NrA = value;
		}
	}

	public Dictionary<int, SouShenBossChallengeInfo> BossChallenges
	{
		[CompilerGenerated]
		get
		{
			return _0024orA;
		}
		[CompilerGenerated]
		set
		{
			_0024orA = value;
		}
	}

	public Dictionary<int, SouShenMissionNPCInfo> MissionNPCs
	{
		[CompilerGenerated]
		get
		{
			return _0024OrA;
		}
		[CompilerGenerated]
		set
		{
			_0024OrA = value;
		}
	}

	public int BattleSelectCardGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024prA;
		}
		[CompilerGenerated]
		set
		{
			_0024prA = value;
		}
	}

	public bool ResourceInited
	{
		[CompilerGenerated]
		get
		{
			return _0024PrA;
		}
		[CompilerGenerated]
		set
		{
			_0024PrA = value;
		}
	}

	public SouShenPVPInfo PVPInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024qrA;
		}
		[CompilerGenerated]
		set
		{
			_0024qrA = value;
		}
	}

	public SouShenGuildHallInfo()
	{
		ResourceInited = false;
		DLCTime = SouShenTimeInfo._0024Xlb();
		MonsterCardIds = new Dictionary<int, int>();
		SpellCardIds = new Dictionary<int, int>();
		CardGroups = new Dictionary<int, SouShenCardGroupInfo>();
		OnlinedMonsterRefiners = new Dictionary<int, SouShenGuildHallMonsterRefinerInfo>();
		WaitOnlinedMonsterRefiners = new Dictionary<int, SouShenGuildHallMonsterRefinerInfo>();
		GuildHallMonsterRefinerLastFresh = DateTime.MinValue;
		BossChallenges = new Dictionary<int, SouShenBossChallengeInfo>();
		MissionNPCs = new Dictionary<int, SouShenMissionNPCInfo>();
		BattleSelectCardGroupId = 0;
		PVPInfo = new SouShenPVPInfo();
	}

	public SouShenGuildHallMonsterRefinerInfo _0024rLb(int _1)
	{
		SouShenGuildHallMonsterRefinerInfo value = null;
		if (!OnlinedMonsterRefiners.TryGetValue(_1, out value) && !WaitOnlinedMonsterRefiners.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024RLb()
	{
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in OnlinedMonsterRefiners)
		{
			yield return onlinedMonsterRefiner.Value;
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> waitOnlinedMonsterRefiner in WaitOnlinedMonsterRefiners)
		{
			yield return waitOnlinedMonsterRefiner.Value;
		}
	}

	public SouShenMissionNPCInfo _0024sLb(int _1)
	{
		SouShenMissionNPCInfo value = null;
		if (!MissionNPCs.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public SouShenBossChallengeInfo _0024SLb(int _1)
	{
		if (!BossChallenges.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}
}
