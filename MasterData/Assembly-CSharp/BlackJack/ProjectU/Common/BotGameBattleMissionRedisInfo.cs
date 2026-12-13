using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleMissionRedisInfo
{
	[CompilerGenerated]
	private int _0024FAA;

	public List<string> UserIds = new List<string>();

	public Dictionary<string, int> UserScores = new Dictionary<string, int>();

	[CompilerGenerated]
	private bool _0024gAA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024FAA;
		}
		[CompilerGenerated]
		set
		{
			_0024FAA = value;
		}
	}

	public bool IsComplete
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
}
