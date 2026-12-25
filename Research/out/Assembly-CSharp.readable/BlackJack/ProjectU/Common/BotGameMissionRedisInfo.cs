using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameMissionRedisInfo
{
	[CompilerGenerated]
	private int _0024wAA;

	public List<string> UserIds = new List<string>();

	[CompilerGenerated]
	private int _0024WAA;

	[CompilerGenerated]
	private bool _0024xAA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024wAA;
		}
		[CompilerGenerated]
		set
		{
			_0024wAA = value;
		}
	}

	public int TotalUsers
	{
		[CompilerGenerated]
		get
		{
			return _0024WAA;
		}
		[CompilerGenerated]
		set
		{
			_0024WAA = value;
		}
	}

	public bool IsComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024xAA;
		}
		[CompilerGenerated]
		set
		{
			_0024xAA = value;
		}
	}
}
