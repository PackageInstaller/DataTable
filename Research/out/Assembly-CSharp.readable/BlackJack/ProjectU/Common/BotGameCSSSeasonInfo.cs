using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSSeasonInfo
{
	[CompilerGenerated]
	private int _0024wbA;

	[CompilerGenerated]
	private BotGameSeasonStage _0024WbA;

	[CompilerGenerated]
	private DateTime _0024xbA;

	[CompilerGenerated]
	private DateTime _0024XbA;

	[CompilerGenerated]
	private int _0024ybA;

	[CompilerGenerated]
	private int _0024YbA;

	public Dictionary<int, BotGameCSSMissionInfo> GlobalMissionInfos = new Dictionary<int, BotGameCSSMissionInfo>();

	public Dictionary<int, BotGameCSSBattleMissionInfo> BattleMissionInfos = new Dictionary<int, BotGameCSSBattleMissionInfo>();

	[CompilerGenerated]
	private bool _0024zbA;

	[CompilerGenerated]
	private BotGameChampionPlayerInfo _0024ZbA;

	[CompilerGenerated]
	private BotGamePopularityWinnerInfo _0024nCb;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024wbA;
		}
		[CompilerGenerated]
		set
		{
			_0024wbA = value;
		}
	}

	public BotGameSeasonStage CurStage
	{
		[CompilerGenerated]
		get
		{
			return _0024WbA;
		}
		[CompilerGenerated]
		set
		{
			_0024WbA = value;
		}
	}

	public DateTime MatchStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024xbA;
		}
		[CompilerGenerated]
		set
		{
			_0024xbA = value;
		}
	}

	public DateTime SeasonEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024XbA;
		}
		[CompilerGenerated]
		set
		{
			_0024XbA = value;
		}
	}

	public int TotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024ybA;
		}
		[CompilerGenerated]
		set
		{
			_0024ybA = value;
		}
	}

	public int GMTTotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024YbA;
		}
		[CompilerGenerated]
		set
		{
			_0024YbA = value;
		}
	}

	public bool SeasonReward
	{
		[CompilerGenerated]
		get
		{
			return _0024zbA;
		}
		[CompilerGenerated]
		set
		{
			_0024zbA = value;
		}
	}

	public BotGameChampionPlayerInfo ChampionPlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ZbA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZbA = value;
		}
	}

	public BotGamePopularityWinnerInfo PopularityWinner
	{
		[CompilerGenerated]
		get
		{
			return _0024nCb;
		}
		[CompilerGenerated]
		set
		{
			_0024nCb = value;
		}
	}

	public BotGameCSSSeasonInfo(int p1)
	{
		EntryId = p1;
		TotalBotPoints = 0;
		SeasonReward = false;
		CurStage = BotGameSeasonStage.WaitingStage;
	}

	public BotGameSeasonRedisInfo _0024cgb()
	{
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = new BotGameSeasonRedisInfo();
		botGameSeasonRedisInfo.EntryId = EntryId;
		botGameSeasonRedisInfo.TotalBotPoints = TotalBotPoints;
		foreach (KeyValuePair<int, BotGameCSSMissionInfo> globalMissionInfo in GlobalMissionInfos)
		{
			BotGameMissionRedisInfo botGameMissionRedisInfo = globalMissionInfo.Value._0024bgb();
			botGameSeasonRedisInfo.GlobalMissionInfs.set_Item(botGameMissionRedisInfo.Id, botGameMissionRedisInfo);
		}
		foreach (KeyValuePair<int, BotGameCSSBattleMissionInfo> battleMissionInfo in BattleMissionInfos)
		{
			BotGameBattleMissionRedisInfo botGameBattleMissionRedisInfo = battleMissionInfo.Value._0024Bgb();
			botGameSeasonRedisInfo.BattleMissionInfos.set_Item(botGameBattleMissionRedisInfo.Id, botGameBattleMissionRedisInfo);
		}
		return botGameSeasonRedisInfo;
	}

	public BotGameChampionRedisInfo _0024Cgb()
	{
		return new BotGameChampionRedisInfo
		{
			EntryId = EntryId,
			UserId = ChampionPlayerInfo.UserId,
			Name = ChampionPlayerInfo.Name,
			EquipTitleId = ChampionPlayerInfo.EquipTitleId,
			Level = ChampionPlayerInfo.Level,
			HeadIcon = ChampionPlayerInfo.HeadIcon,
			Score = ChampionPlayerInfo.Score,
			BattleDisplayInfo = ((ChampionPlayerInfo.BattleDisplayInfo == null) ? null : ChampionPlayerInfo.BattleDisplayInfo._0024XFb())
		};
	}
}
