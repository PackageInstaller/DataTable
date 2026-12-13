using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FundInfo
{
	[CompilerGenerated]
	private int _0024agA;

	[CompilerGenerated]
	private bool _0024AgA;

	[CompilerGenerated]
	private int _0024bgA;

	public HashSet<int> AlreadyGotRewardIds = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024agA;
		}
		[CompilerGenerated]
		set
		{
			_0024agA = value;
		}
	}

	public bool IsActive
	{
		[CompilerGenerated]
		get
		{
			return _0024AgA;
		}
		[CompilerGenerated]
		set
		{
			_0024AgA = value;
		}
	}

	public int SignDayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024bgA;
		}
		[CompilerGenerated]
		set
		{
			_0024bgA = value;
		}
	}
}
