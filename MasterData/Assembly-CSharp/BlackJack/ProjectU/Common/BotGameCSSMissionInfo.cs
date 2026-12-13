using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCSSMissionInfo
{
	[CompilerGenerated]
	private int _0024cbA;

	public HashSet<string> UserIds = new HashSet<string>();

	public List<string> DisplayUserIds = new List<string>();

	[CompilerGenerated]
	private bool _0024CbA;

	public int Id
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

	public bool IsComplete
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

	public BotGameCSSMissionInfo()
	{
		IsComplete = false;
	}

	public BotGameMissionRedisInfo _0024vfb()
	{
		BotGameMissionRedisInfo botGameMissionRedisInfo = new BotGameMissionRedisInfo();
		botGameMissionRedisInfo.Id = Id;
		botGameMissionRedisInfo.UserIds.AddRange(DisplayUserIds);
		botGameMissionRedisInfo.IsComplete = IsComplete;
		botGameMissionRedisInfo.TotalUsers = UserIds.Count;
		return botGameMissionRedisInfo;
	}
}
