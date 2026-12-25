using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRefineDemonInfo
{
	[CompilerGenerated]
	private int _0024iXA;

	[CompilerGenerated]
	private DateTime _0024IXA;

	public HashSet<int> CompletedFixOrders = new HashSet<int>();

	public int BestRecordScore
	{
		[CompilerGenerated]
		get
		{
			return _0024iXA;
		}
		[CompilerGenerated]
		set
		{
			_0024iXA = value;
		}
	}

	public DateTime BestRecordReachTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IXA;
		}
		[CompilerGenerated]
		set
		{
			_0024IXA = value;
		}
	}
}
