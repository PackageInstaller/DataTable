using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RechargeSignActivityInfo
{
	[CompilerGenerated]
	private int _0024gKA;

	[CompilerGenerated]
	private bool _0024GKA;

	[CompilerGenerated]
	private DateTime _0024hKA;

	[CompilerGenerated]
	private int _0024HKA;

	[CompilerGenerated]
	private DateTime _0024iKA;

	public List<int> GetRewardsDays = new List<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024gKA;
		}
		[CompilerGenerated]
		set
		{
			_0024gKA = value;
		}
	}

	public bool IsActive
	{
		[CompilerGenerated]
		get
		{
			return _0024GKA;
		}
		[CompilerGenerated]
		set
		{
			_0024GKA = value;
		}
	}

	public DateTime ActiveTime
	{
		[CompilerGenerated]
		get
		{
			return _0024hKA;
		}
		[CompilerGenerated]
		set
		{
			_0024hKA = value;
		}
	}

	public int SignedDays
	{
		[CompilerGenerated]
		get
		{
			return _0024HKA;
		}
		[CompilerGenerated]
		set
		{
			_0024HKA = value;
		}
	}

	public DateTime LastSignTime
	{
		[CompilerGenerated]
		get
		{
			return _0024iKA;
		}
		[CompilerGenerated]
		set
		{
			_0024iKA = value;
		}
	}

	public RechargeSignActivityInfo()
	{
		IsActive = false;
		ActiveTime = DateTime.MinValue;
		SignedDays = 0;
		LastSignTime = DateTime.MinValue;
	}

	public RechargeSignActivityInfo(int _1)
		: this()
	{
		Id = _1;
	}
}
