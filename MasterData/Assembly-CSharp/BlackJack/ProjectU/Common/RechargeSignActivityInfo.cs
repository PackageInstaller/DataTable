using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RechargeSignActivityInfo
{
	[CompilerGenerated]
	private int _0024QlA;

	[CompilerGenerated]
	private bool _0024rlA;

	[CompilerGenerated]
	private DateTime _0024RlA;

	[CompilerGenerated]
	private int _0024slA;

	[CompilerGenerated]
	private DateTime _0024SlA;

	public List<int> GetRewardsDays = new List<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024QlA;
		}
		[CompilerGenerated]
		set
		{
			_0024QlA = value;
		}
	}

	public bool IsActive
	{
		[CompilerGenerated]
		get
		{
			return _0024rlA;
		}
		[CompilerGenerated]
		set
		{
			_0024rlA = value;
		}
	}

	public DateTime ActiveTime
	{
		[CompilerGenerated]
		get
		{
			return _0024RlA;
		}
		[CompilerGenerated]
		set
		{
			_0024RlA = value;
		}
	}

	public int SignedDays
	{
		[CompilerGenerated]
		get
		{
			return _0024slA;
		}
		[CompilerGenerated]
		set
		{
			_0024slA = value;
		}
	}

	public DateTime LastSignTime
	{
		[CompilerGenerated]
		get
		{
			return _0024SlA;
		}
		[CompilerGenerated]
		set
		{
			_0024SlA = value;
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
