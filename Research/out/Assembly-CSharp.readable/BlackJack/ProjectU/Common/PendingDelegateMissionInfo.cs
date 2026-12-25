using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PendingDelegateMissionInfo
{
	[CompilerGenerated]
	private int _0024hEA;

	public List<int> Characters = new List<int>();

	[CompilerGenerated]
	private DelegateMissionGuildSharedInfo _0024HEA;

	[CompilerGenerated]
	private int _0024iEA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024hEA;
		}
		[CompilerGenerated]
		set
		{
			_0024hEA = value;
		}
	}

	public DelegateMissionGuildSharedInfo GuildSharedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024HEA;
		}
		[CompilerGenerated]
		set
		{
			_0024HEA = value;
		}
	}

	public int ReduceTimeSecond
	{
		[CompilerGenerated]
		get
		{
			return _0024iEA;
		}
		[CompilerGenerated]
		set
		{
			_0024iEA = value;
		}
	}
}
