using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BackFlowActivityInfo
{
	[CompilerGenerated]
	private DateTime _0024SkA;

	[CompilerGenerated]
	private int _0024tkA;

	public List<int> RewardClaim = new List<int>();

	public List<int> ExtRewardClaim = new List<int>();

	[CompilerGenerated]
	private int _0024TkA;

	public List<int> MissionRewardClaim = new List<int>();

	[CompilerGenerated]
	private int _0024ukA;

	public DateTime LastLoginDate
	{
		[CompilerGenerated]
		get
		{
			return _0024SkA;
		}
		[CompilerGenerated]
		set
		{
			_0024SkA = value;
		}
	}

	public int LoginDays
	{
		[CompilerGenerated]
		get
		{
			return _0024tkA;
		}
		[CompilerGenerated]
		set
		{
			_0024tkA = value;
		}
	}

	public int MissionScore
	{
		[CompilerGenerated]
		get
		{
			return _0024TkA;
		}
		[CompilerGenerated]
		set
		{
			_0024TkA = value;
		}
	}

	public int OfflineDays
	{
		[CompilerGenerated]
		get
		{
			return _0024ukA;
		}
		[CompilerGenerated]
		set
		{
			_0024ukA = value;
		}
	}
}
