using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WorldWayPointEventInfo
{
	[CompilerGenerated]
	private int _0024juA;

	[CompilerGenerated]
	private byte _0024JuA;

	[CompilerGenerated]
	private byte _0024kuA;

	[CompilerGenerated]
	private int _0024KuA;

	[CompilerGenerated]
	private int _0024luA;

	[CompilerGenerated]
	private DateTime _0024LuA;

	[CompilerGenerated]
	private ConfigDataWayPointEventInfo _0024muA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024juA;
		}
		[CompilerGenerated]
		set
		{
			_0024juA = value;
		}
	}

	public byte LastSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024JuA;
		}
		[CompilerGenerated]
		set
		{
			_0024JuA = value;
		}
	}

	public byte SelectIndexMask
	{
		[CompilerGenerated]
		get
		{
			return _0024kuA;
		}
		[CompilerGenerated]
		set
		{
			_0024kuA = value;
		}
	}

	public int TotalCompletedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024KuA;
		}
		[CompilerGenerated]
		set
		{
			_0024KuA = value;
		}
	}

	public int DailyCompleteTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024luA;
		}
		[CompilerGenerated]
		set
		{
			_0024luA = value;
		}
	}

	public DateTime LastCompleteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024LuA;
		}
		[CompilerGenerated]
		set
		{
			_0024LuA = value;
		}
	}

	public ConfigDataWayPointEventInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024muA;
		}
		[CompilerGenerated]
		set
		{
			_0024muA = value;
		}
	}

	public WorldWayPointEventInfo(int _1)
	{
		EventId = _1;
		Config = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
	}
}
