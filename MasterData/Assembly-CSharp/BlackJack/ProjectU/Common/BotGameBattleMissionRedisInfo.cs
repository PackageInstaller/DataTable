using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleMissionRedisInfo
{
	[CompilerGenerated]
	private int _0024XAA;

	public List<string> UserIds = new List<string>();

	public Dictionary<string, int> UserScores = new Dictionary<string, int>();

	[CompilerGenerated]
	private bool _0024yAA;

	public int Id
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

	public bool IsComplete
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
