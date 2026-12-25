using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WorldWayPointEventInfo
{
	[CompilerGenerated]
	private int _0024VwA;

	[CompilerGenerated]
	private byte _0024wwA;

	[CompilerGenerated]
	private byte _0024WwA;

	[CompilerGenerated]
	private int _0024xwA;

	[CompilerGenerated]
	private int _0024XwA;

	[CompilerGenerated]
	private DateTime _0024ywA;

	[CompilerGenerated]
	private ConfigDataWayPointEventInfo _0024YwA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024VwA;
		}
		[CompilerGenerated]
		set
		{
			_0024VwA = value;
		}
	}

	public byte LastSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024wwA;
		}
		[CompilerGenerated]
		set
		{
			_0024wwA = value;
		}
	}

	public byte SelectIndexMask
	{
		[CompilerGenerated]
		get
		{
			return _0024WwA;
		}
		[CompilerGenerated]
		set
		{
			_0024WwA = value;
		}
	}

	public int TotalCompletedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024xwA;
		}
		[CompilerGenerated]
		set
		{
			_0024xwA = value;
		}
	}

	public int DailyCompleteTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024XwA;
		}
		[CompilerGenerated]
		set
		{
			_0024XwA = value;
		}
	}

	public DateTime LastCompleteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ywA;
		}
		[CompilerGenerated]
		set
		{
			_0024ywA = value;
		}
	}

	public ConfigDataWayPointEventInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024YwA;
		}
		[CompilerGenerated]
		set
		{
			_0024YwA = value;
		}
	}

	public WorldWayPointEventInfo(int p1)
	{
		EventId = p1;
		Config = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
	}
}
