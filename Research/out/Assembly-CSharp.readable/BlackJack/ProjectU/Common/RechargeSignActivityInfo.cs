using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RechargeSignActivityInfo
{
	[CompilerGenerated]
	private int _0024JLA;

	[CompilerGenerated]
	private bool _0024kLA;

	[CompilerGenerated]
	private DateTime _0024KLA;

	[CompilerGenerated]
	private int _0024lLA;

	[CompilerGenerated]
	private DateTime _0024LLA;

	public List<int> GetRewardsDays = new List<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024JLA;
		}
		[CompilerGenerated]
		set
		{
			_0024JLA = value;
		}
	}

	public bool IsActive
	{
		[CompilerGenerated]
		get
		{
			return _0024kLA;
		}
		[CompilerGenerated]
		set
		{
			_0024kLA = value;
		}
	}

	public DateTime ActiveTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KLA;
		}
		[CompilerGenerated]
		set
		{
			_0024KLA = value;
		}
	}

	public int SignedDays
	{
		[CompilerGenerated]
		get
		{
			return _0024lLA;
		}
		[CompilerGenerated]
		set
		{
			_0024lLA = value;
		}
	}

	public DateTime LastSignTime
	{
		[CompilerGenerated]
		get
		{
			return _0024LLA;
		}
		[CompilerGenerated]
		set
		{
			_0024LLA = value;
		}
	}

	public RechargeSignActivityInfo()
	{
		IsActive = false;
		ActiveTime = DateTime.MinValue;
		SignedDays = 0;
		LastSignTime = DateTime.MinValue;
	}

	public RechargeSignActivityInfo(int p1)
		: this()
	{
		Id = p1;
	}
}
