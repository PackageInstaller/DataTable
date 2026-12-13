using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class GuildActivityInfo
{
	[CompilerGenerated]
	private ulong _0024CiA;

	[CompilerGenerated]
	private GuildActivityType _0024diA;

	[CompilerGenerated]
	private int _0024DiA;

	[CompilerGenerated]
	private DateTime _0024eiA;

	[CompilerGenerated]
	private DateTime _0024EiA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024CiA;
		}
		[CompilerGenerated]
		set
		{
			_0024CiA = value;
		}
	}

	public GuildActivityType ActivityType
	{
		[CompilerGenerated]
		get
		{
			return _0024diA;
		}
		[CompilerGenerated]
		set
		{
			_0024diA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024DiA;
		}
		[CompilerGenerated]
		set
		{
			_0024DiA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024eiA;
		}
		[CompilerGenerated]
		set
		{
			_0024eiA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024EiA;
		}
		[CompilerGenerated]
		set
		{
			_0024EiA = value;
		}
	}
}
