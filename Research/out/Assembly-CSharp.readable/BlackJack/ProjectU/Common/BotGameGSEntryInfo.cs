using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BotGameGSEntryInfo
{
	[CompilerGenerated]
	private int _0024lbA;

	[CompilerGenerated]
	private bool _0024LbA;

	[CompilerGenerated]
	private bool _0024mbA;

	[CompilerGenerated]
	private int _0024MbA;

	[CompilerGenerated]
	private int _0024nbA;

	[CompilerGenerated]
	private ulong _0024NbA;

	public Dictionary<int, bool> MissionRewardGet = new Dictionary<int, bool>();

	public Dictionary<int, bool> BattleMissionRewardGet = new Dictionary<int, bool>();

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	[CompilerGenerated]
	private DateTime _0024obA;

	[CompilerGenerated]
	private DateTime _0024ObA;

	[CompilerGenerated]
	private ConfigDataBotGameEntryInfo _0024pbA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024lbA;
		}
		[CompilerGenerated]
		set
		{
			_0024lbA = value;
		}
	}

	public bool IsJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024LbA;
		}
		[CompilerGenerated]
		set
		{
			_0024LbA = value;
		}
	}

	public bool IsSyncInstance
	{
		[CompilerGenerated]
		get
		{
			return _0024mbA;
		}
		[CompilerGenerated]
		set
		{
			_0024mbA = value;
		}
	}

	public int BattleRewardScore
	{
		[CompilerGenerated]
		get
		{
			return _0024MbA;
		}
		[CompilerGenerated]
		set
		{
			_0024MbA = value;
		}
	}

	public int HisBattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024nbA;
		}
		[CompilerGenerated]
		set
		{
			_0024nbA = value;
		}
	}

	public ulong HisReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024NbA;
		}
		[CompilerGenerated]
		set
		{
			_0024NbA = value;
		}
	}

	public DateTime MatchStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024obA;
		}
		[CompilerGenerated]
		set
		{
			_0024obA = value;
		}
	}

	public DateTime SeasonEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ObA;
		}
		[CompilerGenerated]
		set
		{
			_0024ObA = value;
		}
	}

	public ConfigDataBotGameEntryInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024pbA;
		}
		[CompilerGenerated]
		set
		{
			_0024pbA = value;
		}
	}

	public BotGameGSEntryInfo(int p1)
	{
		EntryId = p1;
		IsJoin = false;
		BattleRewardScore = 0;
		HisBattleScore = 0;
		Conf = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p1);
	}

	public BotGameSeasonStage _0024zFb(DateTime p1)
	{
		if (p1 < MatchStartTime)
		{
			return BotGameSeasonStage.WaitingStage;
		}
		if (p1 < _0024ZFb())
		{
			return BotGameSeasonStage.MatchStage;
		}
		if (p1 < _0024agb())
		{
			return BotGameSeasonStage.BattleStage;
		}
		if (p1 < SeasonEndTime)
		{
			return BotGameSeasonStage.RewardStage;
		}
		return BotGameSeasonStage.EndStage;
	}

	public DateTime _0024ZFb()
	{
		return MatchStartTime.AddDays(Conf.MatchStageDays);
	}

	public DateTime _0024agb()
	{
		return _0024ZFb().AddDays(Conf.BattleStageDays);
	}
}
