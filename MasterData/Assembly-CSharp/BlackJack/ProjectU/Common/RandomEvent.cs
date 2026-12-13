using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RandomEvent : WorldWayPointEventInfo
{
	[CompilerGenerated]
	private int _0024ouA;

	[CompilerGenerated]
	private long _0024OuA;

	public int WayPointId
	{
		[CompilerGenerated]
		get
		{
			return _0024ouA;
		}
		[CompilerGenerated]
		set
		{
			_0024ouA = value;
		}
	}

	public long ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OuA;
		}
		[CompilerGenerated]
		set
		{
			_0024OuA = value;
		}
	}

	public RandomEvent(int _1)
		: base(_1)
	{
	}

	public bool _0024Enb(DateTime _1)
	{
		return ExpiredTime <= _1.Ticks;
	}

	public bool _0024fnb(DateTime _1)
	{
		return _0024Enb(_1);
	}
}
