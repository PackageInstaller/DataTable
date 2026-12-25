using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSMissionInfo
{
	[CompilerGenerated]
	private int _0024ubA;

	public HashSet<string> UserIds = new HashSet<string>();

	public List<string> DisplayUserIds = new List<string>();

	[CompilerGenerated]
	private bool _0024UbA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024ubA;
		}
		[CompilerGenerated]
		set
		{
			_0024ubA = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024UbA;
		}
		[CompilerGenerated]
		set
		{
			_0024UbA = value;
		}
	}

	public BotGameCSSMissionInfo()
	{
		IsComplete = false;
	}

	public BotGameMissionRedisInfo _0024bgb()
	{
		BotGameMissionRedisInfo botGameMissionRedisInfo = new BotGameMissionRedisInfo();
		botGameMissionRedisInfo.Id = Id;
		botGameMissionRedisInfo.UserIds.AddRange(DisplayUserIds);
		botGameMissionRedisInfo.IsComplete = IsComplete;
		botGameMissionRedisInfo.TotalUsers = UserIds.Count;
		return botGameMissionRedisInfo;
	}
}
