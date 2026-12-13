using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameMissionRedisInfo
{
	[CompilerGenerated]
	private int _0024eAA;

	public List<string> UserIds = new List<string>();

	[CompilerGenerated]
	private int _0024EAA;

	[CompilerGenerated]
	private bool _0024fAA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024eAA;
		}
		[CompilerGenerated]
		set
		{
			_0024eAA = value;
		}
	}

	public int TotalUsers
	{
		[CompilerGenerated]
		get
		{
			return _0024EAA;
		}
		[CompilerGenerated]
		set
		{
			_0024EAA = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024fAA;
		}
		[CompilerGenerated]
		set
		{
			_0024fAA = value;
		}
	}
}
