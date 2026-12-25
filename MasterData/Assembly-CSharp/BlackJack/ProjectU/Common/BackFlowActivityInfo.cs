using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BackFlowActivityInfo
{
	[CompilerGenerated]
	private DateTime _0024wlA;

	[CompilerGenerated]
	private int _0024WlA;

	public List<int> RewardClaim = new List<int>();

	public List<int> ExtRewardClaim = new List<int>();

	[CompilerGenerated]
	private int _0024xlA;

	public List<int> MissionRewardClaim = new List<int>();

	[CompilerGenerated]
	private int _0024XlA;

	public DateTime LastLoginDate
	{
		[CompilerGenerated]
		get
		{
			return _0024wlA;
		}
		[CompilerGenerated]
		set
		{
			_0024wlA = value;
		}
	}

	public int LoginDays
	{
		[CompilerGenerated]
		get
		{
			return _0024WlA;
		}
		[CompilerGenerated]
		set
		{
			_0024WlA = value;
		}
	}

	public int MissionScore
	{
		[CompilerGenerated]
		get
		{
			return _0024xlA;
		}
		[CompilerGenerated]
		set
		{
			_0024xlA = value;
		}
	}

	public int OfflineDays
	{
		[CompilerGenerated]
		get
		{
			return _0024XlA;
		}
		[CompilerGenerated]
		set
		{
			_0024XlA = value;
		}
	}
}
