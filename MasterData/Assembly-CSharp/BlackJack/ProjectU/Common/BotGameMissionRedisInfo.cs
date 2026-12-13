using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameMissionRedisInfo
{
	[CompilerGenerated]
	private int _0024bAA;

	public List<string> UserIds = new List<string>();

	[CompilerGenerated]
	private int _0024BAA;

	[CompilerGenerated]
	private bool _0024cAA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024bAA;
		}
		[CompilerGenerated]
		set
		{
			_0024bAA = value;
		}
	}

	public int TotalUsers
	{
		[CompilerGenerated]
		get
		{
			return _0024BAA;
		}
		[CompilerGenerated]
		set
		{
			_0024BAA = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024cAA;
		}
		[CompilerGenerated]
		set
		{
			_0024cAA = value;
		}
	}
}
