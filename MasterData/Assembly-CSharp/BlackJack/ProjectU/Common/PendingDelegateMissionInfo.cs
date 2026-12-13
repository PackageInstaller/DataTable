using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PendingDelegateMissionInfo
{
	[CompilerGenerated]
	private int _0024meA;

	public List<int> Characters = new List<int>();

	[CompilerGenerated]
	private DelegateMissionGuildSharedInfo _0024MeA;

	[CompilerGenerated]
	private int _0024neA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024meA;
		}
		[CompilerGenerated]
		set
		{
			_0024meA = value;
		}
	}

	public DelegateMissionGuildSharedInfo GuildSharedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024MeA;
		}
		[CompilerGenerated]
		set
		{
			_0024MeA = value;
		}
	}

	public int ReduceTimeSecond
	{
		[CompilerGenerated]
		get
		{
			return _0024neA;
		}
		[CompilerGenerated]
		set
		{
			_0024neA = value;
		}
	}
}
