using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class GuildActivityInfo
{
	[CompilerGenerated]
	private ulong _0024ZHA;

	[CompilerGenerated]
	private GuildActivityType _0024aiA;

	[CompilerGenerated]
	private int _0024AiA;

	[CompilerGenerated]
	private DateTime _0024biA;

	[CompilerGenerated]
	private DateTime _0024BiA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZHA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZHA = value;
		}
	}

	public GuildActivityType ActivityType
	{
		[CompilerGenerated]
		get
		{
			return _0024aiA;
		}
		[CompilerGenerated]
		set
		{
			_0024aiA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024AiA;
		}
		[CompilerGenerated]
		set
		{
			_0024AiA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024biA;
		}
		[CompilerGenerated]
		set
		{
			_0024biA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024BiA;
		}
		[CompilerGenerated]
		set
		{
			_0024BiA = value;
		}
	}
}
