using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RandomEvent : WorldWayPointEventInfo
{
	[CompilerGenerated]
	private int _0024fwA;

	[CompilerGenerated]
	private long _0024FwA;

	public int WayPointId
	{
		[CompilerGenerated]
		get
		{
			return _0024fwA;
		}
		[CompilerGenerated]
		set
		{
			_0024fwA = value;
		}
	}

	public long ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024FwA;
		}
		[CompilerGenerated]
		set
		{
			_0024FwA = value;
		}
	}

	public RandomEvent(int _1)
		: base(_1)
	{
	}

	public bool _0024inb(DateTime _1)
	{
		return ExpiredTime <= _1.Ticks;
	}

	public bool _0024Inb(DateTime _1)
	{
		return _0024inb(_1);
	}
}
