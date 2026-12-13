using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameCompeteInfo
{
	[CompilerGenerated]
	private Dictionary<string, int> _0024gAA;

	[CompilerGenerated]
	private Dictionary<string, int> _0024GAA;

	[CompilerGenerated]
	private Dictionary<string, BotGameDisplayInfo> _0024hAA;

	[CompilerGenerated]
	private Dictionary<string, UserSummary> _0024HAA;

	public Dictionary<string, int> UserScores
	{
		[CompilerGenerated]
		get
		{
			return _0024gAA;
		}
		[CompilerGenerated]
		set
		{
			_0024gAA = value;
		}
	}

	public Dictionary<string, int> UserRanks
	{
		[CompilerGenerated]
		get
		{
			return _0024GAA;
		}
		[CompilerGenerated]
		set
		{
			_0024GAA = value;
		}
	}

	public Dictionary<string, BotGameDisplayInfo> UserDisplayInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024hAA;
		}
		[CompilerGenerated]
		set
		{
			_0024hAA = value;
		}
	}

	public Dictionary<string, UserSummary> UserSummaries
	{
		[CompilerGenerated]
		get
		{
			return _0024HAA;
		}
		[CompilerGenerated]
		set
		{
			_0024HAA = value;
		}
	}
}
