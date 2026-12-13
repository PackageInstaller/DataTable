using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRefineDemonInfo
{
	[CompilerGenerated]
	private int _0024MxA;

	[CompilerGenerated]
	private DateTime _0024nxA;

	public HashSet<int> CompletedFixOrders = new HashSet<int>();

	public int BestRecordScore
	{
		[CompilerGenerated]
		get
		{
			return _0024MxA;
		}
		[CompilerGenerated]
		set
		{
			_0024MxA = value;
		}
	}

	public DateTime BestRecordReachTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nxA;
		}
		[CompilerGenerated]
		set
		{
			_0024nxA = value;
		}
	}
}
