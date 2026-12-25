using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenGuildHallInfo
{
	[CompilerGenerated]
	private SouShenTimeInfo _0024osA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024OsA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024psA;

	[CompilerGenerated]
	private Dictionary<int, SouShenCardGroupInfo> _0024PsA;

	[CompilerGenerated]
	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024qsA;

	[CompilerGenerated]
	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024QsA;

	[CompilerGenerated]
	private DateTime _0024rsA;

	[CompilerGenerated]
	private Dictionary<int, SouShenBossChallengeInfo> _0024RsA;

	[CompilerGenerated]
	private Dictionary<int, SouShenMissionNPCInfo> _0024ssA;

	[CompilerGenerated]
	private int _0024SsA;

	[CompilerGenerated]
	private bool _0024tsA;

	[CompilerGenerated]
	private SouShenPVPInfo _0024TsA;

	public SouShenTimeInfo DLCTime
	{
		[CompilerGenerated]
		get
		{
			return _0024osA;
		}
		[CompilerGenerated]
		set
		{
			_0024osA = value;
		}
	}

	public Dictionary<int, int> MonsterCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024OsA;
		}
		[CompilerGenerated]
		set
		{
			_0024OsA = value;
		}
	}

	public Dictionary<int, int> SpellCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024psA;
		}
		[CompilerGenerated]
		set
		{
			_0024psA = value;
		}
	}

	public Dictionary<int, SouShenCardGroupInfo> CardGroups
	{
		[CompilerGenerated]
		get
		{
			return _0024PsA;
		}
		[CompilerGenerated]
		set
		{
			_0024PsA = value;
		}
	}

	public Dictionary<int, SouShenGuildHallMonsterRefinerInfo> OnlinedMonsterRefiners
	{
		[CompilerGenerated]
		get
		{
			return _0024qsA;
		}
		[CompilerGenerated]
		set
		{
			_0024qsA = value;
		}
	}

	public Dictionary<int, SouShenGuildHallMonsterRefinerInfo> WaitOnlinedMonsterRefiners
	{
		[CompilerGenerated]
		get
		{
			return _0024QsA;
		}
		[CompilerGenerated]
		set
		{
			_0024QsA = value;
		}
	}

	public DateTime GuildHallMonsterRefinerLastFresh
	{
		[CompilerGenerated]
		get
		{
			return _0024rsA;
		}
		[CompilerGenerated]
		set
		{
			_0024rsA = value;
		}
	}

	public Dictionary<int, SouShenBossChallengeInfo> BossChallenges
	{
		[CompilerGenerated]
		get
		{
			return _0024RsA;
		}
		[CompilerGenerated]
		set
		{
			_0024RsA = value;
		}
	}

	public Dictionary<int, SouShenMissionNPCInfo> MissionNPCs
	{
		[CompilerGenerated]
		get
		{
			return _0024ssA;
		}
		[CompilerGenerated]
		set
		{
			_0024ssA = value;
		}
	}

	public int BattleSelectCardGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024SsA;
		}
		[CompilerGenerated]
		set
		{
			_0024SsA = value;
		}
	}

	public bool ResourceInited
	{
		[CompilerGenerated]
		get
		{
			return _0024tsA;
		}
		[CompilerGenerated]
		set
		{
			_0024tsA = value;
		}
	}

	public SouShenPVPInfo PVPInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TsA;
		}
		[CompilerGenerated]
		set
		{
			_0024TsA = value;
		}
	}

	public SouShenGuildHallInfo()
	{
		ResourceInited = false;
		DLCTime = SouShenTimeInfo._0024hmb();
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

	public SouShenGuildHallMonsterRefinerInfo _0024AMb(int p1)
	{
		SouShenGuildHallMonsterRefinerInfo value = null;
		if (!OnlinedMonsterRefiners.TryGetValue(p1, out value) && !WaitOnlinedMonsterRefiners.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024bMb()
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

	public SouShenMissionNPCInfo _0024BMb(int p1)
	{
		SouShenMissionNPCInfo value = null;
		if (!MissionNPCs.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public SouShenBossChallengeInfo _0024cMb(int p1)
	{
		if (!BossChallenges.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}
}
