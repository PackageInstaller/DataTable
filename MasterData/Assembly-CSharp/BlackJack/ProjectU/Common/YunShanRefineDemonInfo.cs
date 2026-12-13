using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRefineDemonInfo
{
	[CompilerGenerated]
	private int _0024VvA;

	[CompilerGenerated]
	private DateTime _0024wvA;

	public HashSet<int> CompletedFixOrders = new HashSet<int>();

	public int BestRecordScore
	{
		[CompilerGenerated]
		get
		{
			return _0024VvA;
		}
		[CompilerGenerated]
		set
		{
			_0024VvA = value;
		}
	}

	public DateTime BestRecordReachTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wvA;
		}
		[CompilerGenerated]
		set
		{
			_0024wvA = value;
		}
	}
}
