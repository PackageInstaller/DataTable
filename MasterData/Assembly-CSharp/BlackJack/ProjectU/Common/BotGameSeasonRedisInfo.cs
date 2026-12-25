using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameSeasonRedisInfo
{
	[CompilerGenerated]
	private int _0024PbA;

	[CompilerGenerated]
	private int _0024qbA;

	public Dictionary<int, BotGameMissionRedisInfo> GlobalMissionInfs = new Dictionary<int, BotGameMissionRedisInfo>();

	public Dictionary<int, BotGameBattleMissionRedisInfo> BattleMissionInfos = new Dictionary<int, BotGameBattleMissionRedisInfo>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024PbA;
		}
		[CompilerGenerated]
		set
		{
			_0024PbA = value;
		}
	}

	public int TotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024qbA;
		}
		[CompilerGenerated]
		set
		{
			_0024qbA = value;
		}
	}
}
