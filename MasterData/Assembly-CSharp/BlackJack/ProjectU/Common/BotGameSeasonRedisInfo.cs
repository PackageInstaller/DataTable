using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameSeasonRedisInfo
{
	[CompilerGenerated]
	private int _0024UAA;

	[CompilerGenerated]
	private int _0024vAA;

	public Dictionary<int, BotGameMissionRedisInfo> GlobalMissionInfs = new Dictionary<int, BotGameMissionRedisInfo>();

	public Dictionary<int, BotGameBattleMissionRedisInfo> BattleMissionInfos = new Dictionary<int, BotGameBattleMissionRedisInfo>();

	public int EntryId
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

	public int TotalBotPoints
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
}
