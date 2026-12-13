using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class NoviceLevelMissionInfo
{
	[CompilerGenerated]
	private NoviceLevelMissionStatus _0024zkA;

	[CompilerGenerated]
	private DateTime _0024ZkA;

	[CompilerGenerated]
	private bool _0024aKA;

	[CompilerGenerated]
	private int _0024AKA;

	public HashSet<int> FreeRewards = new HashSet<int>();

	public HashSet<int> ChargeRewards = new HashSet<int>();

	public NoviceLevelMissionStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024zkA;
		}
		[CompilerGenerated]
		set
		{
			_0024zkA = value;
		}
	}

	public DateTime OpenTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ZkA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZkA = value;
		}
	}

	public bool IsCharged
	{
		[CompilerGenerated]
		get
		{
			return _0024aKA;
		}
		[CompilerGenerated]
		set
		{
			_0024aKA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024AKA;
		}
		[CompilerGenerated]
		set
		{
			_0024AKA = value;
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
