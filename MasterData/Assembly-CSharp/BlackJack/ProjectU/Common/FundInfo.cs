using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FundInfo
{
	[CompilerGenerated]
	private int _0024xFA;

	[CompilerGenerated]
	private bool _0024XFA;

	[CompilerGenerated]
	private int _0024yFA;

	public HashSet<int> AlreadyGotRewardIds = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024xFA;
		}
		[CompilerGenerated]
		set
		{
			_0024xFA = value;
		}
	}

	public bool IsActive
	{
		[CompilerGenerated]
		get
		{
			return _0024XFA;
		}
		[CompilerGenerated]
		set
		{
			_0024XFA = value;
		}
	}

	public int SignDayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024yFA;
		}
		[CompilerGenerated]
		set
		{
			_0024yFA = value;
		}
	}
}
