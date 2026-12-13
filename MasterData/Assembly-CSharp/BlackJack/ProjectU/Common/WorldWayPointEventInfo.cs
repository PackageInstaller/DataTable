using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WorldWayPointEventInfo
{
	[CompilerGenerated]
	private int _0024awA;

	[CompilerGenerated]
	private byte _0024AwA;

	[CompilerGenerated]
	private byte _0024bwA;

	[CompilerGenerated]
	private int _0024BwA;

	[CompilerGenerated]
	private int _0024cwA;

	[CompilerGenerated]
	private DateTime _0024CwA;

	[CompilerGenerated]
	private ConfigDataWayPointEventInfo _0024dwA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024awA;
		}
		[CompilerGenerated]
		set
		{
			_0024awA = value;
		}
	}

	public byte LastSelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024AwA;
		}
		[CompilerGenerated]
		set
		{
			_0024AwA = value;
		}
	}

	public byte SelectIndexMask
	{
		[CompilerGenerated]
		get
		{
			return _0024bwA;
		}
		[CompilerGenerated]
		set
		{
			_0024bwA = value;
		}
	}

	public int TotalCompletedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024BwA;
		}
		[CompilerGenerated]
		set
		{
			_0024BwA = value;
		}
	}

	public int DailyCompleteTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024cwA;
		}
		[CompilerGenerated]
		set
		{
			_0024cwA = value;
		}
	}

	public DateTime LastCompleteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024CwA;
		}
		[CompilerGenerated]
		set
		{
			_0024CwA = value;
		}
	}

	public ConfigDataWayPointEventInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024dwA;
		}
		[CompilerGenerated]
		set
		{
			_0024dwA = value;
		}
	}

	public WorldWayPointEventInfo(int _1)
	{
		EventId = _1;
		Config = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
	}
}
