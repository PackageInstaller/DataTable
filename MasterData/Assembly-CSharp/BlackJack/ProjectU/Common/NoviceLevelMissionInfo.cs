using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class NoviceLevelMissionInfo
{
	[CompilerGenerated]
	private NoviceLevelMissionStatus _0024sKA;

	[CompilerGenerated]
	private DateTime _0024SKA;

	[CompilerGenerated]
	private bool _0024tKA;

	[CompilerGenerated]
	private int _0024TKA;

	public HashSet<int> FreeRewards = new HashSet<int>();

	public HashSet<int> ChargeRewards = new HashSet<int>();

	public NoviceLevelMissionStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024sKA;
		}
		[CompilerGenerated]
		set
		{
			_0024sKA = value;
		}
	}

	public DateTime OpenTime
	{
		[CompilerGenerated]
		get
		{
			return _0024SKA;
		}
		[CompilerGenerated]
		set
		{
			_0024SKA = value;
		}
	}

	public bool IsCharged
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

	public int Score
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

	public NoviceLevelMissionInfo()
	{
		Status = NoviceLevelMissionStatus.Init;
		OpenTime = DateTime.MinValue;
		IsCharged = false;
		Score = 0;
	}
}
