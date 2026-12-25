using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class GuildActivityInfo
{
	[CompilerGenerated]
	private ulong _0024UiA;

	[CompilerGenerated]
	private GuildActivityType _0024viA;

	[CompilerGenerated]
	private int _0024ViA;

	[CompilerGenerated]
	private DateTime _0024wiA;

	[CompilerGenerated]
	private DateTime _0024WiA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024UiA;
		}
		[CompilerGenerated]
		set
		{
			_0024UiA = value;
		}
	}

	public GuildActivityType ActivityType
	{
		[CompilerGenerated]
		get
		{
			return _0024viA;
		}
		[CompilerGenerated]
		set
		{
			_0024viA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024ViA;
		}
		[CompilerGenerated]
		set
		{
			_0024ViA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wiA;
		}
		[CompilerGenerated]
		set
		{
			_0024wiA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024WiA;
		}
		[CompilerGenerated]
		set
		{
			_0024WiA = value;
		}
	}
}
