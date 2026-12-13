using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleMissionRedisInfo
{
	[CompilerGenerated]
	private int _0024CAA;

	public List<string> UserIds = new List<string>();

	public Dictionary<string, int> UserScores = new Dictionary<string, int>();

	[CompilerGenerated]
	private bool _0024dAA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024CAA;
		}
		[CompilerGenerated]
		set
		{
			_0024CAA = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024dAA;
		}
		[CompilerGenerated]
		set
		{
			_0024dAA = value;
		}
	}
}
