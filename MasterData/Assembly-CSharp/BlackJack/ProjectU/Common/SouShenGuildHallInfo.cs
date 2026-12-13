using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenGuildHallInfo
{
	[CompilerGenerated]
	private SouShenTimeInfo _0024vRA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024VRA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024wRA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupInfo> _0024WRA;

	[CompilerGenerated]
	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024xRA;

	[CompilerGenerated]
	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024XRA;

	[CompilerGenerated]
	private DateTime _0024yRA;

	[CompilerGenerated]
	private Dictionary<int, SouShenBossChallengeInfo> _0024YRA;

	[CompilerGenerated]
	private Dictionary<int, SouShenMissionNPCInfo> _0024zRA;

	[CompilerGenerated]
	private int _0024ZRA;

	[CompilerGenerated]
	private bool _0024asA;

	[CompilerGenerated]
	private SouShenPVPInfo _0024AsA;

	public SouShenTimeInfo DLCTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vRA;
		}
		[CompilerGenerated]
		set
		{
			_0024vRA = value;
		}
	}

	public Dictionary<int, int> MonsterCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024VRA;
		}
		[CompilerGenerated]
		set
		{
			_0024VRA = value;
		}
	}

	public Dictionary<int, int> SpellCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024wRA;
		}
		[CompilerGenerated]
		set
		{
			_0024wRA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupInfo> CardGroups
	{
		[CompilerGenerated]
		get
		{
			return _0024WRA;
		}
		[CompilerGenerated]
		set
		{
			_0024WRA = value;
		}
	}

	public Dictionary<int, SouShenGuildHallMonsterRefinerInfo> OnlinedMonsterRefiners
	{
		[CompilerGenerated]
		get
		{
			return _0024xRA;
		}
		[CompilerGenerated]
		set
		{
			_0024xRA = value;
		}
	}

	public Dictionary<int, SouShenGuildHallMonsterRefinerInfo> WaitOnlinedMonsterRefiners
	{
		[CompilerGenerated]
		get
		{
			return _0024XRA;
		}
		[CompilerGenerated]
		set
		{
			_0024XRA = value;
		}
	}

	public DateTime GuildHallMonsterRefinerLastFresh
	{
		[CompilerGenerated]
		get
		{
			return _0024yRA;
		}
		[CompilerGenerated]
		set
		{
			_0024yRA = value;
		}
	}

	public Dictionary<int, SouShenBossChallengeInfo> BossChallenges
	{
		[CompilerGenerated]
		get
		{
			return _0024YRA;
		}
		[CompilerGenerated]
		set
		{
			_0024YRA = value;
		}
	}

	public Dictionary<int, SouShenMissionNPCInfo> MissionNPCs
	{
		[CompilerGenerated]
		get
		{
			return _0024zRA;
		}
		[CompilerGenerated]
		set
		{
			_0024zRA = value;
		}
	}

	public int BattleSelectCardGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZRA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZRA = value;
		}
	}

	public bool ResourceInited
	{
		[CompilerGenerated]
		get
		{
			return _0024asA;
		}
		[CompilerGenerated]
		set
		{
			_0024asA = value;
		}
	}

	public SouShenPVPInfo PVPInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024AsA;
		}
		[CompilerGenerated]
		set
		{
			_0024AsA = value;
		}
	}

	public SouShenGuildHallInfo()
	{
		ResourceInited = false;
		DLCTime = SouShenTimeInfo._0024bLb();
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

	public SouShenGuildHallMonsterRefinerInfo _0024ULb(int _1)
	{
		SouShenGuildHallMonsterRefinerInfo value = null;
		if (!OnlinedMonsterRefiners.TryGetValue(_1, out value) && !WaitOnlinedMonsterRefiners.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024vLb()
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

	public SouShenMissionNPCInfo _0024VLb(int _1)
	{
		SouShenMissionNPCInfo value = null;
		if (!MissionNPCs.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public SouShenBossChallengeInfo _0024wLb(int _1)
	{
		if (!BossChallenges.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}
}
