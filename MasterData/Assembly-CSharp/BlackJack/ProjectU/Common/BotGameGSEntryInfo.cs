using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BotGameGSEntryInfo
{
	[CompilerGenerated]
	private int _0024tAA;

	[CompilerGenerated]
	private bool _0024TAA;

	[CompilerGenerated]
	private bool _0024uAA;

	[CompilerGenerated]
	private int _0024UAA;

	[CompilerGenerated]
	private int _0024vAA;

	[CompilerGenerated]
	private ulong _0024VAA;

	public Dictionary<int, bool> MissionRewardGet = new Dictionary<int, bool>();

	public Dictionary<int, bool> BattleMissionRewardGet = new Dictionary<int, bool>();

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	[CompilerGenerated]
	private DateTime _0024wAA;

	[CompilerGenerated]
	private DateTime _0024WAA;

	[CompilerGenerated]
	private ConfigDataBotGameEntryInfo _0024xAA;

	public int EntryId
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

	public bool IsJoin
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

	public bool IsSyncInstance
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

	public int BattleRewardScore
	{
		[CompilerGenerated]
		get
		{
			return _0024UAA;
		}
		[CompilerGenerated]
		set
		{
			_0024UAA = value;
		}
	}

	public int HisBattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024vAA;
		}
		[CompilerGenerated]
		set
		{
			_0024vAA = value;
		}
	}

	public ulong HisReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024VAA;
		}
		[CompilerGenerated]
		set
		{
			_0024VAA = value;
		}
	}

	public DateTime MatchStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wAA;
		}
		[CompilerGenerated]
		set
		{
			_0024wAA = value;
		}
	}

	public DateTime SeasonEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024WAA;
		}
		[CompilerGenerated]
		set
		{
			_0024WAA = value;
		}
	}

	public ConfigDataBotGameEntryInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024xAA;
		}
		[CompilerGenerated]
		set
		{
			_0024xAA = value;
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

	public BotGameSeasonStage _0024tfb(DateTime _1)
	{
		if (_1 < MatchStartTime)
		{
			return BotGameSeasonStage.WaitingStage;
		}
		if (_1 < _0024Tfb())
		{
			return BotGameSeasonStage.MatchStage;
		}
		if (_1 < _0024ufb())
		{
			return BotGameSeasonStage.BattleStage;
		}
		if (_1 < SeasonEndTime)
		{
			return BotGameSeasonStage.RewardStage;
		}
		return BotGameSeasonStage.EndStage;
	}

	public DateTime _0024Tfb()
	{
		return MatchStartTime.AddDays(Conf.MatchStageDays);
	}

	public DateTime _0024ufb()
	{
		return _0024Tfb().AddDays(Conf.BattleStageDays);
	}
}
