using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameSeasonRedisInfo
{
	[CompilerGenerated]
	private int _0024XAA;

	[CompilerGenerated]
	private int _0024yAA;

	public Dictionary<int, BotGameMissionRedisInfo> GlobalMissionInfs = new Dictionary<int, BotGameMissionRedisInfo>();

	public Dictionary<int, BotGameBattleMissionRedisInfo> BattleMissionInfos = new Dictionary<int, BotGameBattleMissionRedisInfo>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024XAA;
		}
		[CompilerGenerated]
		set
		{
			_0024XAA = value;
		}
	}

	public int TotalBotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024yAA;
		}
		[CompilerGenerated]
		set
		{
			_0024yAA = value;
		}
	}
}
