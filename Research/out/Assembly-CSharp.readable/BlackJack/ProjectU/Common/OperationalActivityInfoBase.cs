using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public abstract class OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DateTime _0024mlA;

	[CompilerGenerated]
	private DateTime _0024MlA;

	[CompilerGenerated]
	private DateTime _0024nlA;

	[CompilerGenerated]
	private DateTime _0024NlA;

	[CompilerGenerated]
	private ulong _0024olA;

	[CompilerGenerated]
	private int _0024OlA;

	[CompilerGenerated]
	private bool _0024plA;

	[CompilerGenerated]
	private bool _0024PlA;

	public OperationalActivityEventTriggerStatus TriggerStatus;

	public DateTime OperationShowTime
	{
		[CompilerGenerated]
		get
		{
			return _0024mlA;
		}
		[CompilerGenerated]
		set
		{
			_0024mlA = value;
		}
	}

	public DateTime OperationStartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MlA;
		}
		[CompilerGenerated]
		set
		{
			_0024MlA = value;
		}
	}

	public DateTime OperationEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nlA;
		}
		[CompilerGenerated]
		set
		{
			_0024nlA = value;
		}
	}

	public DateTime GainRewardEndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024NlA;
		}
		[CompilerGenerated]
		set
		{
			_0024NlA = value;
		}
	}

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024olA;
		}
		[CompilerGenerated]
		set
		{
			_0024olA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024OlA;
		}
		[CompilerGenerated]
		set
		{
			_0024OlA = value;
		}
	}

	public bool IsGMTLock
	{
		[CompilerGenerated]
		get
		{
			return _0024plA;
		}
		[CompilerGenerated]
		set
		{
			_0024plA = value;
		}
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		get
		{
			return _0024PlA;
		}
		[CompilerGenerated]
		set
		{
			_0024PlA = value;
		}
	}
}
