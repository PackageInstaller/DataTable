using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BotGameGSEntryInfo
{
	[CompilerGenerated]
	private int _0024qAA;

	[CompilerGenerated]
	private bool _0024QAA;

	[CompilerGenerated]
	private bool _0024rAA;

	[CompilerGenerated]
	private int _0024RAA;

	[CompilerGenerated]
	private int _0024sAA;

	[CompilerGenerated]
	private ulong _0024SAA;

	public Dictionary<int, bool> MissionRewardGet = new Dictionary<int, bool>();

	public Dictionary<int, bool> BattleMissionRewardGet = new Dictionary<int, bool>();

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	[CompilerGenerated]
	private DateTime _0024tAA;

	[CompilerGenerated]
	private DateTime _0024TAA;

	[CompilerGenerated]
	private ConfigDataBotGameEntryInfo _0024uAA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024qAA;
		}
		[CompilerGenerated]
		set
		{
			_0024qAA = value;
		}
	}

	public bool IsJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024QAA;
		}
		[CompilerGenerated]
		set
		{
			_0024QAA = value;
		}
	}

	public bool IsSyncInstance
	{
		[CompilerGenerated]
		get
		{
			return _0024rAA;
		}
		[CompilerGenerated]
		set
		{
			_0024rAA = value;
		}
	}

	public int BattleRewardScore
	{
		[CompilerGenerated]
		get
		{
			return _0024RAA;
		}
		[CompilerGenerated]
		set
		{
			_0024RAA = value;
		}
	}

	public int HisBattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024sAA;
		}
		[CompilerGenerated]
		set
		{
			_0024sAA = value;
		}
	}

	public ulong HisReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024SAA;
		}
		[CompilerGenerated]
		set
		{
			_0024SAA = value;
		}
	}

	public DateTime MatchStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024tAA;
		}
		[CompilerGenerated]
		set
		{
			_0024tAA = value;
		}
	}

	public DateTime SeasonEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024TAA;
		}
		[CompilerGenerated]
		set
		{
			_0024TAA = value;
		}
	}

	public ConfigDataBotGameEntryInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024uAA;
		}
		[CompilerGenerated]
		set
		{
			_0024uAA = value;
		}
	}

	public BotGameGSEntryInfo(int _1)
	{
		EntryId = _1;
		IsJoin = false;
		BattleRewardScore = 0;
		HisBattleScore = 0;
		Conf = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1);
	}

	public BotGameSeasonStage _0024Rfb(DateTime _1)
	{
		if (_1 < MatchStartTime)
		{
			return BotGameSeasonStage.WaitingStage;
		}
		if (_1 < _0024sfb())
		{
			return BotGameSeasonStage.MatchStage;
		}
		if (_1 < _0024Sfb())
		{
			return BotGameSeasonStage.BattleStage;
		}
		if (_1 < SeasonEndTime)
		{
			return BotGameSeasonStage.RewardStage;
		}
		return BotGameSeasonStage.EndStage;
	}

	public DateTime _0024sfb()
	{
		return MatchStartTime.AddDays(Conf.MatchStageDays);
	}

	public DateTime _0024Sfb()
	{
		return _0024sfb().AddDays(Conf.BattleStageDays);
	}
}
