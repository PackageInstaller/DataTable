using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCompeteInfo
{
	[CompilerGenerated]
	private Dictionary<string, int> _0024bbA;

	[CompilerGenerated]
	private Dictionary<string, int> _0024BbA;

	[CompilerGenerated]
	private Dictionary<string, BotGameDisplayInfo> _0024cbA;

	[CompilerGenerated]
	private Dictionary<string, UserSummary> _0024CbA;

	public Dictionary<string, int> UserScores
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

	public Dictionary<string, int> UserRanks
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

	public Dictionary<string, BotGameDisplayInfo> UserDisplayInfos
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

	public Dictionary<string, UserSummary> UserSummaries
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
}
