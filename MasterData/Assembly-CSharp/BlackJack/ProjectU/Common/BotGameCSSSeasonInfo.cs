using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSSeasonInfo
{
	[CompilerGenerated]
	private int _0024ebA;

	[CompilerGenerated]
	private BotGameSeasonStage _0024EbA;

	[CompilerGenerated]
	private DateTime _0024fbA;

	[CompilerGenerated]
	private DateTime _0024FbA;

	[CompilerGenerated]
	private int _0024gbA;

	[CompilerGenerated]
	private int _0024GbA;

	public Dictionary<int, BotGameCSSMissionInfo> GlobalMissionInfos = new Dictionary<int, BotGameCSSMissionInfo>();

	public Dictionary<int, BotGameCSSBattleMissionInfo> BattleMissionInfos = new Dictionary<int, BotGameCSSBattleMissionInfo>();

	[CompilerGenerated]
	private bool _0024hbA;

	[CompilerGenerated]
	private BotGameChampionPlayerInfo _0024HbA;

	public int EntryId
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

	public BotGameSeasonStage CurStage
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

	public DateTime MatchStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fbA;
		}
		[CompilerGenerated]
		set
		{
			_0024fbA = value;
		}
	}

	public DateTime SeasonEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024FbA;
		}
		[CompilerGenerated]
		set
		{
			_0024FbA = value;
		}
	}

	public int TotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024gbA;
		}
		[CompilerGenerated]
		set
		{
			_0024gbA = value;
		}
	}

	public int GMTTotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024GbA;
		}
		[CompilerGenerated]
		set
		{
			_0024GbA = value;
		}
	}

	public bool SeasonReward
	{
		[CompilerGenerated]
		get
		{
			return _0024hbA;
		}
		[CompilerGenerated]
		set
		{
			_0024hbA = value;
		}
	}

	public BotGameChampionPlayerInfo ChampionPlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024HbA;
		}
		[CompilerGenerated]
		set
		{
			_0024HbA = value;
		}
	}

	public BotGameCSSSeasonInfo(int _1)
	{
		EntryId = _1;
		TotalBotPoints = 0;
		SeasonReward = false;
		CurStage = BotGameSeasonStage.WaitingStage;
	}

	public BotGameSeasonRedisInfo _0024wfb()
	{
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = new BotGameSeasonRedisInfo();
		botGameSeasonRedisInfo.EntryId = EntryId;
		botGameSeasonRedisInfo.TotalBotPoints = TotalBotPoints;
		foreach (KeyValuePair<int, BotGameCSSMissionInfo> globalMissionInfo in GlobalMissionInfos)
		{
			BotGameMissionRedisInfo botGameMissionRedisInfo = globalMissionInfo.Value._0024vfb();
			botGameSeasonRedisInfo.GlobalMissionInfs.set_Item(botGameMissionRedisInfo.Id, botGameMissionRedisInfo);
		}
		foreach (KeyValuePair<int, BotGameCSSBattleMissionInfo> battleMissionInfo in BattleMissionInfos)
		{
			BotGameBattleMissionRedisInfo botGameBattleMissionRedisInfo = battleMissionInfo.Value._0024Vfb();
			botGameSeasonRedisInfo.BattleMissionInfos.set_Item(botGameBattleMissionRedisInfo.Id, botGameBattleMissionRedisInfo);
		}
		return botGameSeasonRedisInfo;
	}

	public BotGameChampionRedisInfo _0024Wfb()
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
			BattleDisplayInfo = ((ChampionPlayerInfo.BattleDisplayInfo == null) ? null : ChampionPlayerInfo.BattleDisplayInfo._0024Rfb())
		};
	}
}
