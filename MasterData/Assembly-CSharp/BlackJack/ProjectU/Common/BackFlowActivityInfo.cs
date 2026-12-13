using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BackFlowActivityInfo
{
	[CompilerGenerated]
	private DateTime _0024dlA;

	[CompilerGenerated]
	private int _0024DlA;

	public List<int> RewardClaim = new List<int>();

	public List<int> ExtRewardClaim = new List<int>();

	[CompilerGenerated]
	private int _0024elA;

	public List<int> MissionRewardClaim = new List<int>();

	[CompilerGenerated]
	private int _0024ElA;

	public DateTime LastLoginDate
	{
		[CompilerGenerated]
		get
		{
			return _0024dlA;
		}
		[CompilerGenerated]
		set
		{
			_0024dlA = value;
		}
	}

	public int LoginDays
	{
		[CompilerGenerated]
		get
		{
			return _0024DlA;
		}
		[CompilerGenerated]
		set
		{
			_0024DlA = value;
		}
	}

	public int MissionScore
	{
		[CompilerGenerated]
		get
		{
			return _0024elA;
		}
		[CompilerGenerated]
		set
		{
			_0024elA = value;
		}
	}

	public int OfflineDays
	{
		[CompilerGenerated]
		get
		{
			return _0024ElA;
		}
		[CompilerGenerated]
		set
		{
			_0024ElA = value;
		}
	}
}
