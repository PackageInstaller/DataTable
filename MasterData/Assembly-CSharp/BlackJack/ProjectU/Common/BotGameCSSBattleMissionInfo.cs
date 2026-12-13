using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSBattleMissionInfo
{
	[CompilerGenerated]
	private int _0024dbA;

	public List<string> UserIds = new List<string>();

	public Dictionary<string, int> UserScores = new Dictionary<string, int>();

	[CompilerGenerated]
	private bool _0024DbA;

	public int Id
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

	public bool IsComplete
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

	public BotGameCSSBattleMissionInfo()
	{
		IsComplete = false;
	}

	public BotGameBattleMissionRedisInfo _0024Vfb()
	{
		BotGameBattleMissionRedisInfo botGameBattleMissionRedisInfo = new BotGameBattleMissionRedisInfo();
		botGameBattleMissionRedisInfo.Id = Id;
		botGameBattleMissionRedisInfo.UserIds.AddRange(UserIds);
		foreach (KeyValuePair<string, int> userScore in UserScores)
		{
			botGameBattleMissionRedisInfo.UserScores.set_Item(userScore.Key, userScore.Value);
		}
		botGameBattleMissionRedisInfo.IsComplete = IsComplete;
		return botGameBattleMissionRedisInfo;
	}
}
