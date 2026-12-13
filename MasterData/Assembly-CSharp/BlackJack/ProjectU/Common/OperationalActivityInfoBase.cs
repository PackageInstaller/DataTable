using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public abstract class OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DateTime _0024IkA;

	[CompilerGenerated]
	private DateTime _0024jkA;

	[CompilerGenerated]
	private DateTime _0024JkA;

	[CompilerGenerated]
	private DateTime _0024kkA;

	[CompilerGenerated]
	private ulong _0024KkA;

	[CompilerGenerated]
	private int _0024lkA;

	[CompilerGenerated]
	private bool _0024LkA;

	[CompilerGenerated]
	private bool _0024mkA;

	public OperationalActivityEventTriggerStatus TriggerStatus;

	public DateTime OperationShowTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IkA;
		}
		[CompilerGenerated]
		set
		{
			_0024IkA = value;
		}
	}

	public DateTime OperationStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jkA;
		}
		[CompilerGenerated]
		set
		{
			_0024jkA = value;
		}
	}

	public DateTime OperationEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JkA;
		}
		[CompilerGenerated]
		set
		{
			_0024JkA = value;
		}
	}

	public DateTime GainRewardEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kkA;
		}
		[CompilerGenerated]
		set
		{
			_0024kkA = value;
		}
	}

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024KkA;
		}
		[CompilerGenerated]
		set
		{
			_0024KkA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024lkA;
		}
		[CompilerGenerated]
		set
		{
			_0024lkA = value;
		}
	}

	public bool IsGMTLock
	{
		[CompilerGenerated]
		get
		{
			return _0024LkA;
		}
		[CompilerGenerated]
		set
		{
			_0024LkA = value;
		}
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		get
		{
			return _0024mkA;
		}
		[CompilerGenerated]
		set
		{
			_0024mkA = value;
		}
	}
}
