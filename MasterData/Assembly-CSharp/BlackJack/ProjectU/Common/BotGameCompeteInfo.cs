using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCompeteInfo
{
	[CompilerGenerated]
	private Dictionary<string, int> _0024jAA;

	[CompilerGenerated]
	private Dictionary<string, int> _0024JAA;

	[CompilerGenerated]
	private Dictionary<string, BotGameDisplayInfo> _0024kAA;

	[CompilerGenerated]
	private Dictionary<string, UserSummary> _0024KAA;

	public Dictionary<string, int> UserScores
	{
		[CompilerGenerated]
		get
		{
			return _0024jAA;
		}
		[CompilerGenerated]
		set
		{
			_0024jAA = value;
		}
	}

	public Dictionary<string, int> UserRanks
	{
		[CompilerGenerated]
		get
		{
			return _0024JAA;
		}
		[CompilerGenerated]
		set
		{
			_0024JAA = value;
		}
	}

	public Dictionary<string, BotGameDisplayInfo> UserDisplayInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024kAA;
		}
		[CompilerGenerated]
		set
		{
			_0024kAA = value;
		}
	}

	public Dictionary<string, UserSummary> UserSummaries
	{
		[CompilerGenerated]
		get
		{
			return _0024KAA;
		}
		[CompilerGenerated]
		set
		{
			_0024KAA = value;
		}
	}
}
