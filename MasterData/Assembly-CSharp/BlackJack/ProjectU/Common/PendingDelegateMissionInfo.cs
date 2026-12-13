using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PendingDelegateMissionInfo
{
	[CompilerGenerated]
	private int _0024peA;

	public List<int> Characters = new List<int>();

	[CompilerGenerated]
	private DelegateMissionGuildSharedInfo _0024PeA;

	[CompilerGenerated]
	private int _0024qeA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024peA;
		}
		[CompilerGenerated]
		set
		{
			_0024peA = value;
		}
	}

	public DelegateMissionGuildSharedInfo GuildSharedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PeA;
		}
		[CompilerGenerated]
		set
		{
			_0024PeA = value;
		}
	}

	public int ReduceTimeSecond
	{
		[CompilerGenerated]
		get
		{
			return _0024qeA;
		}
		[CompilerGenerated]
		set
		{
			_0024qeA = value;
		}
	}
}
