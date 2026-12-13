using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class NoviceLevelMissionInfo
{
	[CompilerGenerated]
	private NoviceLevelMissionStatus _0024OJA;

	[CompilerGenerated]
	private DateTime _0024pJA;

	[CompilerGenerated]
	private bool _0024PJA;

	[CompilerGenerated]
	private int _0024qJA;

	public HashSet<int> FreeRewards = new HashSet<int>();

	public HashSet<int> ChargeRewards = new HashSet<int>();

	public NoviceLevelMissionStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024OJA;
		}
		[CompilerGenerated]
		set
		{
			_0024OJA = value;
		}
	}

	public DateTime OpenTime
	{
		[CompilerGenerated]
		get
		{
			return _0024pJA;
		}
		[CompilerGenerated]
		set
		{
			_0024pJA = value;
		}
	}

	public bool IsCharged
	{
		[CompilerGenerated]
		get
		{
			return _0024PJA;
		}
		[CompilerGenerated]
		set
		{
			_0024PJA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024qJA;
		}
		[CompilerGenerated]
		set
		{
			_0024qJA = value;
		}
	}

	public NoviceLevelMissionInfo()
	{
		Status = NoviceLevelMissionStatus.Init;
		OpenTime = DateTime.MinValue;
		IsCharged = false;
		Score = 0;
	}
}
