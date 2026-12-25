using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RandomEvent : WorldWayPointEventInfo
{
	[CompilerGenerated]
	private int _0024AWA;

	[CompilerGenerated]
	private long _0024bWA;

	public int WayPointId
	{
		[CompilerGenerated]
		get
		{
			return _0024AWA;
		}
		[CompilerGenerated]
		set
		{
			_0024AWA = value;
		}
	}

	public long ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024bWA;
		}
		[CompilerGenerated]
		set
		{
			_0024bWA = value;
		}
	}

	public RandomEvent(int p1)
		: base(p1)
	{
	}

	public bool _0024oNb(DateTime p1)
	{
		return ExpiredTime <= p1.Ticks;
	}

	public bool _0024ONb(DateTime p1)
	{
		return _0024oNb(p1);
	}
}
