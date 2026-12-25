using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FundInfo
{
	[CompilerGenerated]
	private int _0024sgA;

	[CompilerGenerated]
	private bool _0024SgA;

	[CompilerGenerated]
	private int _0024tgA;

	public HashSet<int> AlreadyGotRewardIds = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024sgA;
		}
		[CompilerGenerated]
		set
		{
			_0024sgA = value;
		}
	}

	public bool IsActive
	{
		[CompilerGenerated]
		get
		{
			return _0024SgA;
		}
		[CompilerGenerated]
		set
		{
			_0024SgA = value;
		}
	}

	public int SignDayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024tgA;
		}
		[CompilerGenerated]
		set
		{
			_0024tgA = value;
		}
	}
}
