using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSSeasonInfo
{
	[CompilerGenerated]
	private int _0024bbA;

	[CompilerGenerated]
	private BotGameSeasonStage _0024BbA;

	[CompilerGenerated]
	private DateTime _0024cbA;

	[CompilerGenerated]
	private DateTime _0024CbA;

	[CompilerGenerated]
	private int _0024dbA;

	[CompilerGenerated]
	private int _0024DbA;

	public Dictionary<int, BotGameCSSMissionInfo> GlobalMissionInfos = new Dictionary<int, BotGameCSSMissionInfo>();

	public Dictionary<int, BotGameCSSBattleMissionInfo> BattleMissionInfos = new Dictionary<int, BotGameCSSBattleMissionInfo>();

	[CompilerGenerated]
	private bool _0024ebA;

	[CompilerGenerated]
	private BotGameChampionPlayerInfo _0024EbA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024bbA;
		}
		[CompilerGenerated]
		set
		{
			_0024bbA = value;
		}
	}

	public BotGameSeasonStage CurStage
	{
		[CompilerGenerated]
		get
		{
			return _0024BbA;
		}
		[CompilerGenerated]
		set
		{
			_0024BbA = value;
		}
	}

	public DateTime MatchStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024cbA;
		}
		[CompilerGenerated]
		set
		{
			_0024cbA = value;
		}
	}

	public DateTime SeasonEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024CbA;
		}
		[CompilerGenerated]
		set
		{
			_0024CbA = value;
		}
	}

	public int TotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024dbA;
		}
		[CompilerGenerated]
		set
		{
			_0024dbA = value;
		}
	}

	public int GMTTotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024DbA;
		}
		[CompilerGenerated]
		set
		{
			_0024DbA = value;
		}
	}

	public bool SeasonReward
	{
		[CompilerGenerated]
		get
		{
			return _0024ebA;
		}
		[CompilerGenerated]
		set
		{
			_0024ebA = value;
		}
	}

	public BotGameChampionPlayerInfo ChampionPlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024EbA;
		}
		[CompilerGenerated]
		set
		{
			_0024EbA = value;
		}
	}

	public BotGameCSSSeasonInfo(int _1)
	{
		EntryId = _1;
		TotalBotPoints = 0;
		SeasonReward = false;
		CurStage = BotGameSeasonStage.WaitingStage;
	}

	public BotGameSeasonRedisInfo _0024Ufb()
	{
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = new BotGameSeasonRedisInfo();
		botGameSeasonRedisInfo.EntryId = EntryId;
		botGameSeasonRedisInfo.TotalBotPoints = TotalBotPoints;
		foreach (KeyValuePair<int, BotGameCSSMissionInfo> globalMissionInfo in GlobalMissionInfos)
		{
			BotGameMissionRedisInfo botGameMissionRedisInfo = globalMissionInfo.Value._0024Tfb();
			botGameSeasonRedisInfo.GlobalMissionInfs.set_Item(botGameMissionRedisInfo.Id, botGameMissionRedisInfo);
		}
		foreach (KeyValuePair<int, BotGameCSSBattleMissionInfo> battleMissionInfo in BattleMissionInfos)
		{
			BotGameBattleMissionRedisInfo botGameBattleMissionRedisInfo = battleMissionInfo.Value._0024ufb();
			botGameSeasonRedisInfo.BattleMissionInfos.set_Item(botGameBattleMissionRedisInfo.Id, botGameBattleMissionRedisInfo);
		}
		return botGameSeasonRedisInfo;
	}

	public BotGameChampionRedisInfo _0024vfb()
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
			BattleDisplayInfo = ((ChampionPlayerInfo.BattleDisplayInfo == null) ? null : ChampionPlayerInfo.BattleDisplayInfo._0024qfb())
		};
	}
}
