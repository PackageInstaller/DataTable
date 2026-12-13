using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSMissionInfo
{
	[CompilerGenerated]
	private int _0024zAA;

	public HashSet<string> UserIds = new HashSet<string>();

	public List<string> DisplayUserIds = new List<string>();

	[CompilerGenerated]
	private bool _0024ZAA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024zAA;
		}
		[CompilerGenerated]
		set
		{
			_0024zAA = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024ZAA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZAA = value;
		}
	}

	public BotGameCSSMissionInfo()
	{
		IsComplete = false;
	}

	public BotGameMissionRedisInfo _0024Tfb()
	{
		BotGameMissionRedisInfo botGameMissionRedisInfo = new BotGameMissionRedisInfo();
		botGameMissionRedisInfo.Id = Id;
		botGameMissionRedisInfo.UserIds.AddRange(DisplayUserIds);
		botGameMissionRedisInfo.IsComplete = IsComplete;
		botGameMissionRedisInfo.TotalUsers = UserIds.Count;
		return botGameMissionRedisInfo;
	}
}
