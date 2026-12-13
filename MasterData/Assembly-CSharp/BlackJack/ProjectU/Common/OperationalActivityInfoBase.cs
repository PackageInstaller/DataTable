using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public abstract class OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DateTime _0024tKA;

	[CompilerGenerated]
	private DateTime _0024TKA;

	[CompilerGenerated]
	private DateTime _0024uKA;

	[CompilerGenerated]
	private DateTime _0024UKA;

	[CompilerGenerated]
	private ulong _0024vKA;

	[CompilerGenerated]
	private int _0024VKA;

	[CompilerGenerated]
	private bool _0024wKA;

	[CompilerGenerated]
	private bool _0024WKA;

	public OperationalActivityEventTriggerStatus TriggerStatus;

	public DateTime OperationShowTime
	{
		[CompilerGenerated]
		get
		{
			return _0024tKA;
		}
		[CompilerGenerated]
		set
		{
			_0024tKA = value;
		}
	}

	public DateTime OperationStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024TKA;
		}
		[CompilerGenerated]
		set
		{
			_0024TKA = value;
		}
	}

	public DateTime OperationEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024uKA;
		}
		[CompilerGenerated]
		set
		{
			_0024uKA = value;
		}
	}

	public DateTime GainRewardEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024UKA;
		}
		[CompilerGenerated]
		set
		{
			_0024UKA = value;
		}
	}

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024vKA;
		}
		[CompilerGenerated]
		set
		{
			_0024vKA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024VKA;
		}
		[CompilerGenerated]
		set
		{
			_0024VKA = value;
		}
	}

	public bool IsGMTLock
	{
		[CompilerGenerated]
		get
		{
			return _0024wKA;
		}
		[CompilerGenerated]
		set
		{
			_0024wKA = value;
		}
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		get
		{
			return _0024WKA;
		}
		[CompilerGenerated]
		set
		{
			_0024WKA = value;
		}
	}
}
